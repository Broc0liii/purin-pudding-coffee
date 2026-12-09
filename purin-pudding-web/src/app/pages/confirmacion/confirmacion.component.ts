import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { PedidoResponse } from '../../models/pedido.model';
import { PedidosService } from '../../services/pedidos.service';

@Component({
  selector: 'app-confirmacion',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './confirmacion.component.html',
  styleUrl: './confirmacion.component.scss'
})
export class ConfirmacionComponent implements OnInit {
  private readonly ruta = inject(ActivatedRoute);
  private readonly pedidosService = inject(PedidosService);

  pedido: PedidoResponse | null = null;
  cargando = true;
  noEncontrado = false;
  error = '';

  get pasoActual(): number {
    switch (this.pedido?.estado) {
      case 'En preparación':
        return 2;
      case 'Listo':
        return 3;
      default:
        return 1;
    }
  }

  ngOnInit(): void {
    const folio = this.ruta.snapshot.paramMap.get('folio');
    if (!folio) {
      this.cargando = false;
      this.noEncontrado = true;
      return;
    }

    this.pedidosService.getPedidoPorFolio(folio).subscribe({
      next: (pedido) => {
        this.pedido = pedido;
        this.cargando = false;
      },
      error: (error) => {
        this.cargando = false;
        if (error?.status === 404) {
          this.noEncontrado = true;
        } else {
          this.error = 'No pudimos consultar tu pedido por el momento.';
        }
      }
    });
  }
}
