// Data/Entities/Bull.cs
using System.ComponentModel.DataAnnotations;

namespace LivestockManagement.Api.Data.Entities
{
    public class Bull
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string BullId { get; set; } = string.Empty; // Уникальный ID быка
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(100)]
        public string Breed { get; set; } = string.Empty;
        [MaxLength(500)]
        public string GeneticInfo { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public string Notes { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;

        // Навигационные свойства
        public virtual ICollection<Animal>? Offspring { get; set; } = new List<Animal>(); // Дети этого быка
    }
}