using MediatR;
using TrainingService.Domain.Enums;
using TrainingService.Dtos.Shared;
using TrainingService.Features.TrainingPrograms.CheckTrainingProgramIsExist;
using TrainingService.Infrastructure.DataAccess;

namespace TrainingService.Features.TrainingPrograms.ArchiveTrainingProgram {
    public class ArchiveTrainingProgramOrchestratorHandler : IRequestHandler<ArchiveTrainingProgramOrchestrator, RequestResponse<Guid>> {

        private readonly IMediator mediator;
        private readonly IUnitOfWork unitOfWork;

        public ArchiveTrainingProgramOrchestratorHandler(IMediator mediator , IUnitOfWork unitOfWork) {
            this.mediator = mediator;
            this.unitOfWork = unitOfWork;
        }

       public async Task<RequestResponse<Guid>> Handle(ArchiveTrainingProgramOrchestrator request,CancellationToken cancellationToken) {

                if (request == null)
                    return new RequestResponse<Guid> {
                        Success = false,
                        StatusCode = 400,
                        Message = "Request cannot be null."
                    };

                if (request.ProgramId == Guid.Empty)
                    return new RequestResponse<Guid> {
                        Success = false,
                        StatusCode = 400,
                        Message = "Program ID is required."
                    };


                await unitOfWork.BeginTransactionAsync();

                try {

                    var program = await mediator.Send(new GetTrainingProgramDaysAndWeeksQuery(request.ProgramId),cancellationToken);

                    if (!program.Success) {
                        await unitOfWork.RollbackTransactionAsync();

                        return new RequestResponse<Guid> {
                            Success = false,
                            StatusCode = program.StatusCode,
                            Message = program.Message
                        };
                    }

                    if (program.Data is null) {
                        await unitOfWork.RollbackTransactionAsync();

                        return new RequestResponse<Guid> {
                            Success = false,
                            StatusCode = 500,
                            Message = "Unable to validate program."
                        };
                    }


                    if (program.Data.Status == TrainingProgramStatus.Archived) {
                        await unitOfWork.RollbackTransactionAsync();

                        return new RequestResponse<Guid> {
                            Success = false,
                            StatusCode = 409,
                            Message = "Training program is already archived."
                        };
                    }

                    var result = await mediator.Send(new ChangeTrainingProgramStatusCommand(request.ProgramId,TrainingProgramStatus.Archived),cancellationToken);


                    if (!result.Success) {
                        await unitOfWork.RollbackTransactionAsync();
                        return result;
                    }


                    await unitOfWork.CommitTransactionAsync();

                    return result;
                } catch {
                    await unitOfWork.RollbackTransactionAsync();
                    throw;
            }
       }
    }
}


