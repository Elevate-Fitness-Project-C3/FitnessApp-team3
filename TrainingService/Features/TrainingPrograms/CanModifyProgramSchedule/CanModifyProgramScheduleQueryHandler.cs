using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Dtos.Shared;
using TrainingService.Infrastructure.DataAccess;

namespace TrainingService.Features.TrainingPrograms.CanModifyProgramSchedule {
    public class CanModifyProgramScheduleQueryHandler : IRequestHandler<CanModifyProgramScheduleQuery , RequestResponse<bool>> {

        private readonly IGenericRepository<TrainingProgram> trainingProgramRepository;

        public CanModifyProgramScheduleQueryHandler(IGenericRepository<TrainingProgram> trainingProgramRepository) {

            this.trainingProgramRepository = trainingProgramRepository;

        }
        public async Task<RequestResponse<bool>> Handle(CanModifyProgramScheduleQuery request, CancellationToken cancellationToken) {

            if(request == null) 
                throw new ArgumentNullException(nameof(request));

            if (request.TrainingProgramId == Guid.Empty) 
                return new RequestResponse<bool> {
                    Success = false,
                    StatusCode = 404,
                    Message = "Training program ID cannot be empty."
                };

            var canModify = await trainingProgramRepository.GetAll()
                .AnyAsync(x =>
                x.Id == request.TrainingProgramId &&
                !x.IsDeleted &&
                x.Status == TrainingProgramStatus.Draft,
                cancellationToken);

            

            return new RequestResponse<bool> {
                Data = canModify,
                Success = true,
                StatusCode = 200,
                Message = canModify? "Program schedule can be modified.": "Program schedule cannot be modified."
            };

        }
    }
}
