import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../environments/environment';
import {
  CrearReservaRequest,
  ReservaCreadaResponse,
  ReservaResponse
} from '../models/reserva.model';

@Injectable({
  providedIn: 'root'
})
export class ReservasService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/reservas`;

  getReservas(): Observable<ReservaResponse[]> {
    return this.http.get<ReservaResponse[]>(this.apiUrl);
  }

  crearReserva(reserva: CrearReservaRequest): Observable<ReservaCreadaResponse> {
    return this.http.post<ReservaCreadaResponse>(this.apiUrl, reserva);
  }

  cambiarEstadoReserva(id: number, estado: string): Observable<ReservaResponse> {
    return this.http.patch<ReservaResponse>(`${this.apiUrl}/${id}/estado`, { estado });
  }
}
