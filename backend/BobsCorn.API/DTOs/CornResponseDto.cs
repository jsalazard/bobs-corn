namespace BobsCorn.API.DTOs;

public class CornResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Item { get; set; }
    public int TotalCorn { get; set; }
    public string? CustomerId { get; set; }
    public string? Error { get; set; }
    public object? Data { get; set; }
}