using TrainingService.Dtos.Shared;


namespace TrainingService.ViewModels.Shared;

public static class Mapper{
  
    public static RequestPaginatedDto ToDto(this RequestPaginatedVM viewModel){
        return new RequestPaginatedDto{
            PageIndex = viewModel.PageIndex ?? 1,
            PageSize = viewModel.PageSize ?? 10
        };
    }
   
}