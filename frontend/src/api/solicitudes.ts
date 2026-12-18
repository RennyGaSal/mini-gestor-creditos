import type { SolicitudCredito, NuevaSolicitud } from '../types/solicitud'

const API_URL = 'http://localhost:5241/api/solicitudes'

export async function obtenerSolicitudes(): Promise<SolicitudCredito[]> {
  const respuesta = await fetch(API_URL)
  if (!respuesta.ok) {
    throw new Error(`Error ${respuesta.status} al cargar las solicitudes`)
  }
  return respuesta.json()
}

interface ErroresValidacion {
  errors: Record<string, string[]>
}

export async function crearSolicitud(datos: NuevaSolicitud): Promise<SolicitudCredito> {
  const respuesta = await fetch(API_URL, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(datos),
  })

  if (respuesta.status === 400) {
    const problema: ErroresValidacion = await respuesta.json()
    throw new Error(Object.values(problema.errors).flat().join(' '))
  }
  if (!respuesta.ok) {
    throw new Error(`Error ${respuesta.status} al crear la solicitud`)
  }
  return respuesta.json()
}