import { Component, inject } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { AdminPedidosComponent } from './admin-pedidos/admin-pedidos.component';
import { AdminProductosComponent } from './admin-productos/admin-productos.component';
import { AdminReservasComponent } from './admin-reservas/admin-reservas.component';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [AdminProductosComponent, AdminPedidosComponent, AdminReservasComponent],
  templateUrl: './admin.component.html',
  styleUrl: './admin.component.scss'
})
export class AdminComponent {
  private readonly authService = inject(AuthService);

  readonly nombreAdmin = this.authService.getNombreAdmin() ?? 'Administrador';
  pestanaActiva: 'productos' | 'pedidos' | 'reservas' = 'productos';

  cerrarSesion(): void {
    this.authService.logout();
  }
}
