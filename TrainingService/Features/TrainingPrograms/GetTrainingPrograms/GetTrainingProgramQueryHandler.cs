using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Dtos.Exercises;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.TrainingPrograms;
using TrainingService.Infrastructure.DataAccess;

namespace TrainingService.Features.TrainingPrograms.GetTrainingPrograms {
    public class GetTrainingProgramQueryHandler : IRequestHandler<GetTrainingProgramQuery, RequestResponse<PaginatedResult<GetTrainingProgramDto>>> {

        private readonly IGenericRepository<TrainingProgram> trainingProgramRepository;


        public GetTrainingProgramQueryHandler(IGenericRepository<TrainingProgram> trainingProgramRepository) {
            this.trainingProgramRepository = trainingProgramRepository;

        }



        async Task<RequestResponse<PaginatedResult<GetTrainingProgramDto>>> IRequestHandler<GetTrainingProgramQuery, RequestResponse<PaginatedResult<GetTrainingProgramDto>>>.Handle(GetTrainingProgramQuery request, CancellationToken cancellationToken) {

            if(request == null) 
                throw new ArgumentNullException(nameof(request));

            if (request.requestDto == null)
                return new RequestResponse<PaginatedResult<GetTrainingProgramDto>> {
                    Success = false,
                    StatusCode = 400,
                    Message = "Request DTO cannot be null."
                };



            if (request.requestDto.PageIndex < 1 || request.requestDto.PageSize is < 1 or > 100 ||
                ((long)request.requestDto.PageIndex - 1) * request.requestDto.PageSize > int.MaxValue)
                return new RequestResponse<PaginatedResult<GetTrainingProgramDto>> {
                    Success = false,
                    StatusCode = 400,
                    Message = "Invalid pagination parameters."
                };

            var training = trainingProgramRepository.GetAll().AsNoTracking().Where(e => !e.IsDeleted);

            var totalCount = await training.CountAsync(cancellationToken);

            var items = await training
                .OrderByDescending(e => e.CreatedAt)
                .ThenBy(e => e.Id)
                .Skip((request.requestDto.PageIndex - 1) * request.requestDto.PageSize)
                .Take(request.requestDto.PageSize)
                .Select(d => new GetTrainingProgramDto {
                    Id = d.Id,
                    Title = d.Title,
                    Description = d.Description,
                    Status = d.Status,
                    Goal = d.Goal,
                    RequiredLevel = d.RequiredLevel,
                    DurationWeeks = d.DurationWeeks,
                    DaysPerWeek = d.DaysPerWeek,
                    AccessType = d.AccessType
                })
                .ToListAsync(cancellationToken);

            if (items == null || !items.Any())
                return new RequestResponse<PaginatedResult<GetTrainingProgramDto>> {
                    Success = false,
                    StatusCode = 404,
                    Message = "No training programs found."
                };



            var result = PaginatedResult<GetTrainingProgramDto>.Create(
                items,
                totalCount,
                request.requestDto.PageIndex,
                request.requestDto.PageSize);

         

            return new RequestResponse<PaginatedResult<GetTrainingProgramDto>> {
                Data = result,
                StatusCode = 200,
                Success = true,
                Message = $"Training programs retrieved successfully. with total count {totalCount}"
            };
        }
    }
}
