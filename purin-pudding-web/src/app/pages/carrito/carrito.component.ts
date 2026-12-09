import { Component, inject, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ProductoCardComponent } from '../../components/producto-card/producto-card.component';
import { ItemCarrito } from '../../models/carrito.model';
import { Producto } from '../../models/catalogo.model';
import { CarritoService } from '../../services/carrito.service';
import { CatalogoService } from '../../services/catalogo.service';

@Component({
  selector: 'app-carrito',
  standalone: true,
  imports: [RouterLink, ProductoCardComponent],
  templateUrl: './carrito.component.html',
  styleUrl: './carrito.component.scss'
})
export class CarritoComponent implements OnInit {
  readonly carritoService = inject(CarritoService);
  private readonly catalogoService = inject(CatalogoService);

  recomendados: Producto[] = [];

  ngOnInit(): void {
    this.catalogoService.getProductos().subscribe({
      next: (productos) => {
        this.recomendados = productos.slice(0, 3);
      },
      error: () => {
        this.recomendados = [];
      }
    });
  }

  precioLinea(item: ItemCarrito): number {
    return (item.precioBase + item.precioExtra) * item.cantidad;
  }

  cambiarCantidad(indice: number, cambio: number): void {
    this.carritoService.cambiarCantidad(indice, cambio);
  }

  quitar(indice: number): void {
    this.carritoService.quitar(indice);
  }
}
