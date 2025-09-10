namespace Prueba_tecnica.Models;

public class SolveRequest
{
    public List<Item> Item { get; set; } = new();
    public int Cmin { get; set; }
    public int Wmax { get; set; }
    public string Nombre { get; set; } = "";
}