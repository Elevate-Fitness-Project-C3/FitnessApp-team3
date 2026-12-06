using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;

namespace TrainingService.Infrastructure.Persistence.Configurations {
    public class WorkoutSessionConfiguration: IEntityTypeConfiguration<WorkoutSession> {
        public void Configure(EntityTypeBuilder<WorkoutSession> builder) {

            builder.ToTable("WorkoutSessions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Status).IsRequired().HasConversion<int>();

            builder.HasOne(x => x.ProgramWorkout)
                .WithMany()
                .HasForeignKey(x => x.ProgramWorkoutId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new {
                x.UserTrainingProgramId,
                x.Status,
                x.ProgramWorkoutId
            });



            builder.HasIndex(x => x.UserId)
               .IsUnique()
               .HasFilter(
                   $"[Status] = {(int)WorkoutSessionStatus.InProgress} " +
                   "AND [IsDeleted] = 0")
               .HasDatabaseName(
                   "UX_WorkoutSessions_UserId_InProgress");
        }
    }
}