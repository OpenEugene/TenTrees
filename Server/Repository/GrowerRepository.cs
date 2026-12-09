using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Collections.Generic;
using Oqtane.Modules;
using OpenEug.TenTrees.Models;

namespace OpenEug.TenTrees.Module.Grower.Repository
{
    public interface IGrowerRepository
    {
        Models.Grower GetGrower(int growerId);
        Models.Grower GetGrower(int growerId, bool tracking);
        IEnumerable<Models.Grower> GetAllGrowers(int? villageId = null);
        (List<GardenMapPin> Pins, int Page, int PageCount, int TotalCount) GetGardenMapPins(
            int? villageId, int? cohortId, string mentorUsername, int page, int pageSize);
        IEnumerable<Models.Grower> GetGrowersByVillage(int villageId);
        IEnumerable<Models.Grower> GetGrowersByMentor(string mentorUsername);
        IEnumerable<Models.Grower> GetGrowersByStatus(GrowerStatus status, int? villageId = null);
        IEnumerable<Models.Grower> GetActiveGrowers(int? villageId = null);
        Models.Grower AddGrower(Models.Grower grower);
        Models.Grower UpdateGrower(Models.Grower grower, bool updateGardenLocation = false);
        Models.Grower UpdateGardenLocation(Models.Grower location);
        void DeleteGrower(int growerId);
        GrowerStatusSummary GetStatusSummary(int? villageId = null);
    }

    public class GrowerRepository : IGrowerRepository, ITransientService
    {
        private readonly IDbContextFactory<OpenEug.TenTrees.Repository.TenTreesContext> _factory;

        public GrowerRepository(IDbContextFactory<OpenEug.TenTrees.Repository.TenTreesContext> factory)
        {
            _factory = factory;
        }

        public Models.Grower GetGrower(int growerId)
        {
            return GetGrower(growerId, true);
        }

        public Models.Grower GetGrower(int growerId, bool tracking)
        {
            using var db = _factory.CreateDbContext();
            if (tracking)
            {
                return db.Grower.Find(growerId);
            }
            else
            {
                return db.Grower.AsNoTracking().FirstOrDefault(item => item.GrowerId == growerId);
            }
        }

        public IEnumerable<Models.Grower> GetAllGrowers(int? villageId = null)
        {
            using var db = _factory.CreateDbContext();
            var query = db.Grower.AsQueryable();

            if (villageId.HasValue)
            {
                query = query.Where(g => g.VillageId == villageId.Value);
            }

            return query.ToList();
        }

        public (List<GardenMapPin> Pins, int Page, int PageCount, int TotalCount) GetGardenMapPins(
            int? villageId, int? cohortId, string mentorUsername, int page, int pageSize)
        {
            using var db = _factory.CreateDbContext();
            var query = db.Grower.AsNoTracking()
                .Where(g => g.GardenLatitude.HasValue && g.GardenLongitude.HasValue);

            if (mentorUsername != null)
                query = query.Where(g => g.MentorUsername == mentorUsername);
            if (villageId.HasValue)
                query = query.Where(g => g.VillageId == villageId.Value);
            if (cohortId.HasValue)
                query = query.Where(g => db.GrowerCohort.Any(m => m.GrowerId == g.GrowerId && m.CohortId == cohortId.Value));

            var pins = query.OrderBy(g => g.GrowerName).ThenBy(g => g.GrowerId)
                .Select(g => new GardenMapPin(g.GrowerId, g.GrowerName, g.GardenLatitude.Value,
                    g.GardenLongitude.Value, g.GardenLocationAccuracyMeters,
                    g.GardenLocationCapturedOn, g.GardenLocationCapturedBy));

            if (pageSize == GardenMapData.AllRecords)
            {
                var allPins = pins.ToList();
                return (allPins, 1, 1, allPins.Count);
            }

            var totalCount = query.Count();
            var pageCount = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
            page = Math.Clamp(page, 1, pageCount);
            return (pins.Skip((page - 1) * pageSize).Take(pageSize).ToList(), page, pageCount, totalCount);
        }

        public IEnumerable<Models.Grower> GetGrowersByVillage(int villageId)
        {
            using var db = _factory.CreateDbContext();
            return db.Grower.Where(g => g.VillageId == villageId).ToList();
        }

        public IEnumerable<Models.Grower> GetGrowersByMentor(string mentorUsername)
        {
            using var db = _factory.CreateDbContext();
            return db.Grower.Where(g => g.MentorUsername == mentorUsername).ToList();
        }

        public IEnumerable<Models.Grower> GetGrowersByStatus(GrowerStatus status, int? villageId = null)
        {
            using var db = _factory.CreateDbContext();
            var query = db.Grower.Where(g => g.Status == status);
            
            if (villageId.HasValue)
            {
                query = query.Where(g => g.VillageId == villageId.Value);
            }
            
            return query.ToList();
        }

        public IEnumerable<Models.Grower> GetActiveGrowers(int? villageId = null)
        {
            return GetGrowersByStatus(GrowerStatus.Active, villageId);
        }

        public Models.Grower AddGrower(Models.Grower grower)
        {
            using var db = _factory.CreateDbContext();
            db.Grower.Add(grower);
            db.SaveChanges();
            return grower;
        }

        public Models.Grower UpdateGrower(Models.Grower grower, bool updateGardenLocation = false)
        {
            using var db = _factory.CreateDbContext();
            var entry = db.Entry(grower);
            entry.State = EntityState.Modified;
            if (!updateGardenLocation)
            {
                entry.Property(g => g.GardenLatitude).IsModified = false;
                entry.Property(g => g.GardenLongitude).IsModified = false;
                entry.Property(g => g.GardenLocationAccuracyMeters).IsModified = false;
                entry.Property(g => g.GardenLocationCapturedOn).IsModified = false;
                entry.Property(g => g.GardenLocationCapturedBy).IsModified = false;
                entry.Property(g => g.GardenLocationSource).IsModified = false;
            }
            db.SaveChanges();
            if (!updateGardenLocation)
                entry.Reload();
            return grower;
        }

        public Models.Grower UpdateGardenLocation(Models.Grower location)
        {
            using var db = _factory.CreateDbContext();
            var grower = db.Grower.Find(location.GrowerId);
            if (grower == null)
            {
                return null;
            }

            grower.GardenLatitude = location.GardenLatitude;
            grower.GardenLongitude = location.GardenLongitude;
            grower.GardenLocationAccuracyMeters = location.GardenLocationAccuracyMeters;
            grower.GardenLocationCapturedOn = location.GardenLocationCapturedOn;
            grower.GardenLocationCapturedBy = location.GardenLocationCapturedBy;
            grower.GardenLocationSource = location.GardenLocationSource;
            var entry = db.Entry(grower);
            entry.Property(g => g.GardenLatitude).IsModified = true;
            entry.Property(g => g.GardenLongitude).IsModified = true;
            entry.Property(g => g.GardenLocationAccuracyMeters).IsModified = true;
            entry.Property(g => g.GardenLocationCapturedOn).IsModified = true;
            entry.Property(g => g.GardenLocationCapturedBy).IsModified = true;
            entry.Property(g => g.GardenLocationSource).IsModified = true;
            db.SaveChanges();
            return grower;
        }

        public void DeleteGrower(int growerId)
        {
            using var db = _factory.CreateDbContext();
            var grower = db.Grower.Find(growerId);
            if (grower != null)
            {
                db.Grower.Remove(grower);
                db.SaveChanges();
            }
        }

        public GrowerStatusSummary GetStatusSummary(int? villageId = null)
        {
            using var db = _factory.CreateDbContext();
            var query = db.Grower.AsQueryable();
            
            if (villageId.HasValue)
            {
                query = query.Where(g => g.VillageId == villageId.Value);
            }

            var growers = query.ToList();
            
            return new GrowerStatusSummary
            {
                Active = growers.Count(g => g.Status == GrowerStatus.Active),
                Inactive = growers.Count(g => g.Status == GrowerStatus.Inactive),
                Exited = growers.Count(g => g.Status == GrowerStatus.Exited),
                Total = growers.Count
            };
        }
    }
}
