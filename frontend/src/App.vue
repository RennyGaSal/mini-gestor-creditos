<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import type { SolicitudCredito, NuevaSolicitud } from './types/solicitud'
import { obtenerSolicitudes, crearSolicitud } from './api/solicitudes'
import { calcularCuota, esApta, PORCENTAJE_MAXIMO_CUOTA } from './utils/cuota'

const solicitudes = ref<SolicitudCredito[]>([])
const cargando = ref(true)
const error = ref<string | null>(null)

const form = reactive<NuevaSolicitud>({
  nombreSocio: '',
  ingresosMensuales: 0,
  monto: 0,
  plazoMeses: 0,
})

const hayDatos = computed(
  () => form.monto > 0 && form.plazoMeses > 0 && form.ingresosMensuales > 0,
)
const cuotaEstimada = computed(() => calcularCuota(form.monto, form.plazoMeses))
const topeCuota = computed(() => form.ingresosMensuales * PORCENTAJE_MAXIMO_CUOTA)
const aptaEstimada = computed(() => {
  return esApta(cuotaEstimada.value, form.ingresosMensuales)
})

const mensajeError = ref<string | null>(null)
const enviando = ref(false)
async function enviar() {
  mensajeError.value = null
  enviando.value = true
  try {
    const creada = await crearSolicitud(form)
    solicitudes.value.push(creada)
    Object.assign(form, { nombreSocio: '', ingresosMensuales: 0, monto: 0, plazoMeses: 0 })
  } catch (e) {
    mensajeError.value = e instanceof Error ? e.message : 'Error inesperado'
  } finally {
    enviando.value = false
  }
}

onMounted(async () => {
  try {
    solicitudes.value = await obtenerSolicitudes()
  } catch (e) {
    console.error(e)
    error.value = 'No se pudo conectar con la API. ¿Está encendida?'
  } finally {
    cargando.value = false
  }
})
</script>

<template>
  <main>
    <h1>Solicitudes de crédito</h1>

    <h2>Nueva solicitud</h2>
    <form @submit.prevent="enviar">
      <label>Socio <input v-model="form.nombreSocio" type="text" placeholder="Ej: Juan López" /></label>
      <label>Ingresos <input v-model.number="form.ingresosMensuales" type="number" /></label>
      <label>Monto <input v-model.number="form.monto" type="number" /></label>
      <label>Plazo (meses)<input v-model.number="form.plazoMeses" type="number" /></label>
      <button type="submit" :disabled="enviando || (hayDatos && !aptaEstimada)">Enviar solicitud</button>
    </form>
    <p v-if="mensajeError" class="error">{{ mensajeError }}</p>
    <div v-if="hayDatos" class="resumen">
      <p v-if="aptaEstimada" class="ok">✅ Dentro del límite</p>
      <p v-else class="aviso">⚠️ La cuota supera el 40% de los ingresos</p>
      <p>Cuota estimada: {{ cuotaEstimada.toFixed(2) }}</p>
      <p>Tope permitido (40% de ingresos): {{ topeCuota.toFixed(2) }}</p>
    </div>

    <p v-if="cargando">Cargando…</p>
    <p v-else-if="error" class="error">{{ error }}</p>

    <table v-else>
      <thead>
        <tr>
          <th>Id</th>
          <th>Socio</th>
          <th>Ingresos</th>
          <th>Monto</th>
          <th>Plazo (meses)</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="s in solicitudes" :key="s.id">
          <td>{{ s.id }}</td>
          <td>{{ s.nombreSocio }}</td>
          <td>{{ s.ingresosMensuales.toFixed(2) }}</td>
          <td>{{ s.monto }}</td>
          <td>{{ s.plazoMeses }}</td>
        </tr>
      </tbody>
    </table>
  </main>
</template>