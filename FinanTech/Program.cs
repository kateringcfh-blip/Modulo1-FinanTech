using FinanTech.Builders;
using FinanTech.Decorators;
using FinanTech.Domain;
using FinanTech.Strategies.Entrega;
using FinanTech.Strategies.Procesamiento;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== [CASO DE USO 3] GENERACIÓN PARA ANALISTAS ===");
        string datos = "Ingresos1: 5000, Ingresos2: 7000, Gastos1: 2000, Gastos2: 8000, Margen Neto: 60%";

        IProcesamientoStrategy procesamiento = new AnalistaStrategy();
        string datosEstadisticos = procesamiento.ProcesarDatos(datos);

        IReportBuilder builder = new CsvReportBuilder();
        Reporte reporteCsv = builder
            .DefinirTitulo("Matriz_Indicadores")
            .ConstruirCuerpo(datosEstadisticos)
            .AgregarMarcaAgua("PROPIEDAD INTELECTUAL FINANTECH")
            .ObtenerReporte();

        reporteCsv.Mostrar();

        ICanalEntregaStrategy canal = new CarpetaCompartidaEntregaStrategy();
        canal.Enviar(reporteCsv);

        /*
        Console.WriteLine("=== [CASO DE USO 2] GENERACIÓN PARA AUDITORÍA ===");
        string datos = "Ingresos1: 5000, Ingresos2: 7000, Gastos1: 2000, Gastos2: 8000, Margen Neto: 60%";

        IProcesamientoStrategy procesamiento = new AuditorStrategy();
        string datosDetallados = procesamiento.ProcesarDatos(datos);

        IReportBuilder builder = new ExcelReportBuilder();
        Reporte reporteExcel = builder
            .DefinirTitulo("Libro Diario y Trazabilidad Completa")
            .ConstruirCuerpo(datosDetallados)
            .AgregarMarcaAgua("REVISIÓN AUDITORÍA")
            .ObtenerReporte();

        IReporte reporte = new CompresionDecorator(reporteExcel);
        IReporte reporteSeguro = new CifradoDecorator(reporte);

        reporteSeguro.Mostrar();

        ICanalEntregaStrategy canal = new ApiEntregaStrategy();
        canal.Enviar(reporteSeguro);
        */
        /*
        Console.WriteLine("=== [CASO DE USO 1] GENERACIÓN PARA EJECUTIVOS ===");
        string datos = "Ingresos1: 5000, Ingresos2: 7000, Gastos1: 2000, Gastos2: 8000, Margen Neto: 60%";

        IProcesamientoStrategy procesamiento = new EjecutivoStrategy();
        string datosF = procesamiento.ProcesarDatos(datos);

        IReportBuilder builder = new PdfReportBuilder();
        Reporte reporteBase = builder
            .DefinirTitulo("Resumen Ejecutivo Financiero")
            .ConstruirCuerpo(datosF)
            .AgregarMarcaAgua("DIRECCIÓN GENERAL")
            .ObtenerReporte();

        reporteBase.Mostrar();

        ICanalEntregaStrategy canal = new CorreoEntregaStrategy();
        canal.Enviar(reporteBase);
        */
    }
}
