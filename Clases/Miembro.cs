using System;

namespace SistemaBiblioteca
{
    // ==================== CLASE MIEMBRO ====================
    public class Miembro
    {
        // Campos privados (11 campos en total)
        private string CodigoMiembro;
        private string Cedula;
        private string Nombre;
        private string Apellido;
        private string Telefono;
        private string Email;
        private string Direccion;
        private DateTime FechaRegistro;
        private decimal MultasPendientes;
        private int PrestamoActivos;
        private bool Activo;

        // Propiedades públicas
        public string codigoMiembro
        {
            get { return CodigoMiembro; }
            private set { CodigoMiembro = value; }
        }

        public string cedula
        {
            get { return Cedula; }
            private set { Cedula = value; }
        }

        public string nombre
        {
            get { return Nombre; }
            private set { Nombre = value; }
        }

        public string apellido
        {
            get { return Apellido; }
            private set { Apellido = value; }
        }

        public string telefono
        {
            get { return Telefono; }
            private set { Telefono = value; }
        }

        public string email
        {
            get { return Email; }
            private set { Email = value; }
        }

        public string direccion
        {
            get { return Direccion; }
            private set { Direccion = value; }
        }

        public DateTime fechaRegistro
        {
            get { return FechaRegistro; }
            private set { FechaRegistro = value; }
        }

        public decimal multasPendientes
        {
            get { return MultasPendientes; }
            set { MultasPendientes = value; } // Set público para actualizar multas
        }

        public int prestamosActivos
        {
            get { return PrestamoActivos; }
            set { PrestamoActivos = value; } // Set público para actualizar préstamos activos
        }

        public bool activo
        {
            get { return Activo; }
            private set { Activo = value; }
        }

        // Constructor
        public Miembro(string codigoMiembro, string cedula, string nombre, string apellido,
                      string telefono, string email, string direccion, DateTime fechaRegistro,
                      decimal multasPendientes, int prestamosActivos, bool activo)
        {
            this.CodigoMiembro = codigoMiembro;
            this.Cedula = cedula;
            this.Nombre = nombre;
            this.Apellido = apellido;
            this.Telefono = telefono;
            this.Email = email;
            this.Direccion = direccion;
            this.FechaRegistro = fechaRegistro;
            this.MultasPendientes = multasPendientes;
            this.PrestamoActivos = prestamosActivos;
            this.Activo = activo;
        }

        public override string ToString()
        {
            return $"\n--- MIEMBRO ---\n" +
                   $"Código Miembro: {CodigoMiembro}\n" +
                   $"Cédula: {Cedula}\n" +
                   $"Nombre Completo: {Nombre} {Apellido}\n" +
                   $"Teléfono: {Telefono}\n" +
                   $"Email: {Email}\n" +
                   $"Dirección: {Direccion}\n" +
                   $"Multas Pendientes: ${MultasPendientes:N2}\n" +
                   $"Préstamos Activos: {PrestamoActivos}\n" +
                   $"Activo: {(Activo ? "Sí" : "No")}\n" +
                   $"Fecha Registro: {FechaRegistro:dd/MM/yyyy HH:mm}\n";
        }
    }
}