using FinanTech.Domain;

namespace FinanTech.Strategies.Entrega;

public class CarpetaCompartidaEntregaStrategy : ICanalEntregaStrategy
{
    public void Enviar(IReporte reporte) =>
        Console.WriteLine($"[Canal Carpeta Compartida] Guardando archivo '{reporte.Titulo}.{reporte.Formato.ToLower()}' en \\\\servidor-finantech\\shared\\reports\\");
}