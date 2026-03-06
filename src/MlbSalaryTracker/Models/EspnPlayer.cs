namespace MlbSalaryTracker.Models;

public record EspnPlayer
{
    public required string Name { get; init; }
    public required string Team { get; init; }
    public required List<string> Positions { get; init; }
    public int EspnId { get; init; }
    public bool IsActive { get; init; }
}
