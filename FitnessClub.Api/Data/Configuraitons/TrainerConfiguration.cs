using FitnessClub.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace FitnessClub.Api.Data.Configurations;

/// <summary>Fluent API налаштування таблиці Trainers.</summary>
public class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
{
    public void Configure(EntityTypeBuilder<Trainer> builder)
    {
        builder.ToTable("Trainers");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.FirstName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(t => t.LastName)
            .IsRequired()
            .HasMaxLength(50);

        // Email зберігається в нижньому регістрі (це робить TrainerService) і унікальний.
        builder.Property(t => t.Email)
            .IsRequired()
            .HasMaxLength(100);
        builder.HasIndex(t => t.Email).IsUnique();

        builder.Property(t => t.Phone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(t => t.Specialization)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.Experience).IsRequired();

        // Ті самі три тренери, що були в пам'яті (id 1–3 зберігаються,
        // на них посилаються початкові тренування).
        builder.HasData(
            new Trainer { Id = 1, FirstName = "Олексій", LastName = "Мельник", Email = "melnyk@gmail.com", Phone = "+380501234567", Specialization = "Силові тренування", Experience = 5 },
            new Trainer { Id = 2, FirstName = "Ірина", LastName = "Шевченко", Email = "shevchenko@gmail.com", Phone = "+380671234567", Specialization = "Йога", Experience = 3 },
            new Trainer { Id = 3, FirstName = "Максим", LastName = "Бондаренко", Email = "bondarenko@gmail.com", Phone = "+380931234567", Specialization = "Кардіотренування", Experience = 7 });
    }
}
