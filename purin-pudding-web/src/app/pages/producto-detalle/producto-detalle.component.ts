import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { ProductoCardComponent } from '../../components/producto-card/producto-card.component';
import { ExtraProducto, Producto } from '../../models/catalogo.model';
import { CarritoService } from '../../services/carrito.service';
import { CatalogoService } from '../../services/catalogo.service';

@Component({
  selector: 'app-producto-detalle',
  standalone: true,
  imports: [RouterLink, ProductoCardComponent],
  templateUrl: './producto-detalle.component.html',
  styleUrl: './producto-detalle.component.scss'
})
export class ProductoDetalleComponent implements OnInit, OnDestroy {
  private readonly ruta = inject(ActivatedRoute);
  private readonly catalogoService = inject(CatalogoService);
  private readonly carritoService = inject(CarritoService);

  private suscripcionRuta?: Subscription;
  private temporizador: number | null = null;

  producto: Producto | null = null;
  recomendados: Producto[] = [];
  extraSeleccionado: ExtraProducto | undefined;
  cantidad = 1;
  cargando = true;
  noEncontrado = false;
  error = '';
  agregado = false;

  get precioTotalCalculado(): number {
    if (!this.producto) {
      return 0;
    }
    const precioExtra = this.extraSeleccionado?.precioAdicional ?? 0;
    return (this.producto.precio + precioExtra) * this.cantidad;
  }

  ngOnInit(): void {
    this.suscripcionRuta = this.ruta.paramMap.subscribe((parametros) => {
      const id = Number(parametros.get('id'));
      if (!id || Number.isNaN(id)) {
        this.cargando = false;
        this.noEncontrado = true;
        return;
      }

      this.cargarProducto(id);
    });
  }

  seleccionarExtra(extra: ExtraProducto): void {
    this.extraSeleccionado = extra;
  }

  cambiarCantidad(cambio: number): void {
    const nuevaCantidad = this.cantidad + cambio;
    if (nuevaCantidad >= 1) {
      this.cantidad = nuevaCantidad;
    }
  }

  agregarAlPedido(): void {
    if (!this.producto || !this.producto.disponible) {
      return;
    }

    this.carritoService.agregar(this.producto, this.extraSeleccionado, this.cantidad);
    this.agregado = true;

    if (this.temporizador) {
      window.clearTimeout(this.temporizador);
    }

    this.temporizador = window.setTimeout(() => {
      this.agregado = false;
      this.temporizador = null;
    }, 1500);
  }

  ngOnDestroy(): void {
    this.suscripcionRuta?.unsubscribe();
    if (this.temporizador) {
      window.clearTimeout(this.temporizador);
    }
  }

  private cargarProducto(id: number): void {
    this.cargando = true;
    this.noEncontrado = false;
    this.error = '';
    this.cantidad = 1;
    this.agregado = false;
    this.extraSeleccionado = undefined;
    window.scrollTo({ top: 0, behavior: 'smooth' });

    this.catalogoService.getProductoById(id).subscribe({
      next: (producto) => {
        this.producto = producto;
        this.extraSeleccionado = producto.extras[0];
        this.cargando = false;
        this.cargarRecomendados(producto.id);
      },
      error: (error) => {
        this.producto = null;
        this.cargando = false;
        if (error?.status === 404) {
          this.noEncontrado = true;
        } else {
          this.error = 'No pudimos cargar los detalles de este producto.';
        }
      }
    });
  }

  private cargarRecomendados(productoActualId: number): void {
    this.catalogoService.getProductos().subscribe({
      next: (productos) => {
        this.recomendados = productos
          .filter((producto) => producto.id !== productoActualId)
          .slice(0, 3);
      },
      error: () => {
        this.recomendados = [];
      }
    });
  }
}
