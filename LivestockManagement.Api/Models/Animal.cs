// Models/Animal.cs (DTO)
using System.ComponentModel.DataAnnotations;

namespace LivestockManagement.Api.Models
{
    public class AnimalDto
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string AnimalId { get; set; } = string.Empty; // Уникальный ID животного
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public int? FatherId { get; set; } // FK
        public int? MotherId { get; set; } // FK
        [MaxLength(10)] // e.g., "M", "F"
        public string Sex { get; set; } = string.Empty;
        [MaxLength(100)]
        public string Breed { get; set; } = string.Empty;
        public int? CurrentPenId { get; set; } // FK
        public int? ReproductiveStatusId { get; set; } // FK
        public int? HealthStatusId { get; set; } // FK
        public bool IsAlive { get; set; } = true;
        public DateTime? DateOfDeath { get; set; }
        public int? LactationNumber { get; set; }
        public int? DaysInMilk { get; set; }
        public DateTime? LastCalvingDate { get; set; }
        public DateTime? LastBreedingDate { get; set; }
        public int? LastSireId { get; set; } // FK
        public DateTime? ExpectedCalvingDate { get; set; }
        public DateTime? PregnancyCheckDate { get; set; }
        [MaxLength(20)] // e.g., "Positive", "Negative"
        public string? PregnancyResult { get; set; }
        public int? LastPregnancySireId { get; set; } // FK
        [MaxLength(10)] // RC code
        public string? ReproductiveCondition { get; set; }
        [MaxLength(10)] // VC code
        public string? HealthCode { get; set; }
        public string Notes { get; set; } = string.Empty;
        public bool IsArchived { get; set; } = false;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;
    }
}