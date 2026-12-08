public class BodyMeasurementHistoryViewModel
{
    public IReadOnlyList<BodyMeasurementResponseViewModel> Items { get; set; }
        = new List<BodyMeasurementResponseViewModel>();

    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage { get; set; }
    public bool HasNextPage { get; set; }
}

public class BodyMeasurementResponseViewModel
{
    public decimal HeightCm { get; set; }
    public decimal WeightKg { get; set; }
    public DateTime RecordedAt { get; set; }
}


public class RecordBodyMeasurementViewModel
{
    public decimal HeightCm { get; set; }
    public decimal WeightKg { get; set; }
}