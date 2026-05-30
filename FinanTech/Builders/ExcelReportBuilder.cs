using FinanTech.Domain;

namespace FinanTech.Builders;
public class ExcelReportBuilder : IReportBuilder
{
    private Reporte _reporte = new Reporte { Formato = "Excel" };
    public IReportBuilder DefinirTitulo(string titulo) { _reporte.Titulo = $"Celda_A1: {titulo}"; return this; }
    public IReportBuilder ConstruirCuerpo(string datos) { _reporte.Contenido += $"[Grid/Tablas Excel] {datos}\n"; return this; }
    public IReportBuilder AgregarMarcaAgua(string texto) { _reporte.Contenido += $"[Propiedad Excel Fondo: {texto}]\n"; return this; }
    public Reporte ObtenerReporte() => _reporte;
}