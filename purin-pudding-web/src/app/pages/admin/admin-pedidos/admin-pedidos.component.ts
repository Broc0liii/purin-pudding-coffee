import { DatePipe } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PedidoResponse } from '../../../models/pedido.model';
import { PedidosService } from '../../../services/pedidos.service';

@Component({
  selector: 'app-admin-pedidos',
  standalone: true,
  imports: [RouterLink, DatePipe],
  templateUrl: './admin-pedidos.component.html',
  styleUrl: './admin-pedidos.component.scss'
})
export class AdminPedidosComponent implements OnInit {
  private readonly pedidosService = inject(PedidosService);

  readonly estadosDisponibles = ['Confirmado', 'En preparación', 'Listo'];

  pedidos: PedidoResponse[] = [];
  cargando = true;
  error = '';

  ngOnInit(): void {
    this.cargarPedidos();
  }

  cargarPedidos(): void {
    this.cargando = true;
    this.error = '';

    this.pedidosService.getPedidos().subscribe({
      next: (pedidos) => {
        this.pedidos = pedidos;
        this.cargando = false;
      },
      error: () => {
        this.error = 'No pudimos cargar los pedidos.';
        this.cargando = false;
      }
    });
  }

  cambiarEstado(pedido: PedidoResponse, nuevoEstado: string): void {
    this.error = '';
    this.pedidosService.cambiarEstadoPedido(pedido.id, nuevoEstado).subscribe({
      next: (actualizado) => {
        const indice = this.pedidos.findIndex((p) => p.id === pedido.id);
        if (indice >= 0) {
          this.pedidos[indice] = actualizado;
        }
      },
      error: () => {
        this.error = `No se pudo actualizar el estado de ${pedido.folio}.`;
      }
    });
  }

  claseEstado(estado: string): string {
    if (estado === 'Listo') {
      return 'listo';
    }
    if (estado === 'En preparación') {
      return 'preparacion';
    }
    return 'confirmado';
  }
}
