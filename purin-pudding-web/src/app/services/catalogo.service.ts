import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../environments/environment';
import {
  Categoria,
  EliminarProductoResponse,
  GuardarProductoRequest,
  Producto
} from '../models/catalogo.model';

@Injectable({
  providedIn: 'root'
})
export class CatalogoService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  getCategorias(): Observable<Categoria[]> {
    return this.http.get<Categoria[]>(`${this.apiUrl}/categorias`);
  }

  getProductos(
    categoriaId?: number,
    destacados?: boolean,
    soloDisponibles?: boolean
  ): Observable<Producto[]> {
    let params = new HttpParams();

    if (categoriaId !== undefined) {
      params = params.set('categoriaId', categoriaId);
    }
    if (destacados !== undefined) {
      params = params.set('destacados', destacados);
    }
    if (soloDisponibles !== undefined) {
      params = params.set('soloDisponibles', soloDisponibles);
    }

    return this.http.get<Producto[]>(`${this.apiUrl}/productos`, { params });
  }

  getProductoById(id: number): Observable<Producto> {
    return this.http.get<Producto>(`${this.apiUrl}/productos/${id}`);
  }

  crearProducto(dto: GuardarProductoRequest): Observable<Producto> {
    return this.http.post<Producto>(`${this.apiUrl}/productos`, dto);
  }

  actualizarProducto(id: number, dto: GuardarProductoRequest): Observable<Producto> {
    return this.http.put<Producto>(`${this.apiUrl}/productos/${id}`, dto);
  }

  cambiarDisponibilidad(id: number, disponible: boolean): Observable<Producto> {
    return this.http.patch<Producto>(`${this.apiUrl}/productos/${id}/disponibilidad`, {
      disponible
    });
  }

  eliminarProducto(id: number): Observable<EliminarProductoResponse> {
    return this.http.delete<EliminarProductoResponse>(`${this.apiUrl}/productos/${id}`);
  }
}
