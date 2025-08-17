using System;

/// <summary>
/// Representa un contacto en la agenda con nombre, teléfono y correo electrónico
/// </summary>
public class Contacto
{
    // Propiedades del contacto
    public string Nombre { get; set; }
    public string Telefono { get; set; }
    public string CorreoElectronico { get; set; }

    /// <summary>
    /// Constructor por defecto
    /// </summary>
    public Contacto()
    {
        Nombre = string.Empty;
        Telefono = string.Empty;
        CorreoElectronico = string.Empty;
    }

    /// <summary>
    /// Constructor con parámetros
    /// </summary>
    /// <param name="nombre">Nombre del contacto</param>
    /// <param name="telefono">Número de teléfono</param>
    /// <param name="correoElectronico">Correo electrónico</param>
    public Contacto(string nombre, string telefono, string correoElectronico)
    {
        Nombre = nombre ?? string.Empty;
        Telefono = telefono ?? string.Empty;
        CorreoElectronico = correoElectronico ?? string.Empty;
    }

    /// <summary>
    /// Devuelve una representación en cadena del contacto
    /// </summary>
    /// <returns>Información del contacto formateada</returns>
    public override string ToString()
    {
        return $"Nombre: {Nombre} | Teléfono: {Telefono} | Email: {CorreoElectronico}";
    }

    /// <summary>
    /// Compara si dos contactos son iguales basándose en el nombre (ignorando mayúsculas/minúsculas)
    /// </summary>
    /// <param name="obj">Objeto a comparar</param>
    /// <returns>True si los nombres son iguales, False en caso contrario</returns>
    public override bool Equals(object obj)
    {
        if (obj is Contacto otroContacto)
        {
            return string.Equals(Nombre, otroContacto.Nombre, StringComparison.OrdinalIgnoreCase);
        }
        return false;
    }

    /// <summary>
    /// Genera un código hash basado en el nombre del contacto
    /// </summary>
    /// <returns>Código hash</returns>
    public override int GetHashCode()
    {
        return Nombre?.ToLowerInvariant().GetHashCode() ?? 0;
    }

    /// <summary>
    /// Valida si el contacto tiene la información mínima requerida
    /// </summary>
    /// <returns>True si el contacto es válido, False en caso contrario</returns>
    public bool EsValido()
    {
        return !string.IsNullOrWhiteSpace(Nombre) &&
               !string.IsNullOrWhiteSpace(Telefono);
    }
}