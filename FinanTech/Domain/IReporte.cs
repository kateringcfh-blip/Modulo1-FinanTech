namespace FinanTech.Domain;

public interface IReporte
{
    string Titulo { get; set; }
    string Contenido { get; set; }
    string Formato { get; set; }
    void Mostrar();
}
