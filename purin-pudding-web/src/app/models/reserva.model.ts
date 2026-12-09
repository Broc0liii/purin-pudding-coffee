export interface CrearReservaRequest {
  nombre: string;
  correo: string;
  fecha: string;
  hora: string;
  numeroPersonas: number;
  notas?: string | null;
}

export interface ReservaResponse {
  id: number;
  nombre: string;
  correo: string;
  fecha: string;
  hora: string;
  numeroPersonas: number;
  notas?: string | null;
  estado: string;
  fechaCreacion: string;
}

export interface ReservaCreadaResponse {
  mensaje: string;
  reserva: ReservaResponse;
}
