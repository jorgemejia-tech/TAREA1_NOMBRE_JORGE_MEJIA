using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SistemaBiblioteca
{
    // ==================== BASE DE DATOS ====================
    public static class BdBiblioteca
    {
        private static string archivoLibros = "libros.json";
        private static string archivoMiembros = "miembros.json";
        private static string archivoPrestamos = "prestamos.json";

        public static List<Libro> libros = new List<Libro>();
        public static List<Miembro> miembros = new List<Miembro>();
        public static List<Prestamo> prestamos = new List<Prestamo>();

        // ==================== MÉTODOS PARA LIBROS ====================
        public static void grabarArchivoLibros()
        {
            try
            {
                string json = JsonSerializer.Serialize(libros, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(archivoLibros, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al guardar libros: {ex.Message}");
            }
        }

        public static void leerArchivoLibros()
        {
            try
            {
                if (File.Exists(archivoLibros))
                {
                    string json = File.ReadAllText(archivoLibros);
                    libros = JsonSerializer.Deserialize<List<Libro>>(json) ?? new List<Libro>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al cargar libros: {ex.Message}");
                libros = new List<Libro>();
            }
        }

        // ==================== MÉTODOS PARA MIEMBROS ====================
        public static void grabarArchivoMiembros()
        {
            try
            {
                string json = JsonSerializer.Serialize(miembros, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(archivoMiembros, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al guardar miembros: {ex.Message}");
            }
        }

        public static void leerArchivoMiembros()
        {
            try
            {
                if (File.Exists(archivoMiembros))
                {
                    string json = File.ReadAllText(archivoMiembros);
                    miembros = JsonSerializer.Deserialize<List<Miembro>>(json) ?? new List<Miembro>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al cargar miembros: {ex.Message}");
                miembros = new List<Miembro>();
            }
        }

        // ==================== MÉTODOS PARA PRÉSTAMOS ====================
        public static void grabarArchivoPrestamos()
        {
            try
            {
                string json = JsonSerializer.Serialize(prestamos, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(archivoPrestamos, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al guardar préstamos: {ex.Message}");
            }
        }

        public static void leerArchivoPrestamos()
        {
            try
            {
                if (File.Exists(archivoPrestamos))
                {
                    string json = File.ReadAllText(archivoPrestamos);
                    prestamos = JsonSerializer.Deserialize<List<Prestamo>>(json) ?? new List<Prestamo>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al cargar préstamos: {ex.Message}");
                prestamos = new List<Prestamo>();
            }
        }

        // ==================== MÉTODOS GENERALES ====================
        public static void grabarTodosLosArchivos()
        {
            grabarArchivoLibros();
            grabarArchivoMiembros();
            grabarArchivoPrestamos();
        }

        public static void leerTodosLosArchivos()
        {
            leerArchivoLibros();
            leerArchivoMiembros();
            leerArchivoPrestamos();
        }
    }
}