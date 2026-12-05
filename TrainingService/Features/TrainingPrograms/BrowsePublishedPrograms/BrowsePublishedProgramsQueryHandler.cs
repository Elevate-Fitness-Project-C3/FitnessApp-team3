using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.TrainingPrograms;
using TrainingService.Features.TrainingPrograms.BrowsePublishedPrograms;
using TrainingService.Infrastructure.DataAccess;

namespace TrainingService.Features.TrainingPrograms.GetPublishedTrainingPrograms {
    public class BrowsePublishedProgramsQueryHandler : IRequestHandler<BrowsePublishedProgramsQuery, RequestResponse<PaginatedResult<GetTrainingProgramDto>>>{

        private readonly IGenericRepository<TrainingProgram> trainingProgramRepository;

        public BrowsePublishedProgramsQueryHandler(IGenericRepository<TrainingProgram> trainingProgramRepository) {
            this.trainingProgramRepository = trainingProgramRepository;
        }

        public async Task<RequestResponse<PaginatedResult<GetTrainingProgramDto>>> Handle(BrowsePublishedProgramsQuery request, CancellationToken cancellationToken) {

            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (request.RequestDto == null)
                return new RequestResponse<PaginatedResult<GetTrainingProgramDto>> {
                    Success = false,
                    StatusCode = 400,
                    Message = "Request DTO cannot be null."
                };


            if (request.RequestDto.PageIndex < 1 || request.RequestDto.PageSize is < 1 or > 100 ||
                ((long)request.RequestDto.PageIndex - 1) * request.RequestDto.PageSize > int.MaxValue)
                return new RequestResponse<PaginatedResult<GetTrainingProgramDto>> {
                    Success = false,
                    StatusCode = 400,
                    Message = "Invalid pagination parameters."
                };

            var query = trainingProgramRepository.GetAll()
                .AsNoTracking()
                .Where(x =>
                    x.Status == TrainingProgramStatus.Published &&
                    !x.IsDeleted);

            var totalCount = await query.CountAsync(cancellationToken);

            var programs = await query
                .OrderBy(x => x.Title)
                .ThenBy(x => x.Id)
                .Skip((request.RequestDto.PageIndex - 1) * request.RequestDto.PageSize)
                .Take(request.RequestDto.PageSize)
                .Select(x => new GetTrainingProgramDto {
                    Id = x.Id,
                    Title = x.Title,
                    Goal = x.Goal,
                    RequiredLevel = x.RequiredLevel,
                    DurationWeeks = x.DurationWeeks,
                    DaysPerWeek = x.DaysPerWeek,
                    AccessType = x.AccessType,
                    IsLocked = x.AccessType == ProgramAccessType.Premium
                })
                .ToListAsync(cancellationToken);

            var result = PaginatedResult<GetTrainingProgramDto>.Create(
                programs,
                totalCount,
                request.RequestDto.PageIndex,
                request.RequestDto.PageSize);

            return new RequestResponse<PaginatedResult<GetTrainingProgramDto>> {
                Data = result,
                Success = true,
                StatusCode = 200,
                Message = "Published training programs retrieved successfully."
            };
        }
    }
}
