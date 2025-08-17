
/// <summary>
/// Representa un nodo de la lista simplemente enlazada que contiene un contacto
/// </summary>
public class Nodo
{
    // Propiedades del nodo
    public Contacto Dato { get; set; }
    public Nodo Siguiente { get; set; }

    /// <summary>
    /// Constructor por defecto
    /// </summary>
    public Nodo()
    {
        Dato = null;
        Siguiente = null;
    }

    /// <summary>
    /// Constructor que inicializa el nodo con un contacto
    /// </summary>
    /// <param name="contacto">Contacto a almacenar en el nodo</param>
    public Nodo(Contacto contacto)
    {
        Dato = contacto;
        Siguiente = null;
    }

    /// <summary>
    /// Constructor que inicializa el nodo con un contacto y referencia al siguiente nodo
    /// </summary>
    /// <param name="contacto">Contacto a almacenar en el nodo</param>
    /// <param name="siguiente">Referencia al siguiente nodo</param>
    public Nodo(Contacto contacto, Nodo siguiente)
    {
        Dato = contacto;
        Siguiente = siguiente;
    }

    /// <summary>
    /// Devuelve una representación en cadena del nodo
    /// </summary>
    /// <returns>Información del contacto contenido en el nodo</returns>
    public override string ToString()
    {
        return Dato?.ToString() ?? "Nodo vacío";
    }

    /// <summary>
    /// Verifica si el nodo contiene datos válidos
    /// </summary>
    /// <returns>True si el nodo tiene un contacto válido, False en caso contrario</returns>
    public bool TieneDatosValidos()
    {
        return Dato != null && Dato.EsValido();
    }
}