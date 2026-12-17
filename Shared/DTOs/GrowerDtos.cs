using System;
using System.ComponentModel.DataAnnotations;

namespace OpenEug.TenTrees.Models
{
    public class StatusToggleRequest
    {
        public int GrowerId { get; set; }
    }

    public class ProgramExitRequest
    {
        public int GrowerId { get; set; }
        public DateTime ExitDate { get; set; }
        public string ExitReason { get; set; }
        public string Notes { get; set; }
    }

    public class GardenLocationCaptureRequest : IValidatableObject
    {
        // Largest reported GPS accuracy (in meters) accepted for a garden pin.
        // The edit page checks this before sending so it can show a specific message.
        public const double MaxAccuracyMeters = 100000;

        public int GrowerId { get; set; }

        [Range(typeof(decimal), "-90", "90")]
        public decimal Latitude { get; set; }

        [Range(typeof(decimal), "-180", "180")]
        public decimal Longitude { get; set; }

        [Range(0d, MaxAccuracyMeters)]
        public decimal? AccuracyMeters { get; set; }

        [EnumDataType(typeof(GardenLocationSource))]
        public GardenLocationSource Source { get; set; }

        public System.Collections.Generic.IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Source != GardenLocationSource.Gps && AccuracyMeters.HasValue)
                yield return new ValidationResult("Only GPS readings have reported accuracy.", new[] { nameof(AccuracyMeters) });
        }
    }

    public class GrowerEditWithLocationRequest
    {
        [Required]
        public Grower Grower { get; set; }

        [Required]
        public GardenLocationCaptureRequest Location { get; set; }
    }

    public record GardenMapPin(int GrowerId, string GrowerName, decimal Latitude, decimal Longitude,
        decimal? AccuracyMeters, DateTimeOffset? CapturedOn, string? CapturedBy);

    public record GardenMapTiles(string TileUrl, string Attribution)
    {
        public const decimal DefaultCenterLatitude = -24.5271m;
        public const decimal DefaultCenterLongitude = 31.1367m;

        public decimal CenterLatitude { get; init; } = DefaultCenterLatitude;
        public decimal CenterLongitude { get; init; } = DefaultCenterLongitude;
    }

    public record GardenMapData(System.Collections.Generic.List<GardenMapPin> Pins, string TileUrl, string TileAttribution,
        int Page, int PageCount, int TotalCount)
    {
        public const int DefaultPageSize = 25;
        public const int AllRecords = 0;
        public static System.Collections.Generic.IReadOnlyList<int> PageSizes { get; } =
            System.Array.AsReadOnly(new[] { DefaultPageSize, 50, 100, 500, 1000, AllRecords });
    }

    public class GrowerStatusSummary
    {
        public int Active { get; set; }
        public int Inactive { get; set; }
        public int Exited { get; set; }
        public int Total { get; set; }
    }

    public class EnrollmentStatusSummary
    {
        public int Pending { get; set; }
        public int Approved { get; set; }
        public int Rejected { get; set; }
        public int Total { get; set; }
    }
}
