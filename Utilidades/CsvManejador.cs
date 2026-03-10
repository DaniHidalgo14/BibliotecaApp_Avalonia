using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CsvHelper;
using CsvHelper.Configuration;
using BibliotecaApp.Modelo;

namespace BibliotecaApp.Utilidades;

/// <summary>
/// Maneja la exportación e importación del catálogo en formato CSV.
/// </summary>
public static class CsvManejador
{
    // DTO plano para serializar artículos heterogéneos
    private record ArticuloDto(
        int Id, string Tipo, string Titulo, string Autor, int Anio,
        string FechaAdquisicion, string Isbn10, bool? Prestado,
        string? FechaInicioDisponibilidad, string? FechaFinDisponibilidad,
        double ValoracionMedia);

    public static void ExportarCatalogo(IEnumerable<Articulo> articulos, string rutaArchivo)
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true
        };

        using var writer = new StreamWriter(rutaArchivo, false,
            System.Text.Encoding.UTF8);
        using var csv = new CsvWriter(writer, config);

        csv.WriteHeader<ArticuloDto>();
        csv.NextRecord();

        foreach (var a in articulos)
        {
            var dto = MapToDto(a);
            csv.WriteRecord(dto);
            csv.NextRecord();
        }
    }

    public static List<Articulo> ImportarCatalogo(string rutaArchivo)
    {
        if (!File.Exists(rutaArchivo))
            throw new FileNotFoundException($"Archivo no encontrado: {rutaArchivo}");

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            MissingFieldFound = null
        };

        using var reader = new StreamReader(rutaArchivo, System.Text.Encoding.UTF8);
        using var csv = new CsvReader(reader, config);

        var records = csv.GetRecords<ArticuloDto>();
        var lista = new List<Articulo>();

        foreach (var dto in records)
        {
            try
            {
                lista.Add(MapFromDto(dto));
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error importando fila {dto.Id}: {ex.Message}");
            }
        }

        return lista;
    }

    private static ArticuloDto MapToDto(Articulo a)
    {
        return a switch
        {
            Libro l => new ArticuloDto(l.Id, l.TipoArticulo, l.Titulo, l.Autor, l.Anio,
                l.FechaAdquisicion.ToString("yyyy-MM-dd"),
                l.Isbn10, l.Prestado, null, null, l.ValoracionMedia),

            Audiolibro au => new ArticuloDto(au.Id, au.TipoArticulo, au.Titulo, au.Autor, au.Anio,
                au.FechaAdquisicion.ToString("yyyy-MM-dd"),
                string.Empty, null,
                au.FechaInicioDisponibilidad.ToString("yyyy-MM-dd"),
                au.FechaFinDisponibilidad.ToString("yyyy-MM-dd"),
                au.ValoracionMedia),

            _ => throw new NotSupportedException($"Tipo no soportado: {a.TipoArticulo}")
        };
    }

    private static Articulo MapFromDto(ArticuloDto dto)
    {
        var fechaAdq = DateTime.Parse(dto.FechaAdquisicion);

        if (dto.Tipo == "Libro")
        {
            return new Libro
            {
                Id = dto.Id,
                Titulo = dto.Titulo,
                Autor = dto.Autor,
                Anio = dto.Anio,
                FechaAdquisicion = fechaAdq,
                Isbn10 = dto.Isbn10,
                Prestado = dto.Prestado ?? false
            };
        }
        else if (dto.Tipo == "Audiolibro")
        {
            return new Audiolibro
            {
                Id = dto.Id,
                Titulo = dto.Titulo,
                Autor = dto.Autor,
                Anio = dto.Anio,
                FechaAdquisicion = fechaAdq,
                FechaInicioDisponibilidad = DateTime.Parse(dto.FechaInicioDisponibilidad!),
                FechaFinDisponibilidad = DateTime.Parse(dto.FechaFinDisponibilidad!)
            };
        }

        throw new NotSupportedException($"Tipo desconocido en CSV: {dto.Tipo}");
    }
}
