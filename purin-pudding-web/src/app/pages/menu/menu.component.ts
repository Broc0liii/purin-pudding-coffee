import { Component, inject, OnInit } from '@angular/core';
import { ProductoCardComponent } from '../../components/producto-card/producto-card.component';
import { Categoria, Producto } from '../../models/catalogo.model';
import { CatalogoService } from '../../services/catalogo.service';

@Component({
  selector: 'app-menu',
  standalone: true,
  imports: [ProductoCardComponent],
  templateUrl: './menu.component.html',
  styleUrl: './menu.component.scss'
})
export class MenuComponent implements OnInit {
  private readonly catalogoService = inject(CatalogoService);

  categorias: Categoria[] = [];
  productos: Producto[] = [];
  categoriaActivaId: number | null = null;
  cargando = true;
  error = '';

  ngOnInit(): void {
    this.catalogoService.getCategorias().subscribe({
      next: (categorias) => {
        this.categorias = categorias;
      }
    });

    this.cargarProductos(null);
  }

  seleccionarCategoria(categoriaId: number | null): void {
    if (this.categoriaActivaId === categoriaId && !this.error) {
      return;
    }

    this.categoriaActivaId = categoriaId;
    this.cargarProductos(categoriaId);
  }

  cargarProductos(categoriaId: number | null): void {
    this.cargando = true;
    this.error = '';

    this.catalogoService.getProductos(categoriaId ?? undefined).subscribe({
      next: (productos) => {
        this.productos = productos;
        this.cargando = false;
      },
      error: () => {
        this.error = 'No pudimos conectar con la cafetería. Verifica que la API esté encendida e intenta de nuevo.';
        this.cargando = false;
      }
    });
  }
}
