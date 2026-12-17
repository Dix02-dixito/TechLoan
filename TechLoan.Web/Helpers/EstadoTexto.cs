namespace TechLoan.Web.Helpers
{
    // Textos y colores (clases de Bootstrap) para mostrar estados en las vistas.
    public static class EstadoTexto
    {
        public static string Solicitud(byte estado) => estado switch
        {
            1 => "En revisión",
            2 => "Aprobada · esperando recojo",
            3 => "Entregada",
            4 => "Devuelta",
            5 => "Rechazada",
            6 => "Cancelada",
            7 => "Reserva anulada",
            _ => "Desconocido"
        };

        public static string ClaseSolicitud(byte estado) => estado switch
        {
            1 => "text-bg-warning",
            2 => "text-bg-info",
            3 => "text-bg-primary",
            4 => "text-bg-success",
            5 => "text-bg-danger",
            6 => "text-bg-secondary",
            7 => "text-bg-dark",
            _ => "text-bg-secondary"
        };

        public static string ClaseEquipo(string estadoActual) => estadoActual switch
        {
            "Disponible" => "text-bg-success",
            "Reservado" => "text-bg-info",
            "Prestado" => "text-bg-primary",
            "En mantenimiento" => "text-bg-warning",
            "Dado de baja" => "text-bg-dark",
            _ => "text-bg-secondary"
        };
    }
}
