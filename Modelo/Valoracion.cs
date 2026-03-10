namespace BibliotecaApp.Modelo;

/// <summary>
/// Representa una valoración de un artículo.
/// </summary>
public class Valoracion
{
    public int Id { get; set; }
    public int ArticuloId { get; set; }

    /// <summary>Nota obligatoria entre 0 y 10.</summary>
    public double Nota { get; set; }

    /// <summary>Comentario opcional.</summary>
    public string? Comentario { get; set; }

    /// <summary>Palabras clave opcionales.</summary>
    public string? PalabrasClave { get; set; }

    /// <summary>Identificador de usuario (obligatorio).</summary>
    public string IdentificadorUsuario { get; set; } = string.Empty;

    public Valoracion() { }

    public Valoracion(double nota, string identificadorUsuario,
                      string? comentario = null, string? palabrasClave = null)
    {
        if (nota < 0 || nota > 10)
            throw new ArgumentOutOfRangeException(nameof(nota), "La nota debe estar entre 0 y 10.");
        if (string.IsNullOrWhiteSpace(identificadorUsuario))
            throw new ArgumentException("El identificador de usuario es obligatorio.", nameof(identificadorUsuario));

        Nota = nota;
        IdentificadorUsuario = identificadorUsuario;
        Comentario = comentario;
        PalabrasClave = palabrasClave;
    }
}
