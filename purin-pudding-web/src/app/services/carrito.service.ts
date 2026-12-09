import { computed, Injectable, signal } from '@angular/core';
import { ItemCarrito } from '../models/carrito.model';
import { ExtraProducto, Producto } from '../models/catalogo.model';

const CLAVE_CARRITO = 'purin_carrito';

@Injectable({
  providedIn: 'root'
})
export class CarritoService {
  private readonly listaItems = signal<ItemCarrito[]>(this.cargarDesdeStorage());

  readonly items = this.listaItems.asReadonly();
  readonly cantidadTotal = computed(() =>
    this.listaItems().reduce((total, item) => total + item.cantidad, 0)
  );
  readonly subtotal = computed(() =>
    this.listaItems().reduce(
      (total, item) => total + (item.precioBase + item.precioExtra) * item.cantidad,
      0
    )
  );

  agregar(producto: Producto, extra?: ExtraProducto, cantidad = 1): void {
    if (cantidad <= 0) {
      return;
    }

    const extraId = extra?.id;
    const actuales = [...this.listaItems()];
    const indiceExistente = actuales.findIndex(
      (item) => item.productoId === producto.id && item.extraId === extraId
    );

    if (indiceExistente >= 0) {
      const existente = actuales[indiceExistente];
      actuales[indiceExistente] = {
        ...existente,
        cantidad: existente.cantidad + cantidad
      };
    } else {
      actuales.push({
        productoId: producto.id,
        nombre: producto.nombre,
        imagenUrl: producto.imagenUrl,
        precioBase: producto.precio,
        extraId: extra?.id,
        extraNombre: extra?.nombre,
        precioExtra: extra?.precioAdicional ?? 0,
        cantidad
      });
    }

    this.guardar(actuales);
  }

  cambiarCantidad(indice: number, cambio: number): void {
    const actuales = [...this.listaItems()];
    const item = actuales[indice];
    if (!item) {
      return;
    }

    const nuevaCantidad = item.cantidad + cambio;
    if (nuevaCantidad <= 0) {
      actuales.splice(indice, 1);
    } else {
      actuales[indice] = { ...item, cantidad: nuevaCantidad };
    }

    this.guardar(actuales);
  }

  quitar(indice: number): void {
    const actuales = [...this.listaItems()];
    if (indice < 0 || indice >= actuales.length) {
      return;
    }

    actuales.splice(indice, 1);
    this.guardar(actuales);
  }

  vaciar(): void {
    this.guardar([]);
  }

  private guardar(items: ItemCarrito[]): void {
    this.listaItems.set(items);
    try {
      localStorage.setItem(CLAVE_CARRITO, JSON.stringify(items));
    } catch {
      return;
    }
  }

  private cargarDesdeStorage(): ItemCarrito[] {
    try {
      const guardado = localStorage.getItem(CLAVE_CARRITO);
      if (!guardado) {
        return [];
      }
      const datos = JSON.parse(guardado);
      return Array.isArray(datos) ? datos : [];
    } catch {
      return [];
    }
  }
}
