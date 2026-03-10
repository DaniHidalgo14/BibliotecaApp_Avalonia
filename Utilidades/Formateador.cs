using System.Globalization;

namespace BibliotecaApp.Utilidades;

/// <summary>
/// Funciones de formateo de cadenas para la aplicación.
/// </summary>
public static class Formateador
{
    /// <summary>
    /// Elimina espacios al inicio/final y capitaliza la primera letra de cada palabra.
    /// </summary>
    public static string FormatearTitulo(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return string.Empty;

        texto = texto.Trim();
        return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(texto.ToLower());
    }
}
