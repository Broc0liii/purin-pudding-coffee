export interface CrearPedidoItemRequest {
  productoId: number;
  extraId?: number | null;
  cantidad: number;
}

export interface CrearPedidoRequest {
  nombreCliente: string;
  telefono: string;
  correo: string;
  tipoRecogida: string;
  horaRecogida?: string | null;
  metodoPago: string;
  items: CrearPedidoItemRequest[];
}

export interface PedidoDetalleResponse {
  productoId: number;
  nombreProducto: string;
  extraSeleccionado?: string | null;
  precioUnitario: number;
  cantidad: number;
  subtotal: number;
}

export interface PedidoResponse {
  id: number;
  folio: string;
  nombreCliente: string;
  telefono: string;
  correo: string;
  tipoRecogida: string;
  horaRecogida?: string | null;
  metodoPago: string;
  estado: string;
  total: number;
  fechaCreacion: string;
  detalles: PedidoDetalleResponse[];
}
