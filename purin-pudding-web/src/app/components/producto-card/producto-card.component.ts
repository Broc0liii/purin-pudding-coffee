import { Component, inject, Input, OnDestroy } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Producto } from '../../models/catalogo.model';
import { CarritoService } from '../../services/carrito.service';

@Component({
  selector: 'app-producto-card',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './producto-card.component.html',
  styleUrl: './producto-card.component.scss'
})
export class ProductoCardComponent implements OnDestroy {
  private readonly carritoService = inject(CarritoService);
  private temporizador: number | null = null;

  @Input({ required: true }) producto!: Producto;
  @Input() modo: 'inicio' | 'menu' = 'menu';

  agregado = false;

  agregarAlCarrito(): void {
    if (!this.producto.disponible) {
      return;
    }

    this.carritoService.agregar(this.producto, undefined, 1);
    this.agregado = true;

    if (this.temporizador) {
      window.clearTimeout(this.temporizador);
    }

    this.temporizador = window.setTimeout(() => {
      this.agregado = false;
      this.temporizador = null;
    }, 1200);
  }

  ngOnDestroy(): void {
    if (this.temporizador) {
      window.clearTimeout(this.temporizador);
    }
  }
}
