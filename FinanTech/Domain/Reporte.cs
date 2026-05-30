namespace FinanTech.Domain;

public class Reporte : IReporte
{
    public string Titulo { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public string Formato { get; set; } = string.Empty;

    public void Mostrar()
    {
        Console.WriteLine($"\n=== [REPORTE {Formato.ToUpper()}] ===");
        Console.WriteLine($"Título: {Titulo}");
        Console.WriteLine($"Contenido: {Contenido}");
        Console.WriteLine("=========================\n");
    }
}
