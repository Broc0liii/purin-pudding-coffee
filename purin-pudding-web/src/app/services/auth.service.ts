import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../environments/environment';

export interface LoginResponse {
  token: string;
  nombre: string;
  correo: string;
}

const CLAVE_TOKEN = 'purin_token';
const CLAVE_ADMIN = 'purin_admin';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly apiUrl = `${environment.apiUrl}/auth`;

  login(correo: string, password: string): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${this.apiUrl}/login`, { correo, password })
      .pipe(
        tap((respuesta) => {
          localStorage.setItem(CLAVE_TOKEN, respuesta.token);
          localStorage.setItem(CLAVE_ADMIN, respuesta.nombre);
        })
      );
  }

  logout(): void {
    localStorage.removeItem(CLAVE_TOKEN);
    localStorage.removeItem(CLAVE_ADMIN);
    this.router.navigate(['/login']);
  }

  getToken(): string | null {
    return localStorage.getItem(CLAVE_TOKEN);
  }

  getNombreAdmin(): string | null {
    return localStorage.getItem(CLAVE_ADMIN);
  }

  estaAutenticado(): boolean {
    return Boolean(this.getToken());
  }
}
