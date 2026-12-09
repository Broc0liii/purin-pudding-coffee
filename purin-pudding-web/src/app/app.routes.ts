import { Routes } from '@angular/router';
import { authGuard } from './guards/auth.guard';
import { AdminComponent } from './pages/admin/admin.component';
import { CarritoComponent } from './pages/carrito/carrito.component';
import { ConfirmacionComponent } from './pages/confirmacion/confirmacion.component';
import { InicioComponent } from './pages/inicio/inicio.component';
import { LoginComponent } from './pages/login/login.component';
import { MenuComponent } from './pages/menu/menu.component';
import { NosotrosComponent } from './pages/nosotros/nosotros.component';
import { PagoComponent } from './pages/pago/pago.component';
import { ProductoDetalleComponent } from './pages/producto-detalle/producto-detalle.component';
import { VisitanosComponent } from './pages/visitanos/visitanos.component';

export const routes: Routes = [
  { path: '', pathMatch: 'full', component: InicioComponent },
  { path: 'menu', component: MenuComponent },
  { path: 'menu/:id', component: ProductoDetalleComponent },
  { path: 'carrito', component: CarritoComponent },
  { path: 'pago', component: PagoComponent },
  { path: 'confirmacion/:folio', component: ConfirmacionComponent },
  { path: 'nosotros', component: NosotrosComponent },
  { path: 'visitanos', component: VisitanosComponent },
  { path: 'login', component: LoginComponent },
  { path: 'admin', canActivate: [authGuard], component: AdminComponent },
  { path: '**', redirectTo: '' }
];
