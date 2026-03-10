using System;
using System.Collections.Generic;
using System.Linq;

namespace BibliotecaApp.Modelo;

/// <summary>
/// Representa un audiolibro: valorable, no prestable, con ventana de disponibilidad.
/// </summary>
public class Audiolibro : Articulo, IValorable
{
    // --- IValorable ---
    public List<Valoracion> Valoraciones { get; } = new();

    public double ValoracionMedia =>
        Valoraciones.Count == 0 ? 0 : Valoraciones.Average(v => v.Nota);

    // --- Audiolibro específico ---
    public string Autor { get; set; } = string.Empty;
    public DateTime FechaInicioDisponibilidad { get; set; }
    public DateTime FechaFinDisponibilidad { get; set; }

    public bool Disponible =>
        DateTime.Today >= FechaInicioDisponibilidad &&
        DateTime.Today <= FechaFinDisponibilidad;

    public Audiolibro() : base() { }

    public Audiolibro(string titulo, int anio, DateTime fechaAdquisicion,
                      string autor, DateTime fechaInicio, DateTime fechaFin)
        : base(titulo, anio, fechaAdquisicion)
    {
        if (fechaFin < fechaInicio)
            throw new ArgumentException("La fecha de fin no puede ser anterior a la de inicio.");

        Autor = autor;
        FechaInicioDisponibilidad = fechaInicio;
        FechaFinDisponibilidad = fechaFin;
    }

    public override string TipoArticulo => "Audiolibro";

    public void AnadirValoracion(Valoracion valoracion)
    {
        valoracion.ArticuloId = Id;
        Valoraciones.Add(valoracion);
    }

    public override string ToString() =>
        $"{base.ToString()} | Autor: {Autor} | Disponible: {(Disponible ? "Sí" : "No")} | Media: {ValoracionMedia:F1}";
}
