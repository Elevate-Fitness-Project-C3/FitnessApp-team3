using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.TrainingPrograms;
using TrainingService.Dtos.WorkoutPrograms;
using TrainingService.Infrastructure.DataAccess;
using static System.Reflection.Metadata.BlobBuilder;

namespace TrainingService.Features.TrainingPrograms.GetPublishedProgramDetails {
    public class GetPublishedProgramDetailsQueryHandler : IRequestHandler<GetPublishedProgramDetailsQuery, RequestResponse<PublishedProgramDetailsDto>> {

        private readonly IGenericRepository<TrainingProgram> trainingProgramRepository;
        public GetPublishedProgramDetailsQueryHandler(IGenericRepository<TrainingProgram> trainingProgramRepository) {
            this.trainingProgramRepository = trainingProgramRepository;
        }
        public async Task<RequestResponse<PublishedProgramDetailsDto>> Handle(GetPublishedProgramDetailsQuery request, CancellationToken cancellationToken) {

            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if(request.Id == Guid.Empty)
                return new RequestResponse<PublishedProgramDetailsDto> {
                    Success = false,
                    StatusCode = 400,
                    Message = "Training program ID cannot be empty."
                };

            var trainingProgram = await trainingProgramRepository
                    .GetAll().AsNoTracking().Where(x =>
                        x.Id == request.Id &&
                        !x.IsDeleted &&
                        x.Status == TrainingProgramStatus.Published)
                    .Select(x => new PublishedProgramDetailsDto {
                        Id = x.Id,
                        Title = x.Title,
                        RequiredLevel = x.RequiredLevel,
                        AccessType = x.AccessType,
                        DurationWeeks = x.DurationWeeks,
                        DaysPerWeek = x.DaysPerWeek,
                        Goal = x.Goal,
                        IsLocked = x.AccessType == ProgramAccessType.Premium,
                        Slots = x.ProgramWorkouts
                            .Where(p => !p.IsDeleted)
                            .OrderBy(p => p.WeekNumber)
                            .ThenBy(p => p.DayNumber)
                            .Select(p => new ProgramWorkoutSlotDto {
                                WeekNumber = p.WeekNumber,
                                DayNumber = p.DayNumber,
                                WorkoutId = p.WorkoutId,
                                WorkoutName = p.Workout.Title
                            })
                            .ToList()
                    })
                    .FirstOrDefaultAsync(cancellationToken);

            if (trainingProgram == null)
                return new RequestResponse<PublishedProgramDetailsDto> {
                    Success = false,
                    StatusCode = 404,
                    Message = "Published training program not found."
                };

            return new RequestResponse<PublishedProgramDetailsDto> {
                Data = trainingProgram,
                Success = true,
                StatusCode = 200,
                Message = "Training program retrieved successfully."
            };
        }
    }
}
