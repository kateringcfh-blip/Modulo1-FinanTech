using FinanTech.Domain;

namespace FinanTech.Builders;

public interface IReportBuilder
{
    IReportBuilder DefinirTitulo(string titulo);
    IReportBuilder ConstruirCuerpo(string datosProcesados);
    IReportBuilder AgregarMarcaAgua(string textoMarca);
    Reporte ObtenerReporte();
}