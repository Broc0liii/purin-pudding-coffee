import { Component, inject, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ProductoCardComponent } from '../../components/producto-card/producto-card.component';
import { Producto } from '../../models/catalogo.model';
import { CatalogoService } from '../../services/catalogo.service';

@Component({
  selector: 'app-inicio',
  standalone: true,
  imports: [RouterLink, ProductoCardComponent],
  templateUrl: './inicio.component.html',
  styleUrl: './inicio.component.scss'
})
export class InicioComponent implements OnInit {
  private readonly catalogoService = inject(CatalogoService);

  destacados: Producto[] = [];
  cargando = true;
  error = '';

  ngOnInit(): void {
    this.catalogoService.getProductos(undefined, true).subscribe({
      next: (productos) => {
        this.destacados = productos;
        this.cargando = false;
      },
      error: () => {
        this.error = 'No pudimos cargar los favoritos por el momento.';
        this.cargando = false;
      }
    });
  }
}
