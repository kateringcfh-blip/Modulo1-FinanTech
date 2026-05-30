using FinanTech.Domain;

namespace FinanTech.Decorators;

public  class CifradoDecorator : ReporteDecorator
{
    public CifradoDecorator(IReporte reporte) : base(reporte) { }

    public override string Contenido
    {
        get => $"[CIFRADO AES-256: {_reporteDecorado.Contenido.GetHashCode()}] Base64Encoded({Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(_reporteDecorado.Contenido))})";
        set => _reporteDecorado.Contenido = value;
    }
}
