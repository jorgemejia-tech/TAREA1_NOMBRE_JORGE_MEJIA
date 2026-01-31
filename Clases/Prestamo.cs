using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaBiblioteca
{
    // ==================== CLASE PRÉSTAMO ====================
    public class Prestamo
    {
        // Campos privados (11 campos en total)
        private string NumeroPrestamo;
        private Miembro Miembro;
        private DateTime FechaPrestamo;
        private DateTime FechaDevolucionEsperada;
        private DateTime FechaDevolucionReal;
        private List<DetallePrestamo> Detalles;
        private decimal TotalMulta;
        private bool Devuelto;
        private int TotalLibros;
        private string Observaciones;
        private bool Activo;

        // Propiedades públicas
        public string numeroPrestamo
        {
            get { return NumeroPrestamo; }
            private set { NumeroPrestamo = value; }
        }

        public Miembro miembro
        {
            get { return Miembro; }
            private set { Miembro = value; }
        }

        public DateTime fechaPrestamo
        {
            get { return FechaPrestamo; }
            private set { FechaPrestamo = value; }
        }

        public DateTime fechaDevolucionEsperada
        {
            get { return FechaDevolucionEsperada; }
            private set { FechaDevolucionEsperada = value; }
        }

        public DateTime fechaDevolucionReal
        {
            get { return FechaDevolucionReal; }
            set { FechaDevolucionReal = value; }
        }

        public List<DetallePrestamo> detalles
        {
            get { return Detalles; }
            private set { Detalles = value; }
        }

        public decimal totalMulta
        {
            get { return TotalMulta; }
            private set { TotalMulta = value; }
        }

        public bool devuelto
        {
            get { return Devuelto; }
            set { Devuelto = value; }
        }

        public int totalLibros
        {
            get { return TotalLibros; }
            private set { TotalLibros = value; }
        }

        public string observaciones
        {
            get { return Observaciones; }
            private set { Observaciones = value; }
        }

        public bool activo
        {
            get { return Activo; }
            set { Activo = value; }
        }

        // Constructor
        public Prestamo(string numeroPrestamo, Miembro miembro, DateTime fechaPrestamo,
                       DateTime fechaDevolucionEsperada, List<DetallePrestamo> detalles,
                       bool devuelto, string observaciones, bool activo)
        {
            this.NumeroPrestamo = numeroPrestamo;
            this.Miembro = miembro;
            this.FechaPrestamo = fechaPrestamo;
            this.FechaDevolucionEsperada = fechaDevolucionEsperada;
            this.FechaDevolucionReal = DateTime.MinValue;
            this.Detalles = detalles;
            this.Devuelto = devuelto;
            this.Observaciones = observaciones;
            this.Activo = activo;
            CalcularTotales();
        }

        private void CalcularTotales()
        {
            TotalMulta = Detalles.Sum(d => d.subtotalMulta);
            TotalLibros = Detalles.Sum(d => d.cantidad);
        }

        public void RecalcularMultas()
        {
            if (!Devuelto && DateTime.Now > FechaDevolucionEsperada)
            {
                int diasRetraso = (DateTime.Now - FechaDevolucionEsperada).Days;
                foreach (var detalle in Detalles)
                {
                    detalle.RecalcularMulta(diasRetraso);
                }
            }
            CalcularTotales();
        }

        public override string ToString()
        {
            string resultado = $"\n╔════════════════════════════════════════╗\n" +
                             $"║      PRÉSTAMO N° {NumeroPrestamo,-20}║\n" +
                             $"╚════════════════════════════════════════╝\n" +
                             $"Fecha Préstamo: {FechaPrestamo:dd/MM/yyyy HH:mm}\n" +
                             $"Fecha Devolución Esperada: {FechaDevolucionEsperada:dd/MM/yyyy}\n" +
                             $"Miembro: {Miembro.nombre} {Miembro.apellido}\n" +
                             $"Cédula: {Miembro.cedula}\n" +
                             $"Estado: {(Devuelto ? "DEVUELTO" : "ACTIVO")}\n";

            if (Devuelto && FechaDevolucionReal != DateTime.MinValue)
            {
                resultado += $"Fecha Devolución Real: {FechaDevolucionReal:dd/MM/yyyy HH:mm}\n";
            }

            resultado += $"────────────────────────────────────────\n" +
                        $"DETALLE DE LIBROS:\n";

            foreach (var detalle in Detalles)
            {
                resultado += detalle.ToString() + "\n";
            }

            resultado += $"────────────────────────────────────────\n" +
                        $"Total Libros: {TotalLibros}\n" +
                        $"TOTAL MULTA: ${TotalMulta:N2}\n" +
                        $"Activo: {(Activo ? "Sí" : "No")}\n";

            if (!string.IsNullOrWhiteSpace(Observaciones))
                resultado += $"\nObservaciones: {Observaciones}\n";

            return resultado;
        }
    }
}