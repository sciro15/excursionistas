namespace Prueba_tecnica.Models;

public class History
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public int Cmin { get; set; }
    public int Wmax { get; set; }
    public int TotalCalories { get; set; }
    public int TotalWeight { get; set; }
    public string Resultado { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.Now;
}