using System;

namespace SistemaBiblioteca
{
    // ==================== CLASE LIBRO ====================
    public class Libro
    {
        // Campos privados (11 campos en total)
        private string ISBN;
        private string Titulo;
        private string Autor;
        private string Editorial;
        private int AnioPublicacion;
        private DateTime FechaRegistro;
        private decimal PrecioReposicion;
        private int Paginas;
        private bool Disponible;
        private string Categoria;
        private int Stock;

        // Propiedades públicas
        public string isbn
        {
            get { return ISBN; }
            private set { ISBN = value; }
        }

        public string titulo
        {
            get { return Titulo; }
            private set { Titulo = value; }
        }

        public string autor
        {
            get { return Autor; }
            private set { Autor = value; }
        }

        public string editorial
        {
            get { return Editorial; }
            private set { Editorial = value; }
        }

        public int anioPublicacion
        {
            get { return AnioPublicacion; }
            private set { AnioPublicacion = value; }
        }

        public DateTime fechaRegistro
        {
            get { return FechaRegistro; }
            private set { FechaRegistro = value; }
        }

        public decimal precioReposicion
        {
            get { return PrecioReposicion; }
            private set { PrecioReposicion = value; }
        }

        public int paginas
        {
            get { return Paginas; }
            private set { Paginas = value; }
        }

        public bool disponible
        {
            get { return Disponible; }
            set { Disponible = value; } // Set público para actualizar disponibilidad
        }

        public string categoria
        {
            get { return Categoria; }
            private set { Categoria = value; }
        }

        public int stock
        {
            get { return Stock; }
            set { Stock = value; } // Set público para actualizar stock
        }

        // Constructor
        public Libro(string isbn, string titulo, string autor, string editorial,
                    int anioPublicacion, DateTime fechaRegistro, decimal precioReposicion,
                    int paginas, bool disponible, string categoria, int stock)
        {
            this.ISBN = isbn;
            this.Titulo = titulo;
            this.Autor = autor;
            this.Editorial = editorial;
            this.AnioPublicacion = anioPublicacion;
            this.FechaRegistro = fechaRegistro;
            this.PrecioReposicion = precioReposicion;
            this.Paginas = paginas;
            this.Disponible = disponible;
            this.Categoria = categoria;
            this.Stock = stock;
        }

        public override string ToString()
        {
            return $"\n--- LIBRO ---\n" +
                   $"ISBN: {ISBN}\n" +
                   $"Título: {Titulo}\n" +
                   $"Autor: {Autor}\n" +
                   $"Editorial: {Editorial}\n" +
                   $"Año de Publicación: {AnioPublicacion}\n" +
                   $"Precio de Reposición: ${PrecioReposicion:N2}\n" +
                   $"Páginas: {Paginas}\n" +
                   $"Stock: {Stock} unidades\n" +
                   $"Disponible: {(Disponible ? "Sí" : "No")}\n" +
                   $"Categoría: {Categoria}\n" +
                   $"Fecha Registro: {FechaRegistro:dd/MM/yyyy HH:mm}\n";
        }
    }
}