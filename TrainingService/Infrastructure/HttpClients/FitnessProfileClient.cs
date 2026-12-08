using System.Net.Http.Headers;
using TrainingService.Dtos.FitnessProfile;

namespace TrainingService.Infrastructure.HttpClients {
    public class FitnessProfileClient : IFitnessProfileClient {

        private readonly HttpClient httpClient;
        private readonly IHttpContextAccessor httpContextAccessor;



        public FitnessProfileClient(HttpClient httpClient,IHttpContextAccessor httpContextAccessor) {

            this.httpClient = httpClient;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<UserGoalDto> GetUserGoalAsync(CancellationToken cancellationToken) {

            var authorization = httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();

            if (!AuthenticationHeaderValue.TryParse(authorization, out var authHeader) || !string.Equals(authHeader.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) || string.IsNullOrWhiteSpace(authHeader.Parameter))
                throw new UnauthorizedAccessException("Bearer token is required.");

            var request = new HttpRequestMessage(HttpMethod.Get, "api/fitness-profile/goal");

            request.Headers.Authorization = authHeader;

            var response = await httpClient.SendAsync(request, cancellationToken);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<UserGoalResponseDto>(cancellationToken: cancellationToken);

            if (result == null || !result.Success || result.Data == null)
                throw new InvalidOperationException(result?.Message ?? "Failed to retrieve user goal.");

            return result.Data;
        }    
    }
}
