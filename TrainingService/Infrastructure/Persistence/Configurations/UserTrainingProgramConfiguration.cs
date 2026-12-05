using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainingService.Domain.Entities;

namespace TrainingService.Infrastructure.Configurations {
    public class UserTrainingProgramConfiguration: IEntityTypeConfiguration<UserTrainingProgram> {
        public void Configure(EntityTypeBuilder<UserTrainingProgram> builder) {

            builder.ToTable("UserTrainingPrograms");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.UserId).IsRequired();

            builder.Property(x => x.TrainingProgramId).IsRequired();

            builder.Property(x => x.Status).IsRequired().HasConversion<int>();

            builder.Property(x => x.StartedAt).IsRequired();

            builder.Property(x => x.CompletedAt).IsRequired(false);

            builder.Property(x => x.StoppedAt).IsRequired(false);

            // Relationship with TrainingProgram

            builder.HasOne(x => x.TrainingProgram)
                .WithMany()
                .HasForeignKey(x => x.TrainingProgramId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relationship with WorkoutSessions

            builder.HasMany(x => x.WorkoutSessions)
                .WithOne(x => x.UserTrainingProgram)
                .HasForeignKey(x => x.UserTrainingProgramId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes

            builder.HasIndex(x => new {
                x.UserId,
                x.Status
            });

            builder.HasIndex(x => x.TrainingProgramId);
        }
    }
}