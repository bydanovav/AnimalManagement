// Data/Entities/Pen.cs
using System.ComponentModel.DataAnnotations;

namespace LivestockManagement.Api.Data.Entities
{
    public class Pen
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string PenNumber { get; set; } = string.Empty; // Номер секции
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;
        [MaxLength(50)] // e.g., "BULL", "MILK", "DRY", "CALF"
        public string PenType { get; set; } = string.Empty;

        // Навигационные свойства
        public virtual ICollection<Animal>? Animals { get; set; } = new List<Animal>(); // Животные в этой секции
    }
}