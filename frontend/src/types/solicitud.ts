export interface SolicitudCredito {
    id: number
    nombreSocio: string
    ingresosMensuales: number
    monto: number
    plazoMeses: number
}

export type NuevaSolicitud = Omit<SolicitudCredito, 'id'>