export interface Categoria {
  id: number;
  nombre: string;
  orden: number;
}

export interface ExtraProducto {
  id: number;
  nombre: string;
  precioAdicional: number;
}

export interface Producto {
  id: number;
  nombre: string;
  etiqueta: string;
  descripcionCorta: string;
  descripcionLarga: string;
  datoDulce: string;
  alergenos: string;
  precio: number;
  imagenUrl: string;
  disponible: boolean;
  destacado: boolean;
  categoriaId: number;
  categoriaNombre: string;
  extras: ExtraProducto[];
}

export interface GuardarProductoRequest {
  nombre: string;
  etiqueta: string;
  descripcionCorta: string;
  descripcionLarga: string;
  datoDulce: string;
  alergenos: string;
  precio: number;
  imagenUrl: string;
  disponible: boolean;
  destacado: boolean;
  categoriaId: number;
}

export interface EliminarProductoResponse {
  eliminado: boolean;
  disponible?: boolean;
  mensaje: string;
}
