using System.Collections.Generic;

namespace BibliotecaApp.Modelo;

/// <summary>
/// Interfaz para artículos valorables.
/// </summary>
public interface IValorable
{
    List<Valoracion> Valoraciones { get; }
    double ValoracionMedia { get; }
    void AnadirValoracion(Valoracion valoracion);
}
