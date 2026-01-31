using System;

namespace SistemaBiblioteca
{
    // ==================== CLASE DETALLE PRÉSTAMO ====================
    public class DetallePrestamo
    {
        // Campos privados (6 campos en total)
        private Libro Libro;
        private int Cantidad;
        private int DiasPrestamo;
        private decimal MultaDiaria;
        private int DiasRetraso;
        private decimal SubtotalMulta;

        // Propiedades públicas
        public Libro libro
        {
            get { return Libro; }
            private set { Libro = value; }
        }

        public int cantidad
        {
            get { return Cantidad; }
            private set { Cantidad = value; }
        }

        public int diasPrestamo
        {
            get { return DiasPrestamo; }
            private set { DiasPrestamo = value; }
        }

        public decimal multaDiaria
        {
            get { return MultaDiaria; }
            private set { MultaDiaria = value; }
        }

        public int diasRetraso
        {
            get { return DiasRetraso; }
            set { DiasRetraso = value; } // Set público para actualizar retraso
        }

        public decimal subtotalMulta
        {
            get { return SubtotalMulta; }
            private set { SubtotalMulta = value; }
        }

        // Constructor
        public DetallePrestamo(Libro libro, int cantidad, int diasPrestamo, decimal multaDiaria, int diasRetraso)
        {
            this.Libro = libro;
            this.Cantidad = cantidad;
            this.DiasPrestamo = diasPrestamo;
            this.MultaDiaria = multaDiaria;
            this.DiasRetraso = diasRetraso;
            CalcularSubtotalMulta();
        }

        private void CalcularSubtotalMulta()
        {
            SubtotalMulta = DiasRetraso * MultaDiaria * Cantidad;
        }

        public void RecalcularMulta(int nuevoDiasRetraso)
        {
            DiasRetraso = nuevoDiasRetraso;
            CalcularSubtotalMulta();
        }

        public override string ToString()
        {
            return $"  {Libro.titulo} (ISBN: {Libro.isbn}) x{Cantidad} - {DiasPrestamo} días - Multa: ${SubtotalMulta:N2}";
        }
    }
}