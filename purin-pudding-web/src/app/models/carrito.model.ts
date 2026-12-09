export interface ItemCarrito {
  productoId: number;
  nombre: string;
  imagenUrl: string;
  precioBase: number;
  extraId?: number;
  extraNombre?: string;
  precioExtra: number;
  cantidad: number;
}
