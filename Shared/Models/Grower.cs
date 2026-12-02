using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Oqtane.Models;

namespace OpenEug.TenTrees.Models
{
    [Table("Grower")]
    public class Grower : ModelBase
    {
        [Key]
        public int GrowerId { get; set; }

        [Required]
        public int VillageId { get; set; }

        public string? MentorUsername { get; set; }

        [Required]
        public string GrowerName { get; set; }

        public string? HouseNumber { get; set; }

        public string? IdNumber { get; set; }

        public DateTime? BirthDate { get; set; }

        public int HouseholdSize { get; set; }

        public bool OwnsHome { get; set; }

        public GrowerStatus Status { get; set; }

        public DateTime? ExitDate { get; set; }

        public string? ExitReason { get; set; }

        public string? ExitNotes { get; set; }

        public decimal? GardenLatitude { get; set; }

        public decimal? GardenLongitude { get; set; }

        public decimal? GardenLocationAccuracyMeters { get; set; }

        public DateTimeOffset? GardenLocationCapturedOn { get; set; }

        public string? GardenLocationCapturedBy { get; set; }

        public GardenLocationSource? GardenLocationSource { get; set; }
    }

    public enum GardenLocationSource
    {
        Gps = 0,
        GpsAdjusted = 1,
        Manual = 2
    }

    public enum GrowerStatus
    {
        Active = 0,
        Inactive = 1,
        Exited = 2
    }
}
