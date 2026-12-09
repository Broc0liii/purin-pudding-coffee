import { Component, inject, OnInit } from '@angular/core';
import { ReservaResponse } from '../../../models/reserva.model';
import { ReservasService } from '../../../services/reservas.service';

@Component({
  selector: 'app-admin-reservas',
  standalone: true,
  imports: [],
  templateUrl: './admin-reservas.component.html',
  styleUrl: './admin-reservas.component.scss'
})
export class AdminReservasComponent implements OnInit {
  private readonly reservasService = inject(ReservasService);

  reservas: ReservaResponse[] = [];
  cargando = true;
  error = '';

  ngOnInit(): void {
    this.cargarReservas();
  }

  cargarReservas(): void {
    this.cargando = true;
    this.error = '';

    this.reservasService.getReservas().subscribe({
      next: (reservas) => {
        this.reservas = reservas;
        this.cargando = false;
      },
      error: () => {
        this.error = 'No pudimos cargar las reservas.';
        this.cargando = false;
      }
    });
  }

  actualizarEstado(reserva: ReservaResponse, estado: 'Confirmada' | 'Cancelada'): void {
    this.error = '';
    this.reservasService.cambiarEstadoReserva(reserva.id, estado).subscribe({
      next: (actualizada) => {
        const indice = this.reservas.findIndex((r) => r.id === reserva.id);
        if (indice >= 0) {
          this.reservas[indice] = actualizada;
        }
      },
      error: () => {
        this.error = 'No se pudo actualizar el estado de la reserva.';
      }
    });
  }

  claseEstado(estado: string): string {
    if (estado === 'Confirmada') {
      return 'confirmada';
    }
    if (estado === 'Cancelada') {
      return 'cancelada';
    }
    return 'pendiente';
  }
}
