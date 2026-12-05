using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainingService.Domain.Entities;

namespace TrainingService.Infrastructure.Persistence.Configurations {
    public class SessionExerciseConfiguration : IEntityTypeConfiguration<SessionExercise> {
        public void Configure(EntityTypeBuilder<SessionExercise> builder) {

            builder.ToTable("SessionExercises");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.WorkoutSessionId)
                .IsRequired();

            builder.Property(x => x.WorkoutExerciseId);

            builder.Property(x => x.CompletedSets)
                .IsRequired(false);

            builder.Property(x => x.CompletedReps)
                .IsRequired(false);

            builder.Property(x => x.DurationSeconds)
                .IsRequired(false);

            builder.Property(x => x.WeightKg)
                .HasPrecision(18, 2)
                .IsRequired(false);

            builder.Property(x => x.IsSkipped)
                .IsRequired()
                .HasDefaultValue(false);

            // Relationships
            builder.HasOne(x => x.WorkoutSession)
                .WithMany(x => x.SessionExercises)
                .HasForeignKey(x => x.WorkoutSessionId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(x => x.WorkoutExercise)
                .WithMany()
                .HasForeignKey(x => x.WorkoutExerciseId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes

            builder.HasIndex(x => new {
                x.WorkoutSessionId,
                x.WorkoutExerciseId
            })
            .IsUnique();

            builder.HasIndex(x => x.WorkoutExerciseId);
        }
    }
}