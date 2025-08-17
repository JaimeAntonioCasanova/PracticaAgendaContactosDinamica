using System;

/// <summary>
/// Implementa una lista simplemente enlazada para gestionar una agenda de contactos
/// </summary>
public class ListaEnlazadaAgenda
{
    private Nodo cabeza; // Primer nodo de la lista
    private int cantidad; // Contador de contactos en la agenda

    /// <summary>
    /// Constructor por defecto - Inicializa una agenda vacía
    /// </summary>
    public ListaEnlazadaAgenda()
    {
        cabeza = null;
        cantidad = 0;
    }

    /// <summary>
    /// Propiedad que devuelve la cantidad de contactos en la agenda
    /// </summary>
    public int Cantidad
    {
        get { return cantidad; }
    }

    /// <summary>
    /// Propiedad que indica si la agenda está vacía
    /// </summary>
    public bool EstaVacia
    {
        get { return cabeza == null; }
    }

    /// <summary>
    /// Agrega un nuevo contacto al final de la lista
    /// </summary>
    /// <param name="contacto">Contacto a agregar</param>
    /// <returns>True si se agregó exitosamente, False en caso contrario</returns>
    public bool AgregarContacto(Contacto contacto)
    {
        // Validar que el contacto no sea nulo y sea válido
        if (contacto == null || !contacto.EsValido())
        {
            Console.WriteLine("Error: El contacto no es válido.");
            return false;
        }

        // Verificar si ya existe un contacto con el mismo nombre
        if (ExisteContacto(contacto.Nombre))
        {
            Console.WriteLine($"Error: Ya existe un contacto con el nombre '{contacto.Nombre}'.");
            return false;
        }

        Nodo nuevoNodo = new Nodo(contacto);

        // Si la lista está vacía, el nuevo nodo se convierte en la cabeza
        if (EstaVacia)
        {
            cabeza = nuevoNodo;
        }
        else
        {
            // Buscar el último nodo y agregar el nuevo al final
            Nodo actual = cabeza;
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }
            actual.Siguiente = nuevoNodo;
        }

        cantidad++;
        Console.WriteLine($"Contacto '{contacto.Nombre}' agregado exitosamente.");
        return true;
    }

    /// <summary>
    /// Elimina un contacto por nombre
    /// </summary>
    /// <param name="nombre">Nombre del contacto a eliminar</param>
    /// <returns>True si se eliminó exitosamente, False en caso contrario</returns>
    public bool EliminarContacto(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            Console.WriteLine("Error: El nombre no puede estar vacío.");
            return false;
        }

        if (EstaVacia)
        {
            Console.WriteLine("Error: La agenda está vacía.");
            return false;
        }

        // Caso especial: eliminar el primer nodo
        if (string.Equals(cabeza.Dato.Nombre, nombre, StringComparison.OrdinalIgnoreCase))
        {
            cabeza = cabeza.Siguiente;
            cantidad--;
            Console.WriteLine($"Contacto '{nombre}' eliminado exitosamente.");
            return true;
        }

        // Buscar el nodo a eliminar
        Nodo actual = cabeza;
        while (actual.Siguiente != null)
        {
            if (string.Equals(actual.Siguiente.Dato.Nombre, nombre, StringComparison.OrdinalIgnoreCase))
            {
                actual.Siguiente = actual.Siguiente.Siguiente;
                cantidad--;
                Console.WriteLine($"Contacto '{nombre}' eliminado exitosamente.");
                return true;
            }
            actual = actual.Siguiente;
        }

        Console.WriteLine($"Error: No se encontró un contacto con el nombre '{nombre}'.");
        return false;
    }

    /// <summary>
    /// Muestra todos los contactos de la agenda
    /// </summary>
    public void MostrarContactos()
    {
        if (EstaVacia)
        {
            Console.WriteLine("\n=== AGENDA VACÍA ===");
            Console.WriteLine("No hay contactos registrados en la agenda.");
            return;
        }

        Console.WriteLine($"\n=== AGENDA DE CONTACTOS ({cantidad} contactos) ===");
        Console.WriteLine(new string('-', 60));

        int contador = 1;
        Nodo actual = cabeza;
        while (actual != null)
        {
            Console.WriteLine($"{contador}. {actual.Dato}");
            actual = actual.Siguiente;
            contador++;
        }
        Console.WriteLine(new string('-', 60));
    }

    /// <summary>
    /// Busca un contacto por nombre y lo devuelve
    /// </summary>
    /// <param name="nombre">Nombre del contacto a buscar</param>
    /// <returns>El contacto si se encuentra, null en caso contrario</returns>
    public Contacto BuscarContacto(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre) || EstaVacia)
        {
            return null;
        }

        Nodo actual = cabeza;
        while (actual != null)
        {
            if (string.Equals(actual.Dato.Nombre, nombre, StringComparison.OrdinalIgnoreCase))
            {
                return actual.Dato;
            }
            actual = actual.Siguiente;
        }

        return null;
    }

    /// <summary>
    /// Verifica si existe un contacto con el nombre especificado
    /// </summary>
    /// <param name="nombre">Nombre a verificar</param>
    /// <returns>True si existe, False en caso contrario</returns>
    public bool ExisteContacto(string nombre)
    {
        return BuscarContacto(nombre) != null;
    }

    /// <summary>
    /// Limpia toda la agenda eliminando todos los contactos
    /// </summary>
    public void LimpiarAgenda()
    {
        cabeza = null;
        cantidad = 0;
        Console.WriteLine("Agenda limpiada exitosamente.");
    }

    /// <summary>
    /// Devuelve información estadística de la agenda
    /// </summary>
    public void MostrarEstadisticas()
    {
        Console.WriteLine($"\n=== ESTADÍSTICAS DE LA AGENDA ===");
        Console.WriteLine($"Total de contactos: {cantidad}");
        Console.WriteLine($"Estado: {(EstaVacia ? "Vacía" : "Con datos")}");
    }
}