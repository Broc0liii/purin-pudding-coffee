import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CrearReservaRequest } from '../../models/reserva.model';
import { ReservasService } from '../../services/reservas.service';

@Component({
  selector: 'app-visitanos',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './visitanos.component.html',
  styleUrl: './visitanos.component.scss'
})
export class VisitanosComponent {
  private readonly fb = inject(FormBuilder);
  private readonly reservasService = inject(ReservasService);

  readonly fechaMinima = this.obtenerFechaLocal();
  readonly opcionesPersonas = [1, 2, 3, 4, 5, 6];
  readonly horarios = [
    '09:00', '09:30', '10:00', '10:30', '11:00', '11:30',
    '12:00', '12:30', '13:00', '13:30', '14:00', '14:30',
    '15:00', '15:30', '16:00', '16:30', '17:00', '17:30',
    '18:00', '18:30', '19:00', '19:30', '20:00', '20:30'
  ];

  enviando = false;
  confirmacionMensaje = '';
  errorApi = '';

  readonly formulario = this.fb.nonNullable.group({
    nombre: ['', [Validators.required, Validators.maxLength(150)]],
    correo: ['', [Validators.required, Validators.email, Validators.maxLength(150)]],
    fecha: ['', [Validators.required]],
    hora: ['', [Validators.required]],
    numeroPersonas: [2, [Validators.required, Validators.min(1), Validators.max(6)]],
    notas: ['', [Validators.maxLength(500)]]
  });

  mostrarError(campo: string): boolean {
    const control = this.formulario.get(campo);
    return Boolean(control && control.invalid && control.touched);
  }

  enviarReserva(): void {
    this.confirmacionMensaje = '';
    this.errorApi = '';

    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      return;
    }

    const datos = this.formulario.getRawValue();
    const solicitud: CrearReservaRequest = {
      nombre: datos.nombre.trim(),
      correo: datos.correo.trim(),
      fecha: datos.fecha,
      hora: datos.hora,
      numeroPersonas: Number(datos.numeroPersonas),
      notas: datos.notas.trim() ? datos.notas.trim() : null
    };

    this.enviando = true;
    this.reservasService.crearReserva(solicitud).subscribe({
      next: (respuesta) => {
        this.confirmacionMensaje = `¡Recibimos tu solicitud de mesa para el ${respuesta.reserva.fecha} a las ${respuesta.reserva.hora}! Te confirmaremos por correo.`;
        this.formulario.reset({
          nombre: '',
          correo: '',
          fecha: '',
          hora: '',
          numeroPersonas: 2,
          notas: ''
        });
        this.enviando = false;
      },
      error: (error) => {
        this.errorApi =
          error?.error?.mensaje ??
          'No pudimos enviar tu solicitud de reserva. Intenta nuevamente.';
        this.enviando = false;
      }
    });
  }

  private obtenerFechaLocal(): string {
    const hoy = new Date();
    const anio = hoy.getFullYear();
    const mes = String(hoy.getMonth() + 1).padStart(2, '0');
    const dia = String(hoy.getDate()).padStart(2, '0');
    return `${anio}-${mes}-${dia}`;
  }
}
