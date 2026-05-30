using FinanTech.Domain;

namespace FinanTech.Decorators;

public class CompresionDecorator : ReporteDecorator
{
    public CompresionDecorator(IReporte reporte) : base(reporte) { }

    public override string Contenido
    {
        get => $"[COMPRIMIDO .GZ] {_reporteDecorado.Contenido.Replace("\n", "")}";
        set => _reporteDecorado.Contenido = value;
    }
}
