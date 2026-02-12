// Data/Entities/User.cs
using System.ComponentModel.DataAnnotations;

namespace LivestockManagement.Api.Data.Entities
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty; // Логин
        [Required]
        public string PasswordHash { get; set; } = string.Empty; // Хэш пароля
        [MaxLength(20)] // e.g., "Admin", "Technician", "Veterinarian", "Viewer"
        public string Role { get; set; } = string.Empty;
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty; // Имя пользователя
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;

        // Навигационные свойства
        public virtual ICollection<BaseEvent>? EventsPerformed { get; set; } = new List<BaseEvent>(); // События, введённые этим пользователем
    }
}