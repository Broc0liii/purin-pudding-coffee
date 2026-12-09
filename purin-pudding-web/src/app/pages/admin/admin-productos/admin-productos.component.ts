import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import {
  Categoria,
  GuardarProductoRequest,
  Producto
} from '../../../models/catalogo.model';
import { CatalogoService } from '../../../services/catalogo.service';

@Component({
  selector: 'app-admin-productos',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './admin-productos.component.html',
  styleUrl: './admin-productos.component.scss'
})
export class AdminProductosComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly catalogoService = inject(CatalogoService);

  productos: Producto[] = [];
  categorias: Categoria[] = [];
  cargando = true;
  guardando = false;
  modalAbierto = false;
  productoEditandoId: number | null = null;
  mensajeExito = '';
  mensajeError = '';

  readonly formulario = this.fb.nonNullable.group({
    nombre: ['', [Validators.required, Validators.maxLength(150)]],
    categoriaId: [0, [Validators.required, Validators.min(1)]],
    etiqueta: ['', [Validators.maxLength(100)]],
    precio: [0, [Validators.required, Validators.min(0.01)]],
    imagenUrl: ['', [Validators.maxLength(500)]],
    descripcionCorta: ['', [Validators.required, Validators.maxLength(250)]],
    descripcionLarga: ['', [Validators.maxLength(1000)]],
    datoDulce: ['', [Validators.maxLength(500)]],
    alergenos: ['', [Validators.maxLength(300)]],
    disponible: [true],
    destacado: [false]
  });

  ngOnInit(): void {
    this.catalogoService.getCategorias().subscribe({
      next: (categorias) => {
        this.categorias = categorias;
      }
    });

    this.cargarProductos();
  }

  cargarProductos(): void {
    this.cargando = true;
    this.catalogoService.getProductos().subscribe({
      next: (productos) => {
        this.productos = productos;
        this.cargando = false;
      },
      error: () => {
        this.mensajeError = 'No pudimos cargar los productos.';
        this.cargando = false;
      }
    });
  }

  abrirNuevo(): void {
    this.productoEditandoId = null;
    this.mensajeError = '';
    this.formulario.reset({
      nombre: '',
      categoriaId: this.categorias[0]?.id ?? 0,
      etiqueta: '',
      precio: 0,
      imagenUrl: '',
      descripcionCorta: '',
      descripcionLarga: '',
      datoDulce: '',
      alergenos: '',
      disponible: true,
      destacado: false
    });
    this.modalAbierto = true;
  }

  abrirEditar(producto: Producto): void {
    this.productoEditandoId = producto.id;
    this.mensajeError = '';
    this.formulario.reset({
      nombre: producto.nombre,
      categoriaId: producto.categoriaId,
      etiqueta: producto.etiqueta,
      precio: producto.precio,
      imagenUrl: producto.imagenUrl,
      descripcionCorta: producto.descripcionCorta,
      descripcionLarga: producto.descripcionLarga,
      datoDulce: producto.datoDulce,
      alergenos: producto.alergenos,
      disponible: producto.disponible,
      destacado: producto.destacado
    });
    this.modalAbierto = true;
  }

  cerrarModal(): void {
    this.modalAbierto = false;
  }

  mostrarError(campo: string): boolean {
    const control = this.formulario.get(campo);
    return Boolean(control && control.invalid && control.touched);
  }

  guardarProducto(): void {
    this.mensajeError = '';
    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      return;
    }

    const datos = this.formulario.getRawValue();
    const dto: GuardarProductoRequest = {
      nombre: datos.nombre.trim(),
      categoriaId: Number(datos.categoriaId),
      etiqueta: datos.etiqueta.trim(),
      precio: Number(datos.precio),
      imagenUrl: datos.imagenUrl.trim(),
      descripcionCorta: datos.descripcionCorta.trim(),
      descripcionLarga: datos.descripcionLarga.trim(),
      datoDulce: datos.datoDulce.trim(),
      alergenos: datos.alergenos.trim(),
      disponible: datos.disponible,
      destacado: datos.destacado
    };

    this.guardando = true;
    const peticion = this.productoEditandoId
      ? this.catalogoService.actualizarProducto(this.productoEditandoId, dto)
      : this.catalogoService.crearProducto(dto);

    peticion.subscribe({
      next: () => {
        this.guardando = false;
        this.modalAbierto = false;
        this.mensajeExito = this.productoEditandoId
          ? 'Producto actualizado correctamente.'
          : 'Producto creado correctamente.';
        this.cargarProductos();
      },
      error: (error) => {
        this.guardando = false;
        this.mensajeError =
          error?.error?.mensaje ?? 'No se pudo guardar el producto.';
      }
    });
  }

  alternarDisponibilidad(producto: Producto): void {
    this.mensajeExito = '';
    this.mensajeError = '';

    this.catalogoService
      .cambiarDisponibilidad(producto.id, !producto.disponible)
      .subscribe({
        next: (actualizado) => {
          const indice = this.productos.findIndex((p) => p.id === producto.id);
          if (indice >= 0) {
            this.productos[indice] = actualizado;
          }
          this.mensajeExito = `"${actualizado.nombre}" ahora está ${
            actualizado.disponible ? 'disponible' : 'agotado'
          }.`;
        },
        error: () => {
          this.mensajeError = 'No se pudo cambiar la disponibilidad.';
        }
      });
  }

  eliminar(producto: Producto): void {
    const confirmado = window.confirm(
      `¿Seguro que deseas eliminar "${producto.nombre}"?`
    );
    if (!confirmado) {
      return;
    }

    this.mensajeExito = '';
    this.mensajeError = '';

    this.catalogoService.eliminarProducto(producto.id).subscribe({
      next: (respuesta) => {
        this.mensajeExito = respuesta.mensaje;
        this.cargarProductos();
      },
      error: () => {
        this.mensajeError = 'No se pudo eliminar el producto.';
      }
    });
  }
}
