using System;
using System.Linq;

namespace SistemaBiblioteca
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            BdBiblioteca.leerTodosLosArchivos();

            bool salir = false;
            while (!salir)
            {
                MostrarMenuPrincipal();
                int opcion = Validaciones.LeerEntero("Seleccione una opción: ");

                switch (opcion)
                {
                    case 1:
                        MenuLibros();
                        break;
                    case 2:
                        MenuMiembros();
                        break;
                    case 3:
                        MenuPrestamos();
                        break;
                    case 0:
                        Console.WriteLine("\n👋 Gracias por usar el Sistema de Gestión de Biblioteca. ¡Hasta pronto!");
                        BdBiblioteca.grabarTodosLosArchivos();
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("❌ Opción no válida. Intente nuevamente.");
                        break;
                }
            }
        }

        static void MostrarMenuPrincipal()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════╗");
            Console.WriteLine("║     SISTEMA DE GESTIÓN DE BIBLIOTECA          ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝");
            Console.WriteLine("1. 📚 Gestión de Libros");
            Console.WriteLine("2. 👥 Gestión de Miembros");
            Console.WriteLine("3. 📋 Gestión de Préstamos");
            Console.WriteLine("0. 🚪 Salir");
            Console.WriteLine("════════════════════════════════════════════════");
        }

        // ==================== MÓDULO LIBROS ====================
        static void MenuLibros()
        {
            bool volver = false;
            while (!volver)
            {
                Console.WriteLine("\n╔════════════════════════════════════════════════╗");
                Console.WriteLine("║           GESTIÓN DE LIBROS                    ║");
                Console.WriteLine("╚════════════════════════════════════════════════╝");
                Console.WriteLine("1. ➕ Crear libro");
                Console.WriteLine("2. 📋 Consultar todos los libros");
                Console.WriteLine("3. 🔍 Consultar libro por ISBN");
                Console.WriteLine("4. ✏️  Actualizar libro");
                Console.WriteLine("5. 🗑️  Eliminar libro");
                Console.WriteLine("0. ⬅️  Volver al menú principal");
                Console.WriteLine("════════════════════════════════════════════════");

                int opcion = Validaciones.LeerEntero("Seleccione una opción: ");

                switch (opcion)
                {
                    case 1:
                        CrearLibro();
                        break;
                    case 2:
                        ConsultarTodosLosLibros();
                        break;
                    case 3:
                        ConsultarLibroPorISBN();
                        break;
                    case 4:
                        ActualizarLibro();
                        break;
                    case 5:
                        EliminarLibro();
                        break;
                    case 0:
                        volver = true;
                        break;
                    default:
                        Console.WriteLine("❌ Opción no válida.");
                        break;
                }
            }
        }

        static void CrearLibro()
        {
            Console.WriteLine("\n--- CREAR NUEVO LIBRO ---");

            string isbn = Validaciones.LeerCodigoUnico("ISBN: ",
                codigo => !BdBiblioteca.libros.Any(l => l.isbn == codigo));

            string titulo = Validaciones.LeerTexto("Título: ");
            string autor = Validaciones.LeerTexto("Autor: ");
            string editorial = Validaciones.LeerTexto("Editorial: ");
            int anioPublicacion = Validaciones.LeerEntero("Año de Publicación: ");
            decimal precioReposicion = Validaciones.LeerDecimal("Precio de Reposición: $");
            int paginas = Validaciones.LeerEntero("Número de Páginas: ");
            string categoria = Validaciones.LeerTexto("Categoría (Ej: Ficción, Ciencia, Historia): ");
            int stock = Validaciones.LeerEntero("Stock disponible: ");
            bool disponible = Validaciones.LeerBooleano("¿Está disponible para préstamo? (sí/no): ");
            DateTime fechaRegistro = DateTime.Now;

            Libro nuevoLibro = new Libro(isbn, titulo, autor, editorial, anioPublicacion,
                                        fechaRegistro, precioReposicion, paginas, disponible,
                                        categoria, stock);

            BdBiblioteca.libros.Add(nuevoLibro);
            BdBiblioteca.grabarArchivoLibros();

            Console.WriteLine("\n✅ Libro creado exitosamente:");
            Console.WriteLine(nuevoLibro);
        }

        static void ConsultarTodosLosLibros()
        {
            Console.WriteLine("\n--- LISTA DE TODOS LOS LIBROS ---");

            if (BdBiblioteca.libros.Count == 0)
            {
                Console.WriteLine("📭 No hay libros registrados.");
                return;
            }

            foreach (var libro in BdBiblioteca.libros)
            {
                Console.WriteLine(libro);
                Console.WriteLine("────────────────────────────────────────");
            }

            Console.WriteLine($"\n📊 Total de libros: {BdBiblioteca.libros.Count}");
        }

        static void ConsultarLibroPorISBN()
        {
            Console.WriteLine("\n--- CONSULTAR LIBRO POR ISBN ---");
            string isbn = Validaciones.LeerTexto("Ingrese el ISBN del libro: ");

            Libro libro = BdBiblioteca.libros.FirstOrDefault(l => l.isbn == isbn);

            if (libro != null)
            {
                Console.WriteLine(libro);
            }
            else
            {
                Console.WriteLine("❌ No se encontró ningún libro con ese ISBN.");
            }
        }

        static void ActualizarLibro()
        {
            Console.WriteLine("\n--- ACTUALIZAR LIBRO ---");
            string isbn = Validaciones.LeerTexto("Ingrese el ISBN del libro a actualizar: ");

            Libro libro = BdBiblioteca.libros.FirstOrDefault(l => l.isbn == isbn);

            if (libro == null)
            {
                Console.WriteLine("❌ No se encontró ningún libro con ese ISBN.");
                return;
            }

            Console.WriteLine("\nLibro encontrado:");
            Console.WriteLine(libro);

            Console.WriteLine("\n--- Ingrese los nuevos datos (o presione Enter para mantener el actual) ---");

            // Actualizar usando reflexión o crear nuevo objeto
            string titulo = Validaciones.LeerTexto($"Nuevo Título [{libro.titulo}]: ");
            string autor = Validaciones.LeerTexto($"Nuevo Autor [{libro.autor}]: ");
            string editorial = Validaciones.LeerTexto($"Nueva Editorial [{libro.editorial}]: ");
            int anioPublicacion = Validaciones.LeerEntero($"Nuevo Año de Publicación [{libro.anioPublicacion}]: ");
            decimal precioReposicion = Validaciones.LeerDecimal($"Nuevo Precio de Reposición [${libro.precioReposicion}]: $");
            int paginas = Validaciones.LeerEntero($"Nuevo Número de Páginas [{libro.paginas}]: ");
            string categoria = Validaciones.LeerTexto($"Nueva Categoría [{libro.categoria}]: ");
            int stock = Validaciones.LeerEntero($"Nuevo Stock [{libro.stock}]: ");
            bool disponible = Validaciones.LeerBooleano($"¿Disponible para préstamo? (sí/no) [{(libro.disponible ? "sí" : "no")}]: ");

            // Crear libro actualizado
            Libro libroActualizado = new Libro(isbn, titulo, autor, editorial, anioPublicacion,
                                              libro.fechaRegistro, precioReposicion, paginas,
                                              disponible, categoria, stock);

            // Reemplazar en la lista
            int index = BdBiblioteca.libros.IndexOf(libro);
            BdBiblioteca.libros[index] = libroActualizado;
            BdBiblioteca.grabarArchivoLibros();

            Console.WriteLine("\n✅ Libro actualizado exitosamente:");
            Console.WriteLine(libroActualizado);
        }

        static void EliminarLibro()
        {
            Console.WriteLine("\n--- ELIMINAR LIBRO ---");
            string isbn = Validaciones.LeerTexto("Ingrese el ISBN del libro a eliminar: ");

            Libro libro = BdBiblioteca.libros.FirstOrDefault(l => l.isbn == isbn);

            if (libro == null)
            {
                Console.WriteLine("❌ No se encontró ningún libro con ese ISBN.");
                return;
            }

            Console.WriteLine("\nLibro a eliminar:");
            Console.WriteLine(libro);

            bool confirmar = Validaciones.LeerBooleano("\n⚠️  ¿Está seguro de eliminar este libro? (sí/no): ");

            if (confirmar)
            {
                BdBiblioteca.libros.Remove(libro);
                BdBiblioteca.grabarArchivoLibros();
                Console.WriteLine("✅ Libro eliminado exitosamente.");
            }
            else
            {
                Console.WriteLine("❌ Eliminación cancelada.");
            }
        }
        // ==================== MÓDULO MIEMBROS ====================
        static void MenuMiembros()
        {
            bool volver = false;
            while (!volver)
            {
                Console.WriteLine("\n╔════════════════════════════════════════════════╗");
                Console.WriteLine("║           GESTIÓN DE MIEMBROS                  ║");
                Console.WriteLine("╚════════════════════════════════════════════════╝");
                Console.WriteLine("1. ➕ Crear miembro");
                Console.WriteLine("2. 📋 Consultar todos los miembros");
                Console.WriteLine("3. 🔍 Consultar miembro por código");
                Console.WriteLine("4. ✏️  Actualizar miembro");
                Console.WriteLine("5. 🗑️  Eliminar miembro");
                Console.WriteLine("0. ⬅️  Volver al menú principal");
                Console.WriteLine("════════════════════════════════════════════════");

                int opcion = Validaciones.LeerEntero("Seleccione una opción: ");

                switch (opcion)
                {
                    case 1:
                        CrearMiembro();
                        break;
                    case 2:
                        ConsultarTodosLosMiembros();
                        break;
                    case 3:
                        ConsultarMiembroPorCodigo();
                        break;
                    case 4:
                        ActualizarMiembro();
                        break;
                    case 5:
                        EliminarMiembro();
                        break;
                    case 0:
                        volver = true;
                        break;
                    default:
                        Console.WriteLine("❌ Opción no válida.");
                        break;
                }
            }
        }

        static void CrearMiembro()
        {
            Console.WriteLine("\n--- CREAR NUEVO MIEMBRO ---");

            string codigoMiembro = Validaciones.LeerCodigoUnico("Código de Miembro: ",
                codigo => !BdBiblioteca.miembros.Any(m => m.codigoMiembro == codigo));

            string cedula = Validaciones.LeerCodigoUnico("Cédula: ",
                codigo => !BdBiblioteca.miembros.Any(m => m.cedula == codigo));

            string nombre = Validaciones.LeerTexto("Nombre: ");
            string apellido = Validaciones.LeerTexto("Apellido: ");
            string telefono = Validaciones.LeerTexto("Teléfono: ");
            string email = Validaciones.LeerTexto("Email: ");
            string direccion = Validaciones.LeerTexto("Dirección: ");
            decimal multasPendientes = Validaciones.LeerDecimal("Multas Pendientes: $");
            int prestamosActivos = Validaciones.LeerEntero("Préstamos Activos: ");
            bool activo = Validaciones.LeerBooleano("¿Miembro activo? (sí/no): ");
            DateTime fechaRegistro = DateTime.Now;

            Miembro nuevoMiembro = new Miembro(codigoMiembro, cedula, nombre, apellido,
                                              telefono, email, direccion, fechaRegistro,
                                              multasPendientes, prestamosActivos, activo);

            BdBiblioteca.miembros.Add(nuevoMiembro);
            BdBiblioteca.grabarArchivoMiembros();

            Console.WriteLine("\n✅ Miembro creado exitosamente:");
            Console.WriteLine(nuevoMiembro);
        }

        static void ConsultarTodosLosMiembros()
        {
            Console.WriteLine("\n--- LISTA DE TODOS LOS MIEMBROS ---");

            if (BdBiblioteca.miembros.Count == 0)
            {
                Console.WriteLine("📭 No hay miembros registrados.");
                return;
            }

            foreach (var miembro in BdBiblioteca.miembros)
            {
                Console.WriteLine(miembro);
                Console.WriteLine("────────────────────────────────────────");
            }

            Console.WriteLine($"\n📊 Total de miembros: {BdBiblioteca.miembros.Count}");
        }

        static void ConsultarMiembroPorCodigo()
        {
            Console.WriteLine("\n--- CONSULTAR MIEMBRO POR CÓDIGO ---");
            string codigo = Validaciones.LeerTexto("Ingrese el código del miembro: ");

            Miembro miembro = BdBiblioteca.miembros.FirstOrDefault(m => m.codigoMiembro == codigo);

            if (miembro != null)
            {
                Console.WriteLine(miembro);
            }
            else
            {
                Console.WriteLine("❌ No se encontró ningún miembro con ese código.");
            }
        }

        static void ActualizarMiembro()
        {
            Console.WriteLine("\n--- ACTUALIZAR MIEMBRO ---");
            string codigo = Validaciones.LeerTexto("Ingrese el código del miembro a actualizar: ");

            Miembro miembro = BdBiblioteca.miembros.FirstOrDefault(m => m.codigoMiembro == codigo);

            if (miembro == null)
            {
                Console.WriteLine("❌ No se encontró ningún miembro con ese código.");
                return;
            }

            Console.WriteLine("\nMiembro encontrado:");
            Console.WriteLine(miembro);

            Console.WriteLine("\n--- Ingrese los nuevos datos ---");

            // La cédula no se puede cambiar (validación única)
            string nombre = Validaciones.LeerTexto($"Nuevo Nombre [{miembro.nombre}]: ");
            string apellido = Validaciones.LeerTexto($"Nuevo Apellido [{miembro.apellido}]: ");
            string telefono = Validaciones.LeerTexto($"Nuevo Teléfono [{miembro.telefono}]: ");
            string email = Validaciones.LeerTexto($"Nuevo Email [{miembro.email}]: ");
            string direccion = Validaciones.LeerTexto($"Nueva Dirección [{miembro.direccion}]: ");
            decimal multasPendientes = Validaciones.LeerDecimal($"Nuevas Multas Pendientes [${miembro.multasPendientes}]: $");
            int prestamosActivos = Validaciones.LeerEntero($"Nuevos Préstamos Activos [{miembro.prestamosActivos}]: ");
            bool activo = Validaciones.LeerBooleano($"¿Miembro activo? (sí/no) [{(miembro.activo ? "sí" : "no")}]: ");

            // Crear miembro actualizado
            Miembro miembroActualizado = new Miembro(codigo, miembro.cedula, nombre, apellido,
                                                    telefono, email, direccion, miembro.fechaRegistro,
                                                    multasPendientes, prestamosActivos, activo);

            // Reemplazar en la lista
            int index = BdBiblioteca.miembros.IndexOf(miembro);
            BdBiblioteca.miembros[index] = miembroActualizado;
            BdBiblioteca.grabarArchivoMiembros();

            Console.WriteLine("\n✅ Miembro actualizado exitosamente:");
            Console.WriteLine(miembroActualizado);
        }

        static void EliminarMiembro()
        {
            Console.WriteLine("\n--- ELIMINAR MIEMBRO ---");
            string codigo = Validaciones.LeerTexto("Ingrese el código del miembro a eliminar: ");

            Miembro miembro = BdBiblioteca.miembros.FirstOrDefault(m => m.codigoMiembro == codigo);

            if (miembro == null)
            {
                Console.WriteLine("❌ No se encontró ningún miembro con ese código.");
                return;
            }

            Console.WriteLine("\nMiembro a eliminar:");
            Console.WriteLine(miembro);

            // Validar que no tenga préstamos activos
            int prestamosActivos = BdBiblioteca.prestamos.Count(p =>
                p.miembro.codigoMiembro == codigo && !p.devuelto);

            if (prestamosActivos > 0)
            {
                Console.WriteLine($"\n❌ No se puede eliminar el miembro porque tiene {prestamosActivos} préstamo(s) activo(s).");
                return;
            }

            bool confirmar = Validaciones.LeerBooleano("\n⚠️  ¿Está seguro de eliminar este miembro? (sí/no): ");

            if (confirmar)
            {
                BdBiblioteca.miembros.Remove(miembro);
                BdBiblioteca.grabarArchivoMiembros();
                Console.WriteLine("✅ Miembro eliminado exitosamente.");
            }
            else
            {
                Console.WriteLine("❌ Eliminación cancelada.");
            }
        }
        // ==================== MÓDULO PRÉSTAMOS ====================
        static void MenuPrestamos()
        {
            bool volver = false;
            while (!volver)
            {
                Console.WriteLine("\n╔════════════════════════════════════════════════╗");
                Console.WriteLine("║           GESTIÓN DE PRÉSTAMOS                 ║");
                Console.WriteLine("╚════════════════════════════════════════════════╝");
                Console.WriteLine("1. ➕ Crear préstamo");
                Console.WriteLine("2. 📋 Consultar todos los préstamos");
                Console.WriteLine("3. 🔍 Consultar préstamo por número");
                Console.WriteLine("4. 📚 Registrar devolución de préstamo");
                Console.WriteLine("0. ⬅️  Volver al menú principal");
                Console.WriteLine("════════════════════════════════════════════════");

                int opcion = Validaciones.LeerEntero("Seleccione una opción: ");

                switch (opcion)
                {
                    case 1:
                        CrearPrestamo();
                        break;
                    case 2:
                        ConsultarTodosLosPrestamos();
                        break;
                    case 3:
                        ConsultarPrestamoPorNumero();
                        break;
                    case 4:
                        RegistrarDevolucion();
                        break;
                    case 0:
                        volver = true;
                        break;
                    default:
                        Console.WriteLine("❌ Opción no válida.");
                        break;
                }
            }
        }

        static void CrearPrestamo()
        {
            Console.WriteLine("\n--- CREAR NUEVO PRÉSTAMO ---");

            // Validar que existan miembros
            if (BdBiblioteca.miembros.Count == 0)
            {
                Console.WriteLine("❌ No hay miembros registrados. Debe crear un miembro primero.");
                return;
            }

            // Validar que existan libros
            if (BdBiblioteca.libros.Count == 0)
            {
                Console.WriteLine("❌ No hay libros registrados. Debe crear libros primero.");
                return;
            }

            string numeroPrestamo = Validaciones.LeerCodigoUnico("Número de Préstamo: ",
                codigo => !BdBiblioteca.prestamos.Any(p => p.numeroPrestamo == codigo));

            // Seleccionar miembro
            string codigoMiembro = Validaciones.LeerTexto("Código del Miembro: ");
            Miembro miembro = BdBiblioteca.miembros.FirstOrDefault(m => m.codigoMiembro == codigoMiembro);

            if (miembro == null)
            {
                Console.WriteLine("❌ No se encontró ningún miembro con ese código.");
                return;
            }

            if (!miembro.activo)
            {
                Console.WriteLine("❌ El miembro no está activo. No se puede realizar el préstamo.");
                return;
            }

            Console.WriteLine($"\n✅ Miembro encontrado: {miembro.nombre} {miembro.apellido}");

            DateTime fechaPrestamo = DateTime.Now;
            int diasPrestamo = Validaciones.LeerEntero("Días de préstamo (Ej: 7, 14, 30): ");
            DateTime fechaDevolucionEsperada = fechaPrestamo.AddDays(diasPrestamo);
            decimal multaDiaria = Validaciones.LeerDecimal("Multa por día de retraso: $");

            Console.WriteLine($"\nFecha de devolución esperada: {fechaDevolucionEsperada:dd/MM/yyyy}");

            // Crear detalles del préstamo
            var detalles = new System.Collections.Generic.List<DetallePrestamo>();
            bool agregarMasLibros = true;

            while (agregarMasLibros)
            {
                Console.WriteLine("\n--- Agregar libro al préstamo ---");
                string isbn = Validaciones.LeerTexto("ISBN del libro: ");
                Libro libro = BdBiblioteca.libros.FirstOrDefault(l => l.isbn == isbn);

                if (libro == null)
                {
                    Console.WriteLine("❌ No se encontró ningún libro con ese ISBN.");
                    continue;
                }

                if (!libro.disponible)
                {
                    Console.WriteLine("❌ El libro no está disponible para préstamo.");
                    continue;
                }

                if (libro.stock <= 0)
                {
                    Console.WriteLine("❌ No hay stock disponible de este libro.");
                    continue;
                }

                Console.WriteLine($"✅ Libro encontrado: {libro.titulo}");
                Console.WriteLine($"   Stock disponible: {libro.stock}");

                int cantidad = Validaciones.LeerEntero("Cantidad a prestar: ");

                if (cantidad > libro.stock)
                {
                    Console.WriteLine($"❌ Solo hay {libro.stock} unidades disponibles.");
                    continue;
                }

                // Crear detalle
                DetallePrestamo detalle = new DetallePrestamo(libro, cantidad, diasPrestamo, multaDiaria, 0);
                detalles.Add(detalle);

                // Actualizar stock del libro
                libro.stock -= cantidad;
                if (libro.stock == 0)
                {
                    libro.disponible = false;
                }

                Console.WriteLine($"✅ Libro agregado al préstamo. Stock restante: {libro.stock}");

                agregarMasLibros = Validaciones.LeerBooleano("\n¿Desea agregar otro libro? (sí/no): ");
            }

            if (detalles.Count == 0)
            {
                Console.WriteLine("❌ No se agregó ningún libro al préstamo. Operación cancelada.");
                return;
            }

            string observaciones = Validaciones.LeerTexto("Observaciones (opcional, presione Enter para omitir): ");
            if (string.IsNullOrWhiteSpace(observaciones))
            {
                observaciones = "Sin observaciones";
            }

            // Crear préstamo
            Prestamo nuevoPrestamo = new Prestamo(numeroPrestamo, miembro, fechaPrestamo,
                                                 fechaDevolucionEsperada, detalles, false,
                                                 observaciones, true);

            // Actualizar préstamos activos del miembro
            miembro.prestamosActivos++;

            BdBiblioteca.prestamos.Add(nuevoPrestamo);
            BdBiblioteca.grabarArchivoPrestamos();
            BdBiblioteca.grabarArchivoLibros();
            BdBiblioteca.grabarArchivoMiembros();

            Console.WriteLine("\n✅ Préstamo creado exitosamente:");
            Console.WriteLine(nuevoPrestamo);
        }

        static void ConsultarTodosLosPrestamos()
        {
            Console.WriteLine("\n--- LISTA DE TODOS LOS PRÉSTAMOS ---");

            if (BdBiblioteca.prestamos.Count == 0)
            {
                Console.WriteLine("📭 No hay préstamos registrados.");
                return;
            }

            foreach (var prestamo in BdBiblioteca.prestamos)
            {
                // Recalcular multas si el préstamo está activo
                if (!prestamo.devuelto)
                {
                    prestamo.RecalcularMultas();
                }
                Console.WriteLine(prestamo);
                Console.WriteLine("════════════════════════════════════════");
            }

            Console.WriteLine($"\n📊 Total de préstamos: {BdBiblioteca.prestamos.Count}");
            Console.WriteLine($"📊 Préstamos activos: {BdBiblioteca.prestamos.Count(p => !p.devuelto)}");
            Console.WriteLine($"📊 Préstamos devueltos: {BdBiblioteca.prestamos.Count(p => p.devuelto)}");
        }

        static void ConsultarPrestamoPorNumero()
        {
            Console.WriteLine("\n--- CONSULTAR PRÉSTAMO POR NÚMERO ---");
            string numero = Validaciones.LeerTexto("Ingrese el número de préstamo: ");

            Prestamo prestamo = BdBiblioteca.prestamos.FirstOrDefault(p => p.numeroPrestamo == numero);

            if (prestamo != null)
            {
                // Recalcular multas si está activo
                if (!prestamo.devuelto)
                {
                    prestamo.RecalcularMultas();
                }
                Console.WriteLine(prestamo);
            }
            else
            {
                Console.WriteLine("❌ No se encontró ningún préstamo con ese número.");
            }
        }

        static void RegistrarDevolucion()
        {
            Console.WriteLine("\n--- REGISTRAR DEVOLUCIÓN DE PRÉSTAMO ---");
            string numero = Validaciones.LeerTexto("Ingrese el número de préstamo: ");

            Prestamo prestamo = BdBiblioteca.prestamos.FirstOrDefault(p => p.numeroPrestamo == numero);

            if (prestamo == null)
            {
                Console.WriteLine("❌ No se encontró ningún préstamo con ese número.");
                return;
            }

            if (prestamo.devuelto)
            {
                Console.WriteLine("❌ Este préstamo ya fue devuelto anteriormente.");
                Console.WriteLine($"Fecha de devolución: {prestamo.fechaDevolucionReal:dd/MM/yyyy HH:mm}");
                return;
            }

            Console.WriteLine("\nPréstamo encontrado:");
            prestamo.RecalcularMultas();
            Console.WriteLine(prestamo);

            bool confirmar = Validaciones.LeerBooleano("\n¿Confirmar devolución? (sí/no): ");

            if (!confirmar)
            {
                Console.WriteLine("❌ Devolución cancelada.");
                return;
            }

            // Registrar devolución
            prestamo.fechaDevolucionReal = DateTime.Now;
            prestamo.devuelto = true;

            // Restaurar stock de libros
            foreach (var detalle in prestamo.detalles)
            {
                Libro libro = BdBiblioteca.libros.FirstOrDefault(l => l.isbn == detalle.libro.isbn);
                if (libro != null)
                {
                    libro.stock += detalle.cantidad;
                    if (libro.stock > 0)
                    {
                        libro.disponible = true;
                    }
                }
            }

            // Actualizar préstamos activos del miembro
            Miembro miembro = BdBiblioteca.miembros.FirstOrDefault(m =>
                m.codigoMiembro == prestamo.miembro.codigoMiembro);
            if (miembro != null)
            {
                miembro.prestamosActivos--;
                if (prestamo.totalMulta > 0)
                {
                    miembro.multasPendientes += prestamo.totalMulta;
                }
            }

            BdBiblioteca.grabarTodosLosArchivos();

            Console.WriteLine("\n✅ Devolución registrada exitosamente.");

            if (prestamo.totalMulta > 0)
            {
                Console.WriteLine($"\n⚠️  MULTA GENERADA: ${prestamo.totalMulta:N2}");
                Console.WriteLine($"Esta multa ha sido agregada al registro del miembro.");
            }
            else
            {
                Console.WriteLine("\n✅ Devolución a tiempo. Sin multas.");
            }

            Console.WriteLine($"\nFecha de devolución: {prestamo.fechaDevolucionReal:dd/MM/yyyy HH:mm}");
        }
    }
}
