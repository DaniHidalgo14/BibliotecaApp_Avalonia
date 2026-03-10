namespace BibliotecaApp.Modelo;

/// <summary>
/// Interfaz para artículos prestables.
/// </summary>
public interface IPrestable
{
    bool Prestado { get; set; }
    static int DiasMaximoPrestamo { get; } // Compartido: 31 días
}
