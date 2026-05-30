namespace FinanTech.Strategies.Procesamiento;

public class EjecutivoStrategy : IProcesamientoStrategy
{
    public string ProcesarDatos(string datosS) =>
        $"[Grafico de Alto Nivel y KPIs] Resumen Ejecutivo: {datosS.Substring(0, Math.Min(datosS.Length, 50))}...";
}
