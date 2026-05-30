namespace FinanTech.Strategies.Procesamiento;

public class AnalistaStrategy : IProcesamientoStrategy
{
    public string ProcesarDatos(string datosS) =>
            $"[Análisis Estadístico y Tendencias] Datos Procesados para Analista: {datosS} + (Cálculo de Desviación Estándar y Proyecciones)";
}
