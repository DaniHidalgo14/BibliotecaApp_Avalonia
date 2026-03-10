using System;
using System.Collections.Generic;
using System.Linq;
using BibliotecaApp.Utilidades;

namespace BibliotecaApp.Modelo;

/// <summary>
/// Representa un libro: prestable y valorable.
/// </summary>
public class Libro : Articulo, IPrestable, IValorable
{
    // --- IPrestable ---
    public bool Prestado { get; set; } = false;
    public static int DiasMaximoPrestamo { get; } = 31;

    // --- IValorable ---
    public List<Valoracion> Valoraciones { get; } = new();

    public double ValoracionMedia =>
        Valoraciones.Count == 0 ? 0 : Valoraciones.Average(v => v.Nota);

    // --- Libro específico ---
    public string Autor { get; set; } = string.Empty;
    public string Isbn10 { get; set; } = string.Empty;

    public Libro() : base() { }

    public Libro(string titulo, int anio, DateTime fechaAdquisicion,
                 string autor, string isbn10)
        : base(titulo, anio, fechaAdquisicion)
    {
        if (!ValidadorIsbn.ValidarIsbn10(isbn10))
            throw new ArgumentException($"ISBN-10 inválido: {isbn10}", nameof(isbn10));

        Autor = autor;
        Isbn10 = isbn10;
    }

    public override string TipoArticulo => "Libro";

    public void AnadirValoracion(Valoracion valoracion)
    {
        valoracion.ArticuloId = Id;
        Valoraciones.Add(valoracion);
    }

    public override string ToString() =>
        $"{base.ToString()} | Autor: {Autor} | ISBN: {Isbn10} | Prestado: {Prestado} | Media: {ValoracionMedia:F1}";
}
