using System;
using BibliotecaApp.Modelo;

namespace BibliotecaApp.Vista;

/// <summary>
/// ViewModel plano para mostrar un Articulo en el DataGrid.
/// </summary>
public class ArticuloViewModel
{
    public Articulo Articulo { get; }

    public int Id => Articulo.Id;
    public string Titulo => Articulo.Titulo;
    public string TipoArticulo => Articulo.TipoArticulo;
    public int Anio => Articulo.Anio;

    public string FechaAdquisicionDisplay =>
        Articulo.FechaAdquisicion.ToString("dd/MM/yyyy");

    public string AutorDisplay => Articulo switch
    {
        Libro l => l.Autor,
        Audiolibro au => au.Autor,
        _ => "-"
    };

    public string IsbnDisplay => Articulo is Libro libro ? libro.Isbn10 : "-";

    public string EstadoDisplay => Articulo switch
    {
        Libro l => l.Prestado ? "⛔ Prestado" : "✅ Disponible",
        Audiolibro au => au.Disponible ? "✅ Disponible" : "🕐 No disponible",
        _ => "-"
    };

    public string MediaDisplay => Articulo switch
    {
        Libro l when l.Valoraciones.Count > 0 => $"{l.ValoracionMedia:F1}/10",
        Audiolibro au when au.Valoraciones.Count > 0 => $"{au.ValoracionMedia:F1}/10",
        _ => "Sin votos"
    };

    public ArticuloViewModel(Articulo articulo)
    {
        Articulo = articulo;
    }
}
