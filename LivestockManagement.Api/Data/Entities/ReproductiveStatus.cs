// Data/Entities/ReproductiveStatus.cs
using System.ComponentModel.DataAnnotations;

namespace LivestockManagement.Api.Data.Entities
{
    public class ReproductiveStatus
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(10)] // e.g., "FRESH", "OK", "BRED", "PREG", "DRY"
        public string Code { get; set; } = string.Empty;
        [MaxLength(100)]
        public string Description { get; set; } = string.Empty;

        // Навигационные свойства
        public virtual ICollection<Animal>? Animals { get; set; } = new List<Animal>(); // Животные с этим статусом
    }
}