namespace MlbSalaryTracker.Models;

public class Player
{
    public required string Name { get; set; }
    public required string Team { get; set; }
    public required List<string> Positions { get; set; }
    public int Salary { get; set; }
    public SalarySource SalarySource { get; set; }
}
