namespace Prueba_tecnica.Models;

public class Result
{
    public bool Feasible { get; set; }
    public List<Item> ChosenItems { get; set; } = new();
    public int TotalWeight { get; set; }
    public int TotalCalories { get; set; }
    public string Message { get; set; } = string.Empty;
}
