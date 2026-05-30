using FinanTech.Domain;

namespace FinanTech.Builders;

public class CsvReportBuilder : IReportBuilder
{
    private Reporte _reporte = new Reporte { Formato = "CSV" };

    public IReportBuilder DefinirTitulo(string titulo) { _reporte.Titulo = titulo; return this; }
    public IReportBuilder ConstruirCuerpo(string datos) { _reporte.Contenido += $"ID,Indicador,Valor\n1,DatosAnalizados,\"{datos}\"\n"; return this; }
    public IReportBuilder AgregarMarcaAgua(string texto) { _reporte.Contenido += $"# MARCA DE AGUA: {texto}\n"; return this; }
    public Reporte ObtenerReporte() => _reporte;
}
