using System.Collections.Generic;
using System.Threading.Tasks;
using OpenEug.TenTrees.Models;

namespace OpenEug.TenTrees.Module.Grower.Services
{
    public interface IGrowerService
    {
        Task<Models.Grower> GetGrowerAsync(int growerId);
        Task<Models.Grower> AddGrowerAsync(Models.Grower grower, int moduleId);
        Task<List<Models.Grower>> GetAllGrowersAsync(int? villageId = null);
        Task<GardenMapData> GetGardenMapAsync(int moduleId, int? villageId = null, int? cohortId = null,
            int page = 1, int pageSize = GardenMapData.DefaultPageSize);
        Task<GardenMapTiles> GetGardenMapTilesAsync(int moduleId);
        Task<Models.Grower> ToggleActiveStatusAsync(int growerId, int moduleId);
        Task<Models.Grower> RecordProgramExitAsync(int growerId, ProgramExitRequest request, int moduleId);
        Task<Models.Grower> CaptureGardenLocationAsync(int growerId, GardenLocationCaptureRequest request, int moduleId);
        Task<bool> DeleteGardenLocationAsync(int growerId, int moduleId);
        Task<List<Models.Grower>> GetActiveGrowersAsync(int? villageId = null);
        Task<List<Models.Grower>> GetGrowersByStatusAsync(GrowerStatus status, int? villageId = null);
        Task<GrowerStatusSummary> GetStatusSummaryAsync(int? villageId = null);
        Task<Models.Grower> UpdateGrowerAsync(Models.Grower grower, int moduleId, GardenLocationCaptureRequest? location = null);
        Task DeleteGrowerAsync(int growerId, int moduleId);
    }
}
