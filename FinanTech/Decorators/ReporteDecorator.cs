using FinanTech.Domain;

namespace FinanTech.Decorators;

public abstract class ReporteDecorator : IReporte
{
    protected readonly IReporte _reporteDecorado;

    protected ReporteDecorator(IReporte reporte)
    {
        _reporteDecorado = reporte;
    }

    public virtual string Titulo { get => _reporteDecorado.Titulo; set => _reporteDecorado.Titulo = value; }
    public virtual string Contenido { get => _reporteDecorado.Contenido; set => _reporteDecorado.Contenido = value; }
    public virtual string Formato { get => _reporteDecorado.Formato; set => _reporteDecorado.Formato = value; }

    public virtual void Mostrar() => _reporteDecorado.Mostrar();
}