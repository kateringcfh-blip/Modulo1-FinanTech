using FinanTech.Domain;

namespace FinanTech.Strategies.Entrega;
public interface ICanalEntregaStrategy
{
    void Enviar(IReporte reporte);
}
