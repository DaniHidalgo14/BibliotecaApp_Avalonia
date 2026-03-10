using System;
using System.Collections.Generic;
using System.Linq;
using BibliotecaApp.Modelo;
using BibliotecaApp.Utilidades;

namespace BibliotecaApp.Controlador;

/// <summary>
/// Controlador principal: coordina el modelo (BD/CSV) con la vista.
/// </summary>
public class ControladorBiblioteca
{
    private readonly GestorBD _gestorBD;

    public ControladorBiblioteca(GestorBD gestorBD)
    {
        _gestorBD = gestorBD;
    }

    // ── Obtener catálogo ──────────────────────────────────────────────────────

    public List<Articulo> ObtenerCatalogo() =>
        _gestorBD.ObtenerTodosLosArticulos();

    // ── Buscar artículos ──────────────────────────────────────────────────────

    /// <summary>
    /// Busca artículos por uno o varios títulos y/o filtros opcionales.
    /// Filtros admitidos: autor, anio, tipo, disponible.
    /// </summary>
    public List<Articulo> BuscarItems(
        IEnumerable<string>? titulos = null,
        string? autor = null,
        int? anio = null,
        string? tipo = null,
        bool? disponible = null)
    {
        var todos = _gestorBD.ObtenerTodosLosArticulos();

        IEnumerable<Articulo> query = todos;

        // Filtro por título(s)
        var listaTitulos = titulos?.Where(t => !string.IsNullOrWhiteSpace(t)).ToList();
        if (listaTitulos != null && listaTitulos.Count > 0)
        {
            query = query.Where(a =>
                listaTitulos.Any(t =>
                    a.Titulo.Contains(t, StringComparison.OrdinalIgnoreCase)));
        }

        if (!string.IsNullOrWhiteSpace(autor))
            query = query.Where(a =>
                (a is Libro l && l.Autor.Contains(autor, StringComparison.OrdinalIgnoreCase)) ||
                (a is Audiolibro au && au.Autor.Contains(autor, StringComparison.OrdinalIgnoreCase)));

        if (anio.HasValue)
            query = query.Where(a => a.Anio == anio.Value);

        if (!string.IsNullOrWhiteSpace(tipo))
            query = query.Where(a =>
                a.TipoArticulo.Equals(tipo, StringComparison.OrdinalIgnoreCase));

        if (disponible.HasValue)
            query = query.Where(a =>
            {
                if (a is Libro libro) return disponible.Value == !libro.Prestado;
                if (a is Audiolibro audio) return disponible.Value == audio.Disponible;
                return false;
            });

        return query.ToList();
    }

    // ── CRUD Artículos ────────────────────────────────────────────────────────

    public void CrearLibro(string titulo, int anio, DateTime fechaAdquisicion,
                           string autor, string isbn10)
    {
        ValidarAnio(anio);
        var libro = new Libro(titulo, anio, fechaAdquisicion, autor, isbn10);
        _gestorBD.InsertarArticulo(libro);
    }

    public void CrearAudiolibro(string titulo, int anio, DateTime fechaAdquisicion,
                                string autor, DateTime fechaInicio, DateTime fechaFin)
    {
        ValidarAnio(anio);
        var audio = new Audiolibro(titulo, anio, fechaAdquisicion, autor, fechaInicio, fechaFin);
        _gestorBD.InsertarArticulo(audio);
    }

    public void ActualizarArticulo(Articulo articulo)
    {
        ValidarAnio(articulo.Anio);
        _gestorBD.ActualizarArticulo(articulo);
    }

    public void EliminarArticulo(int id) =>
        _gestorBD.EliminarArticulo(id);

    // ── Préstamos ─────────────────────────────────────────────────────────────

    public void PrestarLibro(int libroId)
    {
        var articulo = _gestorBD.ObtenerArticuloPorId(libroId)
            ?? throw new InvalidOperationException($"Artículo {libroId} no encontrado.");

        if (articulo is not Libro libro)
            throw new InvalidOperationException("Solo se pueden prestar libros.");

        if (libro.Prestado)
            throw new InvalidOperationException($"El libro '{libro.Titulo}' ya está prestado.");

        libro.Prestado = true;
        _gestorBD.ActualizarArticulo(libro);
    }

    public void DevolverLibro(int libroId)
    {
        var articulo = _gestorBD.ObtenerArticuloPorId(libroId)
            ?? throw new InvalidOperationException($"Artículo {libroId} no encontrado.");

        if (articulo is not Libro libro)
            throw new InvalidOperationException("Solo se pueden devolver libros.");

        if (!libro.Prestado)
            throw new InvalidOperationException($"El libro '{libro.Titulo}' no está prestado.");

        libro.Prestado = false;
        _gestorBD.ActualizarArticulo(libro);
    }

    // ── Valoraciones ──────────────────────────────────────────────────────────

    /// <summary>
    /// Añade una valoración a un artículo valorable.
    /// </summary>
    public void AnadirValoracion(int articuloId, double puntuacion,
                                  string identificadorUsuario,
                                  string? comentario = null,
                                  string? palabrasClave = null)
    {
        var articulo = _gestorBD.ObtenerArticuloPorId(articuloId)
            ?? throw new InvalidOperationException($"Artículo {articuloId} no encontrado.");

        if (articulo is not IValorable)
            throw new InvalidOperationException("Este artículo no es valorable.");

        var valoracion = new Valoracion(puntuacion, identificadorUsuario, comentario, palabrasClave)
        {
            ArticuloId = articuloId
        };

        _gestorBD.InsertarValoracion(valoracion);
    }

    public List<Valoracion> ObtenerValoraciones(int articuloId) =>
        _gestorBD.ObtenerValoracionesPorArticulo(articuloId);

    // ── CSV ───────────────────────────────────────────────────────────────────

    public void ExportarCSV(string rutaArchivo)
    {
        var catalogo = _gestorBD.ObtenerTodosLosArticulos();
        CsvManejador.ExportarCatalogo(catalogo, rutaArchivo);
    }

    public List<Articulo> ImportarCSV(string rutaArchivo) =>
        CsvManejador.ImportarCatalogo(rutaArchivo);

    // ── Validaciones ──────────────────────────────────────────────────────────

    private static void ValidarAnio(int anio)
    {
        int anioActual = DateTime.Now.Year;
        if (anio < 1500 || anio > anioActual)
            throw new ArgumentOutOfRangeException(nameof(anio),
                $"El año debe estar entre 1500 y {anioActual}.");
    }

    public static bool ValidarIsbn10(string isbn) =>
        ValidadorIsbn.ValidarIsbn10(isbn);

    public static string FormatearTitulo(string titulo) =>
        Formateador.FormatearTitulo(titulo);
}
