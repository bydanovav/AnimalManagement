// Data/Entities/Event.cs
using System.ComponentModel.DataAnnotations;

namespace LivestockManagement.Api.Data.Entities
{
    public abstract class BaseEvent // Абстрактный базовый класс
    {
        public int Id { get; set; }
        [Required]
        public int AnimalId { get; set; } // FK
        [Required]
        public int EventTypeId { get; set; } // FK
        [Required]
        public DateTime EventDate { get; set; }
        [MaxLength(500)]
        public string Comments { get; set; } = string.Empty;
        public int? TechnicianId { get; set; } // FK
        public bool IsArchived { get; set; } = false;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;

        // Навигационные свойства
        public virtual Animal? Animal { get; set; } // Ссылка на животное
        public virtual EventType? EventType { get; set; } // Ссылка на тип события
        public virtual User? Technician { get; set; } // Ссылка на пользователя (техника)
    }

    // Конкретная сущность для события (например, осеменение)
    public class BreedingEvent : BaseEvent
    {
        public int SireId { get; set; } // FK
        public string? StrawNumber { get; set; }
        [MaxLength(50)] // e.g., "AI", "Natural"
        public string? BreedingMethod { get; set; }
        // Можно добавить другие специфичные поля для осеменения
    }

    // Пример другой конкретной сущности (например, отёл)
    public class CalvingEvent : BaseEvent
    {
        public int? CalfId { get; set; } // FK на телёнка (если создан)
        public double? BirthWeight { get; set; }
        public string? CalfTagNumber { get; set; }
        public int? CalvingPenId { get; set; } // FK
        public int? DifficultyScore { get; set; } // Балл трудности
        public int? PhysicalConditionScore { get; set; } // Балл физ. состояния
        // Можно добавить другие специфичные поля для отёла
    }

    // Пример ещё одной (например, проверка стельности)
    public class PregnancyCheckEvent : BaseEvent
    {
        public int? SireId { get; set; } // FK - бык плодотворного осеменения
        [MaxLength(20)] // e.g., "Positive", "Negative", "Inconclusive"
        public string? Result { get; set; }
        public int? DaysPregnant { get; set; }
        // Можно добавить другие специфичные поля
    }

    // Пример ещё одной (например, лечение/заболевание)
    public class HealthEvent : BaseEvent
    {
        [MaxLength(100)] // Код диагноза
        public string? DiagnosisCode { get; set; }
        [MaxLength(500)] // Описание лечения
        public string? TreatmentDetails { get; set; }
        [MaxLength(500)] // Использованные препараты
        public string? MedicationUsed { get; set; }
        [MaxLength(50)] // e.g., "Recovered", "Chronic", "Died"
        public string? Outcome { get; set; }
        // Можно добавить другие специфичные поля
    }

    // Пример ещё одной (сухостой)
    public class DryOffEvent : BaseEvent
    {
        [MaxLength(100)] // Причина: Planned, Health Issue и т.д.
        public string? Reason { get; set; }
        // Можно добавить другие специфичные поля
    }
}