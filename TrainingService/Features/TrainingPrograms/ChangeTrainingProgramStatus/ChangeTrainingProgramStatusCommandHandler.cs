using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Dtos.Shared;
using TrainingService.Infrastructure.DataAccess;

namespace TrainingService.Features.TrainingPrograms.ArchiveTrainingProgram {
    public class ChangeTrainingProgramStatusCommandHandler : IRequestHandler<ChangeTrainingProgramStatusCommand, RequestResponse<Guid>> {


        private readonly IGenericRepository<TrainingProgram> trainingProgramRepository;
        private readonly IUnitOfWork unitOfWork;
        public ChangeTrainingProgramStatusCommandHandler(IGenericRepository<TrainingProgram> trainingProgramRepository , IUnitOfWork unitOfWork) {
            this.trainingProgramRepository = trainingProgramRepository;
            this.unitOfWork = unitOfWork;
        }


        public async Task<RequestResponse<Guid>> Handle(ChangeTrainingProgramStatusCommand request, CancellationToken cancellationToken) {

            if(request == null) 
                throw new ArgumentNullException(nameof(request));



            if (request.TrainingProgramId == Guid.Empty) 
                return new RequestResponse<Guid> {
                    Success = false,
                    StatusCode = 404,
                    Message = "Training program ID cannot be empty."
                };


            var program = await trainingProgramRepository.GetAll()
                .Where(x => x.Id == request.TrainingProgramId && !x.IsDeleted)
                .FirstOrDefaultAsync(cancellationToken);

            if (program == null)
                return new RequestResponse<Guid> {
                    Data = Guid.Empty,
                    Success = false,
                    StatusCode = 404,
                    Message = "Training program not found"
                };

            if (program.Status == request.Status)
                   return  new RequestResponse<Guid> {
                    Data = Guid.Empty,
                    Success = false,
                    StatusCode = 409,
                    Message = $"Training program is already {request.Status}."
                };
       
            
            if (request.Status == TrainingProgramStatus.Published) {

                if (program.Status == TrainingProgramStatus.Published)
                    return new RequestResponse<Guid> {
                        Success = false,
                        StatusCode = 409,
                        Message = "The training program is already published."
                    };

                program.Status = TrainingProgramStatus.Published;
                program.PublishedAt = DateTime.Now;

            }


            if (request.Status == TrainingProgramStatus.Archived) {

                if (program.Status != TrainingProgramStatus.Published) {
                    return new RequestResponse<Guid> {
                        Success = false,
                        StatusCode = 409,
                        Message = "Only published programs can be archived."
                    };
                }

                program.Status = TrainingProgramStatus.Archived;
                program.ArchivedAt = DateTime.Now;

            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return new RequestResponse<Guid> {
                Data = program.Id,
                Success = true,
                StatusCode = 200,
                Message = "Training program changed successfully."
             };
        }
    }
}
