using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainingService.Domain.Entities;

namespace TrainingService.Infrastructure.Persistence.Configurations {
    public class WorkoutConfiguration: IEntityTypeConfiguration<Workout> {
        public void Configure(EntityTypeBuilder<Workout> builder) {

            builder.ToTable("Workouts", table => {

                table.HasCheckConstraint("CK_Workout_EstimatedDurationMinutes",
                    "[EstimatedDurationMinutes] > 0");

                table.HasCheckConstraint("CK_Workout_Difficulty",
                    "[Difficulty] IN (1, 2, 3)");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Difficulty)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(x => x.EstimatedDurationMinutes)
                .IsRequired();

            builder.HasIndex(x => x.Difficulty);

            builder.HasIndex(x => x.CreatedAt);
        }
    }
}