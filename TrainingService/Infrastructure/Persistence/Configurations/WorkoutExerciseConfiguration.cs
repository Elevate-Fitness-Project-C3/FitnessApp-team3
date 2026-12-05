using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainingService.Domain.Entities;

namespace TrainingService.Infrastructure.Configurations {
    public class WorkoutExerciseConfiguration: IEntityTypeConfiguration<WorkoutExercise> {
        public void Configure(EntityTypeBuilder<WorkoutExercise> builder) {

            builder.ToTable("WorkoutExercises");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Order).IsRequired();

            builder.Property(x => x.TargetSets).IsRequired(false);

            builder.Property(x => x.TargetReps).IsRequired(false);

            builder.Property(x => x.TargetDurationSeconds).IsRequired(false);

            builder.Property(x => x.Weight)
                .HasPrecision(18, 2);

            builder.HasOne(x => x.Workout)
                .WithMany(x => x.WorkoutExercises)
                .HasForeignKey(x => x.WorkoutId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Exercise)
                .WithMany(x => x.WorkoutExercises)
                .HasForeignKey(x => x.ExerciseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new {
                x.WorkoutId,
                x.Order
            })
            .IsUnique();

            builder.HasIndex(x => x.ExerciseId);
        }
    }
}