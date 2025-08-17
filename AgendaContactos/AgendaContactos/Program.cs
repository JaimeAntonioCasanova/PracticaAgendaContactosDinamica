using System;

/// <summary>
/// Programa principal para gestionar la agenda de contactos mediante consola
/// </summary>
class Program
{
    private static ListaEnlazadaAgenda agenda = new ListaEnlazadaAgenda();

    static void Main(string[] args)
    {
        Console.Title = "Agenda de Contactos - Lista Enlazada";
        MostrarBienvenida();

        bool continuar = true;
        while (continuar)
        {
            continuar = MostrarMenuPrincipal();
        }

        MostrarDespedida();
    }

    /// <summary>
    /// Muestra el mensaje de bienvenida
    /// </summary>
    private static void MostrarBienvenida()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔══════════════════════════════════════════════════╗");
        Console.WriteLine("║            AGENDA DE CONTACTOS v1.0              ║");
        Console.WriteLine("║         Implementada con Lista Enlazada          ║");
        Console.WriteLine("╚══════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine("\n¡Bienvenido al sistema de gestión de contactos!");
        Console.WriteLine("Presiona cualquier tecla para continuar...");
        Console.ReadKey();
    }

    /// <summary>
    /// Muestra el menú principal y procesa la opción seleccionada
    /// </summary>
    /// <returns>True para continuar, False para salir</returns>
    private static bool MostrarMenuPrincipal()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("═══ MENÚ PRINCIPAL ═══");
        Console.ResetColor();

        Console.WriteLine("\n1. Agregar nuevo contacto");
        Console.WriteLine("2. Eliminar contacto");
        Console.WriteLine("3. Mostrar todos los contactos");
        Console.WriteLine("4. Limpiar agenda");
        Console.WriteLine("0. Salir");

        Console.Write("\nSelecciona una opción (0-6): ");

        string input = Console.ReadLine();

        switch (input)
        {
            case "1":
                AgregarContacto();
                break;
            case "2":
                EliminarContacto();
                break;
            case "3":
                MostrarContactos();
                break;
            case "4":
                LimpiarAgenda();
                break;
            case "5":
                return false;
            default:
                MostrarError("Opción no válida. Por favor selecciona una opción entre 0 y 6.");
                break;
        }

        return true;
    }

    /// <summary>
    /// Interfaz para agregar un nuevo contacto
    /// </summary>
    private static void AgregarContacto()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("═══ AGREGAR NUEVO CONTACTO ═══");
        Console.ResetColor();

        try
        {
            Console.Write("\nNombre: ");
            string nombre = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MostrarError("El nombre es obligatorio.");
                return;
            }

            Console.Write("Teléfono: ");
            string telefono = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(telefono))
            {
                MostrarError("El teléfono es obligatorio.");
                return;
            }

            Console.Write("Correo electrónico: ");
            string correo = Console.ReadLine()?.Trim();

            Contacto nuevoContacto = new Contacto(nombre, telefono, correo);
            agenda.AgregarContacto(nuevoContacto);
        }
        catch (Exception ex)
        {
            MostrarError($"Error al agregar contacto: {ex.Message}");
        }

        PausarPantalla();
    }

    /// <summary>
    /// Interfaz para eliminar un contacto
    /// </summary>
    private static void EliminarContacto()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("═══ ELIMINAR CONTACTO ═══");
        Console.ResetColor();

        if (agenda.EstaVacia)
        {
            MostrarError("No hay contactos para eliminar.");
            PausarPantalla();
            return;
        }

        Console.Write("\nIngresa el nombre del contacto a eliminar: ");
        string nombre = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(nombre))
        {
            MostrarError("Debes ingresar un nombre.");
            PausarPantalla();
            return;
        }

        // Mostrar el contacto antes de eliminarlo para confirmación
        Contacto contactoEncontrado = agenda.BuscarContacto(nombre);
        if (contactoEncontrado != null)
        {
            Console.WriteLine($"\nContacto encontrado:");
            Console.WriteLine($"  {contactoEncontrado}");
            Console.Write("\n¿Estás seguro de que deseas eliminarlo? (s/n): ");

            string confirmacion = Console.ReadLine()?.Trim().ToLower();
            if (confirmacion == "s" || confirmacion == "si" || confirmacion == "sí")
            {
                agenda.EliminarContacto(nombre);
            }
            else
            {
                Console.WriteLine("Eliminación cancelada.");
            }
        }
        else
        {
            agenda.EliminarContacto(nombre); // Esto mostrará el mensaje de error correspondiente
        }

        PausarPantalla();
    }

    /// <summary>
    /// Interfaz para mostrar todos los contactos
    /// </summary>
    private static void MostrarContactos()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("═══ LISTA DE CONTACTOS ═══");
        Console.ResetColor();

        agenda.MostrarContactos();
        PausarPantalla();
    }

    /// <summary>
    /// Interfaz para buscar un contacto específico
    /// </summary>
    private static void BuscarContacto()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("═══ BUSCAR CONTACTO ═══");
        Console.ResetColor();

        Console.Write("\nIngresa el nombre del contacto a buscar: ");
        string nombre = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(nombre))
        {
            MostrarError("Debes ingresar un nombre para buscar.");
            PausarPantalla();
            return;
        }

        Contacto contacto = agenda.BuscarContacto(nombre);

        if (contacto != null)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n✓ Contacto encontrado:");
            Console.ResetColor();
            Console.WriteLine($"  {contacto}");
        }
        else
        {
            MostrarError($"No se encontró ningún contacto con el nombre '{nombre}'.");
        }

        PausarPantalla();
    }

    /// <summary>
    /// Muestra las estadísticas de la agenda
    /// </summary>
    private static void MostrarEstadisticas()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("═══ ESTADÍSTICAS ═══");
        Console.ResetColor();

        agenda.MostrarEstadisticas();
        PausarPantalla();
    }

    /// <summary>
    /// Interfaz para limpiar toda la agenda
    /// </summary>
    private static void LimpiarAgenda()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("═══ LIMPIAR AGENDA ═══");
        Console.ResetColor();

        if (agenda.EstaVacia)
        {
            Console.WriteLine("\nLa agenda ya está vacía.");
            PausarPantalla();
            return;
        }

        Console.Write($"\n¿Estás seguro de que deseas eliminar todos los {agenda.Cantidad} contactos? (s/n): ");
        string confirmacion = Console.ReadLine()?.Trim().ToLower();

        if (confirmacion == "s" || confirmacion == "si" || confirmacion == "sí")
        {
            agenda.LimpiarAgenda();
            Console.WriteLine("Todos los contactos han sido eliminados.");
        }
        else
        {
            Console.WriteLine("Operación cancelada.");
        }

        PausarPantalla();
    }

    /// <summary>
    /// Muestra un mensaje de error con formato
    /// </summary>
    /// <param name="mensaje">Mensaje de error a mostrar</param>
    private static void MostrarError(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n❌ Error: {mensaje}");
        Console.ResetColor();
    }

    /// <summary>
    /// Pausa la pantalla esperando una tecla del usuario
    /// </summary>
    private static void PausarPantalla()
    {
        Console.WriteLine("\nPresiona cualquier tecla para continuar...");
        Console.ReadKey();
    }

    /// <summary>
    /// Muestra el mensaje de despedida
    /// </summary>
    private static void MostrarDespedida()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔══════════════════════════════════════════════════╗");
        Console.WriteLine("║              ¡Gracias por usar                   ║");
        Console.WriteLine("║            AGENDA DE CONTACTOS!                  ║");
        Console.WriteLine("║                                                  ║");
        Console.WriteLine("║           Desarrollado con C# y                  ║");
        Console.WriteLine("║             Lista Enlazada                       ║");
        Console.WriteLine("╚══════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}