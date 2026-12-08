using TrainingService.Dtos.FitnessProfile;

namespace TrainingService.Infrastructure.HttpClients {
    public interface IFitnessProfileClient {

        Task<UserGoalDto> GetUserGoalAsync( CancellationToken cancellationToken);
    }
}
