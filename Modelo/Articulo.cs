using System;

namespace BibliotecaApp.Modelo;

/// <summary>
/// Clase abstracta base para todos los artículos de la biblioteca.
/// </summary>
public abstract class Articulo
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public int Anio { get; set; }
    public DateTime FechaAdquisicion { get; set; }

    protected Articulo() { }

    protected Articulo(string titulo, int anio, DateTime fechaAdquisicion)
    {
        Titulo = Utilidades.Formateador.FormatearTitulo(titulo);
        Anio = anio;
        FechaAdquisicion = fechaAdquisicion;
    }

    public abstract string TipoArticulo { get; }

    public override string ToString() =>
        $"[{TipoArticulo}] {Titulo} ({Anio})";
}
