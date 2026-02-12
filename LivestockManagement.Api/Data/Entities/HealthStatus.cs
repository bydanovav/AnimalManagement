// Data/Entities/HealthStatus.cs
using System.ComponentModel.DataAnnotations;

namespace LivestockManagement.Api.Data.Entities
{
    public class HealthStatus
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(10)] // e.g., "KET", "CYST", "MTRP", "XBRD"
        public string Code { get; set; } = string.Empty;
        [MaxLength(100)]
        public string Description { get; set; } = string.Empty;
        public int Priority { get; set; } = 0; // Приоритет для списков

        // Навигационные свойства
        public virtual ICollection<Animal>? Animals { get; set; } = new List<Animal>(); // Животные с этим статусом
    }
}