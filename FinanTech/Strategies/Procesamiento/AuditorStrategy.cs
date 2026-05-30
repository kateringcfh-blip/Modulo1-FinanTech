namespace FinanTech.Strategies.Procesamiento;

public class AuditorStrategy : IProcesamientoStrategy
{
    public string ProcesarDatos(string datosS) =>
        $"[Logs Completos y Trazabilidad] Detalle de Auditoría: {datosS} (Verificado 100%)";
}
