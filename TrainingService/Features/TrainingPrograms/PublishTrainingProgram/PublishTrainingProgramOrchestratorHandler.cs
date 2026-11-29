using MediatR;
using TrainingService.Domain.Enums;
using TrainingService.Dtos.Shared;
using TrainingService.Features.TrainingPrograms.ArchiveTrainingProgram;
using TrainingService.Features.TrainingPrograms.CheckProgramPublishReadiness;
using TrainingService.Infrastructure.DataAccess;

namespace TrainingService.Features.TrainingPrograms.PublishTrainingProgram {
    public class PublishTrainingProgramOrchestratorHandler : IRequestHandler<PublishTrainingProgramOrchestrator, RequestResponse<Guid>> {

        private readonly IMediator mediator;
        private readonly IUnitOfWork unitOfWork;

        public PublishTrainingProgramOrchestratorHandler(IMediator mediator, IUnitOfWork unitOfWork) {
            this.mediator = mediator;
            this.unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<Guid>> Handle(PublishTrainingProgramOrchestrator request, CancellationToken cancellationToken) {


            await unitOfWork.BeginTransactionAsync();

            try {
                if (request == null)
                    return new RequestResponse<Guid> {
                        Success = false,
                        StatusCode = 400,
                        Message = "Request cannot be null."
                    };

                if (request.TrainingProgramId == Guid.Empty)
                    return new RequestResponse<Guid> {
                        Success = false,
                        StatusCode = 400,
                        Message = "Program Id is required."
                    };

                var readiness = await mediator.Send(new CheckProgramPublishReadinessQuery(request.TrainingProgramId),cancellationToken);

                if (!readiness.Success) {
                    await unitOfWork.RollbackTransactionAsync();
                    return new RequestResponse<Guid> {
                        Success = false,
                        StatusCode = readiness.StatusCode,
                        Message = readiness.Message
                    };
                }

                if (readiness.Data is null) {
                    await unitOfWork.RollbackTransactionAsync();

                    return new RequestResponse<Guid> {
                        Success = false,
                        StatusCode = 500,
                        Message = "Unable to validate program readiness."
                    };
                }

                if (!readiness.Data.IsReady) {
                    await unitOfWork.RollbackTransactionAsync();

                    return new RequestResponse<Guid> {
                        Success = false,
                        StatusCode = 409,
                        Message = string.Join(" ", readiness.Data.Errors)
                    };
                }

                var result = await mediator.Send(new ChangeTrainingProgramStatusCommand(request.TrainingProgramId,TrainingProgramStatus.Published),cancellationToken);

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
