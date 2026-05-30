using FinanTech.Domain;

namespace FinanTech.Strategies.Entrega;

public class ApiEntregaStrategy : ICanalEntregaStrategy
{
    public void Enviar(IReporte reporte) =>
        Console.WriteLine($"[Canal API] Ejecutando POST /v1/reports con el payload del reporte en formato {reporte.Formato}...");
}