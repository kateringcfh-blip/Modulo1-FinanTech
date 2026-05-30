using FinanTech.Domain;

namespace FinanTech.Builders;

public class PdfReportBuilder : IReportBuilder
{
    private Reporte _reporte = new Reporte { Formato = "PDF" };
    public IReportBuilder DefinirTitulo(string titulo) { _reporte.Titulo = titulo; return this; }
    public IReportBuilder ConstruirCuerpo(string datos) { _reporte.Contenido += $"[Layout PDF] {datos}\n"; return this; }
    public IReportBuilder AgregarMarcaAgua(string texto) { _reporte.Contenido += $"[Watermark PDF: {texto}]\n"; return this; }
    public Reporte ObtenerReporte() => _reporte;
}