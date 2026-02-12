// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;
using LivestockManagement.Api.Data.Entities;

namespace LivestockManagement.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Animal> Animals { get; set; }
        public DbSet<BaseEvent> Events { get; set; }
        public DbSet<Bull> Bulls { get; set; }
        public DbSet<Pen> Pens { get; set; }
        public DbSet<ReproductiveStatus> ReproductiveStatuses { get; set; }
        public DbSet<HealthStatus> HealthStatuses { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<EventType> EventTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка отношений (ForeignKey, Cascade Delete и т.д.)
            modelBuilder.Entity<Animal>()
                .HasOne(a => a.Father)
                .WithMany()
                .HasForeignKey(a => a.FatherId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Animal>()
                .HasOne(a => a.Mother)
                .WithMany()
                .HasForeignKey(a => a.MotherId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Animal>()
                .HasOne(a => a.CurrentPen)
                .WithMany(p => p.Animals)
                .HasForeignKey(a => a.CurrentPenId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Animal>()
                .HasOne(a => a.ReproductiveStatus)
                .WithMany()
                .HasForeignKey(a => a.ReproductiveStatusId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Animal>()
                .HasOne(a => a.HealthStatus)
                .WithMany()
                .HasForeignKey(a => a.HealthStatusId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Animal>()
                .HasOne(a => a.LastSire)
                .WithMany()
                .HasForeignKey(a => a.LastSireId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Animal>()
                .HasOne(a => a.LastPregnancySire)
                .WithMany()
                .HasForeignKey(a => a.LastPregnancySireId)
                .OnDelete(DeleteBehavior.SetNull);

            // Изменили здесь: правильно настраиваем связь BaseEvent -> Animal и обратно
            modelBuilder.Entity<BaseEvent>()
                .HasOne(e => e.Animal) // BaseEvent имеет FK AnimalId, указывающий на Animal
                .WithMany(a => a.Events) // Animal имеет коллекцию Events (ICollection<BaseEvent>)
                .HasForeignKey(e => e.AnimalId) // FK в BaseEvent
                .OnDelete(DeleteBehavior.Cascade); // Удаляем события, если удаляется животное (если это не архив)

            modelBuilder.Entity<BaseEvent>()
                .HasOne(e => e.EventType)
                .WithMany(et => et.Events)
                .HasForeignKey(e => e.EventTypeId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<BaseEvent>()
                .HasOne(e => e.Technician)
                .WithMany(u => u.EventsPerformed)
                .HasForeignKey(e => e.TechnicianId)
                .OnDelete(DeleteBehavior.SetNull);

            // Настройка Table-per-Type (TPT) для конкретных типов событий
            modelBuilder.Entity<BreedingEvent>().ToTable("BreedingEvents");
            modelBuilder.Entity<CalvingEvent>().ToTable("CalvingEvents");
            modelBuilder.Entity<PregnancyCheckEvent>().ToTable("PregnancyCheckEvents");
            modelBuilder.Entity<HealthEvent>().ToTable("HealthEvents");
            modelBuilder.Entity<DryOffEvent>().ToTable("DryOffEvents");

            // Добавьте другие настройки отношений по мере необходимости
        }
    }
}