namespace Profiler.Api.Dto;

public class IdentifyResponseDto
{
    public string User { get; set; }
    public double Confidence { get; set; }
    public string Message { get; set; }
}
