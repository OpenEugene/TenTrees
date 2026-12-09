using OpenEug.TenTrees.Models;
using Oqtane.Services;
using Oqtane.Shared;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace OpenEug.TenTrees.Module.Grower.Services
{
    public class GrowerService : ServiceBase, IGrowerService
    {
        public GrowerService(HttpClient http, SiteState siteState) : base(http, siteState) { }

        private string ApiUrl => CreateApiUrl("Grower");

        public async Task<Models.Grower> GetGrowerAsync(int growerId)
        {
            return await GetJsonAsync<Models.Grower>($"{ApiUrl}/{growerId}");
        }

        public async Task<Models.Grower> AddGrowerAsync(Models.Grower grower, int moduleId)
        {
            return await PostJsonAsync<Models.Grower>(CreateAuthorizationPolicyUrl($"{ApiUrl}?moduleId={moduleId}", EntityNames.Module, moduleId), grower);
        }

        public async Task<List<Models.Grower>> GetAllGrowersAsync(int? villageId = null)
        {
            string url = $"{ApiUrl}/all";
            if (villageId.HasValue)
            {
                url += $"?villageId={villageId.Value}";
            }
            return await GetJsonAsync<List<Models.Grower>>(url, new List<Models.Grower>());
        }

        public Task<GardenMapData> GetGardenMapAsync(int moduleId, int? villageId = null, int? cohortId = null,
            int page = 1, int pageSize = GardenMapData.DefaultPageSize)
        {
            var url = $"{ApiUrl}/garden-map?moduleId={moduleId}&page={page}&pageSize={pageSize}";
            if (villageId.HasValue)
                url += $"&villageId={villageId.Value}";
            if (cohortId.HasValue)
                url += $"&cohortId={cohortId.Value}";

            return GetJsonAsync<GardenMapData>(CreateAuthorizationPolicyUrl(url, EntityNames.Module, moduleId));
        }

        public Task<GardenMapTiles> GetGardenMapTilesAsync(int moduleId)
        {
            var url = $"{ApiUrl}/garden-map/tiles?moduleId={moduleId}";
            return GetJsonAsync<GardenMapTiles>(CreateAuthorizationPolicyUrl(url, EntityNames.Module, moduleId));
        }

        public async Task<Models.Grower> ToggleActiveStatusAsync(int growerId, int moduleId)
        {
            var request = new StatusToggleRequest { GrowerId = growerId };
            return await PostJsonAsync<StatusToggleRequest, Models.Grower>(CreateAuthorizationPolicyUrl($"{ApiUrl}/toggle-status?moduleId={moduleId}", EntityNames.Module, moduleId), request);
        }

        public async Task<Models.Grower> RecordProgramExitAsync(int growerId, ProgramExitRequest request, int moduleId)
        {
            request.GrowerId = growerId;
            return await PostJsonAsync<ProgramExitRequest, Models.Grower>(CreateAuthorizationPolicyUrl($"{ApiUrl}/exit?moduleId={moduleId}", EntityNames.Module, moduleId), request);
        }

        public async Task<Models.Grower> CaptureGardenLocationAsync(int growerId, GardenLocationCaptureRequest request, int moduleId)
        {
            request.GrowerId = growerId;
            return await PostJsonAsync<GardenLocationCaptureRequest, Models.Grower>(
                CreateAuthorizationPolicyUrl($"{ApiUrl}/{growerId}/garden-location?moduleId={moduleId}", EntityNames.Module, moduleId),
                request);
        }

        public async Task<bool> DeleteGardenLocationAsync(int growerId, int moduleId)
        {
            var url = CreateAuthorizationPolicyUrl($"{ApiUrl}/{growerId}/garden-location?moduleId={moduleId}", EntityNames.Module, moduleId);
            using var response = await GetHttpClient().DeleteAsync(url);
            return response.StatusCode == HttpStatusCode.NoContent;
        }

        public async Task<List<Models.Grower>> GetActiveGrowersAsync(int? villageId = null)
        {
            string url = $"{ApiUrl}/active";
            if (villageId.HasValue)
            {
                url += $"?villageId={villageId.Value}";
            }
            return await GetJsonAsync<List<Models.Grower>>(url, new List<Models.Grower>());
        }

        public async Task<List<Models.Grower>> GetGrowersByStatusAsync(GrowerStatus status, int? villageId = null)
        {
            string url = $"{ApiUrl}/by-status?status={status}";
            if (villageId.HasValue)
            {
                url += $"&villageId={villageId.Value}";
            }
            return await GetJsonAsync<List<Models.Grower>>(url, new List<Models.Grower>());
        }

        public async Task<GrowerStatusSummary> GetStatusSummaryAsync(int? villageId = null)
        {
            string url = $"{ApiUrl}/status-summary";
            if (villageId.HasValue)
            {
                url += $"?villageId={villageId.Value}";
            }
            return await GetJsonAsync<GrowerStatusSummary>(url);
        }

        public async Task<Models.Grower> UpdateGrowerAsync(Models.Grower grower, int moduleId, GardenLocationCaptureRequest? location = null)
        {
            if (location != null)
            {
                var url = CreateAuthorizationPolicyUrl($"{ApiUrl}/{grower.GrowerId}/edit-with-location?moduleId={moduleId}", EntityNames.Module, moduleId);
                return await PutJsonAsync<GrowerEditWithLocationRequest, Models.Grower>(url,
                    new GrowerEditWithLocationRequest { Grower = grower, Location = location });
            }

            return await PutJsonAsync<Models.Grower>(CreateAuthorizationPolicyUrl($"{ApiUrl}/{grower.GrowerId}?moduleId={moduleId}", EntityNames.Module, moduleId), grower);
        }

        public async Task DeleteGrowerAsync(int growerId, int moduleId)
        {
            await DeleteAsync(CreateAuthorizationPolicyUrl($"{ApiUrl}/{growerId}?moduleId={moduleId}", EntityNames.Module, moduleId));
        }
    }
}
