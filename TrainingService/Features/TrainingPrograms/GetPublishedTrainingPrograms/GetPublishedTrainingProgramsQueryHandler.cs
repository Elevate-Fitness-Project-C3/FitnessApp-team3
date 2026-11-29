using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.TrainingPrograms;
using TrainingService.Infrastructure.DataAccess;

namespace TrainingService.Features.TrainingPrograms.GetPublishedTrainingPrograms {
    public class GetPublishedTrainingProgramsQueryHandler : IRequestHandler<GetPublishedTrainingProgramsQuery, RequestResponse<PaginatedResult<GetTrainingProgramDto>>>{

        private readonly IGenericRepository<TrainingProgram> trainingProgramRepository;

        public GetPublishedTrainingProgramsQueryHandler(IGenericRepository<TrainingProgram> trainingProgramRepository) {
            this.trainingProgramRepository = trainingProgramRepository;
        }

        public async Task<RequestResponse<PaginatedResult<GetTrainingProgramDto>>> Handle(GetPublishedTrainingProgramsQuery request, CancellationToken cancellationToken) {

            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (request.RequestDto == null)
                return new RequestResponse<PaginatedResult<GetTrainingProgramDto>> {
                    Success = false,
                    StatusCode = 400,
                    Message = "Request DTO cannot be null."
                };



            var training =trainingProgramRepository.GetAll().AsNoTracking()
                .Where(x => x.Status == TrainingProgramStatus.Published
                            && !x.IsDeleted);

            var totalCount = await training.CountAsync(cancellationToken);

            var items = await training
                .OrderBy(e => e.Id)
                .Skip(request.RequestDto.PageIndex * request.RequestDto.PageSize)
                .Take(request.RequestDto.PageSize)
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

            var result = PaginatedResult<GetTrainingProgramDto>.Create(
                items,
                totalCount,
                request.RequestDto.PageIndex,
                request.RequestDto.PageSize);



            return new RequestResponse<PaginatedResult<GetTrainingProgramDto>> {
                Data = result,
                StatusCode = 200,
                Success = true,
                Message = $"Published training programs retrieved successfully. with total count {totalCount}"
            };
        }
    }
}
