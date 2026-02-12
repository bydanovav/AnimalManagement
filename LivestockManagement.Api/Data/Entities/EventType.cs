// Data/Entities/EventType.cs
using System.ComponentModel.DataAnnotations;

namespace LivestockManagement.Api.Data.Entities
{
    public class EventType
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(10)] // e.g., "FRESH", "BRED", "PREG", "MAST", "VENTER"
        public string Name { get; set; } = string.Empty; // Имя типа события
        [MaxLength(100)]
        public string Description { get; set; } = string.Empty; // Описание

        // Навигационные свойства
        public virtual ICollection<BaseEvent>? Events { get; set; } = new List<BaseEvent>(); // События этого типа
    }
}