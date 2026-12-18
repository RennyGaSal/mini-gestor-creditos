export const PORCENTAJE_MAXIMO_CUOTA = 0.4

export function calcularCuota(monto: number, plazoMeses: number): number {
  if (plazoMeses <= 0) {
    return 0
  }
  return monto / plazoMeses
}

export function esApta(cuota: number, ingresosMensuales: number): boolean {
  return (cuota <= ingresosMensuales * PORCENTAJE_MAXIMO_CUOTA)
}