import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ItemCarrito } from '../../models/carrito.model';
import { CrearPedidoRequest } from '../../models/pedido.model';
import { CarritoService } from '../../services/carrito.service';
import { PedidosService } from '../../services/pedidos.service';

@Component({
  selector: 'app-pago',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './pago.component.html',
  styleUrl: './pago.component.scss'
})
export class PagoComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);
  private readonly pedidosService = inject(PedidosService);
  readonly carritoService = inject(CarritoService);

  readonly horarios = [
    '09:30', '10:00', '10:30', '11:00', '11:30', '12:00', '12:30', '13:00',
    '13:30', '14:00', '14:30', '15:00', '15:30', '16:00', '16:30', '17:00',
    '17:30', '18:00', '18:30', '19:00', '19:30', '20:00'
  ];

  enviando = false;
  errorApi = '';

  readonly formulario = this.fb.nonNullable.group({
    nombreCliente: ['', [Validators.required, Validators.maxLength(150)]],
    telefono: ['', [Validators.required, Validators.pattern(/^(?:[\s-]*\d){10}[\s-]*$/)]],
    correo: ['', [Validators.required, Validators.email, Validators.maxLength(150)]],
    tipoRecogida: ['Lo antes posible', [Validators.required]],
    horaRecogida: [''],
    metodoPago: ['Tarjeta', [Validators.required]],
    numeroTarjeta: ['', [Validators.required, Validators.pattern(/^(?:\s*\d){16}\s*$/)]],
    vencimiento: ['', [Validators.required, Validators.pattern(/^(0[1-9]|1[0-2])\s*\/\s*\d{2}$/)]],
    cvv: ['', [Validators.required, Validators.pattern(/^\d{3,4}$/)]]
  });

  ngOnInit(): void {
    if (this.carritoService.items().length === 0) {
      this.router.navigate(['/carrito']);
    }
  }

  get tipoRecogida(): string {
    return this.formulario.controls.tipoRecogida.value;
  }

  get metodoPago(): string {
    return this.formulario.controls.metodoPago.value;
  }

  seleccionarTipoRecogida(tipo: 'Lo antes posible' | 'Elegir una hora'): void {
    this.formulario.controls.tipoRecogida.setValue(tipo);
    const controlHora = this.formulario.controls.horaRecogida;

    if (tipo === 'Elegir una hora') {
      controlHora.setValidators([Validators.required]);
    } else {
      controlHora.clearValidators();
      controlHora.setValue('');
    }
    controlHora.updateValueAndValidity();
  }

  seleccionarMetodoPago(metodo: 'Tarjeta' | 'Pagar al recoger'): void {
    this.formulario.controls.metodoPago.setValue(metodo);
    const { numeroTarjeta, vencimiento, cvv } = this.formulario.controls;

    if (metodo === 'Tarjeta') {
      numeroTarjeta.setValidators([Validators.required, Validators.pattern(/^(?:\s*\d){16}\s*$/)]);
      vencimiento.setValidators([Validators.required, Validators.pattern(/^(0[1-9]|1[0-2])\s*\/\s*\d{2}$/)]);
      cvv.setValidators([Validators.required, Validators.pattern(/^\d{3,4}$/)]);
    } else {
      numeroTarjeta.clearValidators();
      vencimiento.clearValidators();
      cvv.clearValidators();
    }

    numeroTarjeta.updateValueAndValidity();
    vencimiento.updateValueAndValidity();
    cvv.updateValueAndValidity();
  }

  precioLinea(item: ItemCarrito): number {
    return (item.precioBase + item.precioExtra) * item.cantidad;
  }

  mostrarError(campo: string): boolean {
    const control = this.formulario.get(campo);
    return Boolean(control && control.invalid && control.touched);
  }

  confirmarPedido(): void {
    this.errorApi = '';

    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      return;
    }

    const datos = this.formulario.getRawValue();
    const pedido: CrearPedidoRequest = {
      nombreCliente: datos.nombreCliente.trim(),
      telefono: datos.telefono.trim(),
      correo: datos.correo.trim(),
      tipoRecogida: datos.tipoRecogida,
      horaRecogida: datos.tipoRecogida === 'Elegir una hora' ? datos.horaRecogida : null,
      metodoPago: datos.metodoPago,
      items: this.carritoService.items().map((item) => ({
        productoId: item.productoId,
        extraId: item.extraId ?? null,
        cantidad: item.cantidad
      }))
    };

    this.enviando = true;
    this.pedidosService.crearPedido(pedido).subscribe({
      next: (respuesta) => {
        this.carritoService.vaciar();
        this.router.navigate(['/confirmacion', respuesta.folio]);
      },
      error: (error) => {
        this.errorApi =
          error?.error?.mensaje ??
          'No pudimos procesar tu pedido en este momento. Intenta de nuevo.';
        this.enviando = false;
      }
    });
  }
}
