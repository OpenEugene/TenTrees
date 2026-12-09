using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Oqtane.Enums;
using Oqtane.Infrastructure;
using Oqtane.Models;
using Oqtane.Security;
using Oqtane.Shared;
using OpenEug.TenTrees.Module.Assessment.Services;
using OpenEug.TenTrees.Module.Grower.Repository;
using OpenEug.TenTrees.Models;
using OpenEug.TenTrees.Shared;

namespace OpenEug.TenTrees.Module.Grower.Services
{
    public class ServerGrowerService : IGrowerService
    {
        private readonly IGrowerRepository _growerRepository;
        private readonly IUserPermissions _userPermissions;
        private readonly ILogManager _logger;
        private readonly IHttpContextAccessor _accessor;
        private readonly IAssessmentPhotoFolderService _photoFolders;
        private readonly Alias _alias;
        private readonly IConfiguration _configuration;
        private bool _userResolved;
        private bool _isMentor;
        private string _currentUsername;

        public ServerGrowerService(
            IGrowerRepository growerRepository,
            IUserPermissions userPermissions,
            ITenantManager tenantManager,
            ILogManager logger,
            IHttpContextAccessor accessor,
            IAssessmentPhotoFolderService photoFolders,
            IConfiguration configuration)
        {
            _growerRepository = growerRepository;
            _userPermissions = userPermissions;
            _logger = logger;
            _accessor = accessor;
            _photoFolders = photoFolders;
            _alias = tenantManager.GetAlias();
            _configuration = configuration;
        }

        public Task<Models.Grower> GetGrowerAsync(int growerId)
        {
            var grower = _growerRepository.GetGrower(growerId);
            if (grower != null && IsMentor() && grower.MentorUsername != CurrentUsername())
                return Task.FromResult<Models.Grower>(null);
            return Task.FromResult(grower);
        }

        public Task<List<Models.Grower>> GetAllGrowersAsync(int? villageId = null)
        {
            var growers = _growerRepository.GetAllGrowers(villageId).ToList();
            if (IsMentor())
            {
                growers = growers.Where(g => g.MentorUsername == CurrentUsername()).ToList();
            }
            return Task.FromResult(growers);
        }

        public Task<GardenMapData> GetGardenMapAsync(int moduleId, int? villageId = null, int? cohortId = null,
            int page = 1, int pageSize = GardenMapData.DefaultPageSize)
        {
            var mentorUsername = IsMentor() ? CurrentUsername() : null;
            if (IsMentor() && string.IsNullOrWhiteSpace(mentorUsername))
                return Task.FromResult<GardenMapData>(null);

            var result = _growerRepository.GetGardenMapPins(villageId, cohortId, mentorUsername, page, pageSize);
            var tiles = ReadGardenMapTiles();
            return Task.FromResult(new GardenMapData(result.Pins, tiles.TileUrl, tiles.Attribution, result.Page,
                result.PageCount, result.TotalCount));
        }

        public Task<GardenMapTiles> GetGardenMapTilesAsync(int moduleId) =>
            Task.FromResult(ReadGardenMapTiles());

        private GardenMapTiles ReadGardenMapTiles() => new(
            _configuration["GardenMap:TileUrl"] ?? "https://tile.openstreetmap.org/{z}/{x}/{y}.png",
            _configuration["GardenMap:TileAttribution"] ?? "© OpenStreetMap contributors");

        public Task<Models.Grower> ToggleActiveStatusAsync(int growerId, int moduleId)
        {
            // Admin-only operation
            if (!_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, moduleId, PermissionNames.Edit) ||
                !_accessor.HttpContext.User.IsInRole(AppRoleNames.TenTreesAdmin))
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Status Toggle Attempt {GrowerId} {ModuleId}", growerId, moduleId);
                throw new UnauthorizedAccessException($"Unauthorized status toggle attempt for grower {growerId} in module {moduleId}.");
            }

            var grower = _growerRepository.GetGrower(growerId);
            if (grower == null)
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Read, "Grower Not Found {GrowerId}", growerId);
                return Task.FromResult<Models.Grower>(null);
            }

            // Toggle between Active and Inactive only
            if (grower.Status == GrowerStatus.Active)
            {
                grower.Status = GrowerStatus.Inactive;
            }
            else if (grower.Status == GrowerStatus.Inactive)
            {
                grower.Status = GrowerStatus.Active;
            }
            else
            {
                _logger.Log(LogLevel.Warning, this, LogFunction.Update, "Cannot toggle status for Exited grower {GrowerId}", growerId);
                return Task.FromResult<Models.Grower>(null);
            }

            grower = _growerRepository.UpdateGrower(grower);
            _logger.Log(LogLevel.Information, this, LogFunction.Update, "Grower Status Toggled {GrowerId} to {Status}", growerId, grower.Status);
            
            return Task.FromResult(grower);
        }

        public Task<Models.Grower> RecordProgramExitAsync(int growerId, ProgramExitRequest request, int moduleId)
        {
            // Admin-only operation
            if (!_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, moduleId, PermissionNames.Edit) ||
                !_accessor.HttpContext.User.IsInRole(AppRoleNames.TenTreesAdmin))
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Program Exit Attempt {GrowerId} {ModuleId}", growerId, moduleId);
                return Task.FromResult<Models.Grower>(null);
            }

            var grower = _growerRepository.GetGrower(growerId);
            if (grower == null)
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Read, "Grower Not Found {GrowerId}", growerId);
                return Task.FromResult<Models.Grower>(null);
            }

            // Validate exit data
            if (string.IsNullOrWhiteSpace(request.ExitReason))
            {
                _logger.Log(LogLevel.Warning, this, LogFunction.Update, "Exit reason required {GrowerId}", growerId);
                return Task.FromResult<Models.Grower>(null);
            }

            // Record formal exit
            grower.Status = GrowerStatus.Exited;
            grower.ExitDate = request.ExitDate;
            grower.ExitReason = request.ExitReason;
            grower.ExitNotes = request.Notes; // Store notes separately

            grower = _growerRepository.UpdateGrower(grower);
            _logger.Log(LogLevel.Information, this, LogFunction.Update, "Program Exit Recorded {GrowerId} Reason: {Reason}", growerId, request.ExitReason);

            return Task.FromResult(grower);
        }

        public Task<Models.Grower> CaptureGardenLocationAsync(int growerId, GardenLocationCaptureRequest request, int moduleId)
        {
            if (!_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, moduleId, PermissionNames.Edit))
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Garden Location Capture Attempt {GrowerId} {ModuleId}", growerId, moduleId);
                throw new UnauthorizedAccessException($"Unauthorized garden location capture for grower {growerId} in module {moduleId}.");
            }

            var grower = _growerRepository.GetGrower(growerId, false);
            if (grower == null)
            {
                return Task.FromResult<Models.Grower>(null);
            }

            var capturedBy = GetGardenLocationEditingUser(grower);

            ApplyGardenLocation(grower, request, capturedBy);

            var updated = _growerRepository.UpdateGardenLocation(grower);

            _logger.Log(LogLevel.Information, this, LogFunction.Update, "Garden Location Captured {GrowerId} by {Username}", growerId, capturedBy);
            return Task.FromResult(updated);
        }

        public Task<bool> DeleteGardenLocationAsync(int growerId, int moduleId)
        {
            // Server render mode calls this service directly, bypassing the controller's policy.
            if (!_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, moduleId, PermissionNames.Edit))
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Garden Location Delete Attempt {GrowerId} {ModuleId}", growerId, moduleId);
                throw new UnauthorizedAccessException($"Unauthorized garden location delete for grower {growerId} in module {moduleId}.");
            }

            var grower = _growerRepository.GetGrower(growerId, false);
            if (grower == null)
                return Task.FromResult(false);

            var username = GetGardenLocationEditingUser(grower);
            var updated = _growerRepository.UpdateGardenLocation(new Models.Grower { GrowerId = growerId });
            if (updated != null)
                _logger.Log(LogLevel.Information, this, LogFunction.Update, "Garden Location Deleted {GrowerId} by {Username}", growerId, username);

            return Task.FromResult(updated != null);
        }

        public Task<List<Models.Grower>> GetActiveGrowersAsync(int? villageId = null)
        {
            var growers = _growerRepository.GetActiveGrowers(villageId).ToList();
            if (IsMentor())
            {
                growers = growers.Where(g => g.MentorUsername == CurrentUsername()).ToList();
            }
            return Task.FromResult(growers);
        }

        public Task<List<Models.Grower>> GetGrowersByStatusAsync(GrowerStatus status, int? villageId = null)
        {
            var growers = _growerRepository.GetGrowersByStatus(status, villageId).ToList();
            if (IsMentor())
            {
                growers = growers.Where(g => g.MentorUsername == CurrentUsername()).ToList();
            }
            return Task.FromResult(growers);
        }

        public Task<GrowerStatusSummary> GetStatusSummaryAsync(int? villageId = null)
        {
            if (IsMentor())
            {
                var growers = _growerRepository.GetGrowersByMentor(CurrentUsername()).ToList();
                return Task.FromResult(new GrowerStatusSummary
                {
                    Active = growers.Count(g => g.Status == GrowerStatus.Active),
                    Inactive = growers.Count(g => g.Status == GrowerStatus.Inactive),
                    Exited = growers.Count(g => g.Status == GrowerStatus.Exited),
                    Total = growers.Count
                });
            }
            var summary = _growerRepository.GetStatusSummary(villageId);
            return Task.FromResult(summary);
        }

        public Task<Models.Grower> AddGrowerAsync(Models.Grower grower, int moduleId)
        {
            grower.Status = GrowerStatus.Active;
            grower.GardenLatitude = null;
            grower.GardenLongitude = null;
            grower.GardenLocationAccuracyMeters = null;
            grower.GardenLocationCapturedOn = null;
            grower.GardenLocationCapturedBy = null;
            grower.GardenLocationSource = null;
            grower = _growerRepository.AddGrower(grower);
            _logger.Log(LogLevel.Information, this, LogFunction.Create, "Grower Added {Grower}", grower);
            return Task.FromResult(grower);
        }

        public Task<Models.Grower> UpdateGrowerAsync(Models.Grower grower, int moduleId, GardenLocationCaptureRequest? location = null)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, moduleId, PermissionNames.Edit))
            {
                var existing = _growerRepository.GetGrower(grower.GrowerId, false);
                if (existing == null)
                {
                    return Task.FromResult<Models.Grower>(null);
                }

                if (location != null)
                {
                    var capturedBy = GetGardenLocationEditingUser(existing);
                    ApplyGardenLocation(grower, location, capturedBy);
                }

                grower = _growerRepository.UpdateGrower(grower, updateGardenLocation: location != null);
                _logger.Log(LogLevel.Information, this, LogFunction.Update, "Grower Updated {GrowerId}", grower.GrowerId);

                // Mentor reassignment must follow through to the grower's assessment photo folder,
                // otherwise the previous mentor keeps Oqtane file access and the new one has none.
                try
                {
                    _photoFolders.SyncGrowerFolderPermissions(grower);
                }
                catch (Exception ex)
                {
                    _logger.Log(LogLevel.Error, this, LogFunction.Update, "Assessment photo folder permission sync failed for grower {GrowerId} {Error}", grower.GrowerId, ex.ToString());
                }
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Grower Update Attempt {Grower}", grower);
                grower = null;
            }
            return Task.FromResult(grower);
        }

        public Task DeleteGrowerAsync(int growerId, int moduleId)
        {
            _growerRepository.DeleteGrower(growerId);
            return Task.CompletedTask;
        }

        // Keep garden location changes scoped to the mentor's own growers.
        private string GetGardenLocationEditingUser(Models.Grower grower)
        {
            var username = _accessor.HttpContext?.User?.Identity?.Name;
            if (string.IsNullOrWhiteSpace(username))
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Garden Location Edit Missing User {GrowerId}", grower.GrowerId);
                throw new UnauthorizedAccessException($"No signed-in user to edit garden location for grower {grower.GrowerId}.");
            }

            if (IsMentor() && !string.Equals(grower.MentorUsername, CurrentUsername(), StringComparison.OrdinalIgnoreCase))
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Mentor Garden Location Edit Denied {GrowerId} {Username}", grower.GrowerId, username);
                throw new UnauthorizedAccessException($"Mentor {username} may not edit garden location for grower {grower.GrowerId}.");
            }

            return username;
        }

        private static void ApplyGardenLocation(Models.Grower grower, GardenLocationCaptureRequest location, string capturedBy)
        {
            grower.GardenLatitude = decimal.Round(location.Latitude, 6);
            grower.GardenLongitude = decimal.Round(location.Longitude, 6);
            grower.GardenLocationAccuracyMeters = location.AccuracyMeters is decimal accuracy ? decimal.Round(accuracy, 2) : null;
            grower.GardenLocationCapturedOn = DateTimeOffset.UtcNow;
            grower.GardenLocationCapturedBy = capturedBy;
            grower.GardenLocationSource = location.Source;
        }

        private bool IsMentor()
        {
            ResolveUser();
            return _isMentor;
        }

        private string CurrentUsername()
        {
            ResolveUser();
            return _currentUsername;
        }

        private void ResolveUser()
        {
            if (_userResolved) return;
            var user = _accessor.HttpContext?.User;
            _isMentor = user?.IsInRole(AppRoleNames.Mentor) ?? false;
            _currentUsername = user?.Identity?.Name;
            _userResolved = true;
        }
    }
}
