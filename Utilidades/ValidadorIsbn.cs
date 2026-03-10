using System.Linq;

namespace BibliotecaApp.Utilidades;

/// <summary>
/// Valida ISBN-10 mediante la suma ponderada módulo 11.
/// </summary>
public static class ValidadorIsbn
{
    /// <summary>
    /// Valida un ISBN-10: multiplica cada dígito por 10,9,8,...,1
    /// y comprueba que la suma sea múltiplo de 11.
    /// </summary>
    public static bool ValidarIsbn10(string isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn)) return false;

        isbn = isbn.Replace("-", "").Replace(" ", "");

        if (isbn.Length != 10) return false;
        if (!isbn.All(char.IsDigit)) return false;

        int suma = 0;
        for (int i = 0; i < 10; i++)
            suma += (isbn[i] - '0') * (10 - i);

        return suma % 11 == 0;
    }
}
