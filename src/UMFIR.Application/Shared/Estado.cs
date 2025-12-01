namespace UMFIR.Shared
{
    public enum Estado
    {
        PENDIENTE,
        NOASISTIO,
        CANCELADA,
        CONFIRMADO,
        ENAUTORIZACION,
        RECHAZADA,
        AUTORIZADO,
        ENCONSULTA,
        COMPLETADA,
        PAGADO,
        VALIDADO, PROCESADO, ANULADO, CERRADO

    }
    public enum TipoMovimiento
    {
        TERAPIA,
        CONSULTA,
        PROCEDIMIENTO
    }
    public enum EstadoAutorizacion
    {
        PENDIENTE,
        PROCESADO,
        ENVIADO,
        PAGADO,
        ANULADO,
        RECHAZADO
    }
}
