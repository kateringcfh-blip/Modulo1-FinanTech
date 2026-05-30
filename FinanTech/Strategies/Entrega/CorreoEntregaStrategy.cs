using FinanTech.Domain;

namespace FinanTech.Strategies.Entrega;

public class CorreoEntregaStrategy : ICanalEntregaStrategy
{
    public void Enviar(IReporte reporte) =>
        Console.WriteLine($"[Canal Correo] Enviando reporte '{reporte.Titulo}' adjunto como {reporte.Formato} a gerencia@finantech.com");
}
