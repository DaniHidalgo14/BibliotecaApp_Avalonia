using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using BibliotecaApp.Modelo;

namespace BibliotecaApp.Modelo;

/// <summary>
/// Gestiona todas las operaciones sobre la base de datos SQLite.
/// </summary>
public class GestorBD
{
    private readonly string _rutaBD;

    public GestorBD(string rutaBD)
    {
        _rutaBD = rutaBD;
    }

    // ── Conexión ─────────────────────────────────────────────────────────────

    public SqliteConnection CrearConexionBD()
    {
        var conexion = new SqliteConnection($"Data Source={_rutaBD}");
        conexion.Open();
        return conexion;
    }

    // ── Inicialización ────────────────────────────────────────────────────────

    public void InicializarBD()
    {
        using var conexion = CrearConexionBD();
        InicializarBD(conexion);
    }

    public void InicializarBD(SqliteConnection conexion)
    {
        const string sql = """
            CREATE TABLE IF NOT EXISTS Articulos (
                Id                      INTEGER PRIMARY KEY AUTOINCREMENT,
                Tipo                    TEXT    NOT NULL,
                Titulo                  TEXT    NOT NULL,
                Autor                   TEXT    NOT NULL,
                Anio                    INTEGER NOT NULL,
                FechaAdquisicion        TEXT    NOT NULL,
                Isbn10                  TEXT,
                Prestado                INTEGER,
                FechaInicioDisponibilidad TEXT,
                FechaFinDisponibilidad    TEXT
            );

            CREATE TABLE IF NOT EXISTS Valoraciones (
                Id                   INTEGER PRIMARY KEY AUTOINCREMENT,
                ArticuloId           INTEGER NOT NULL,
                Nota                 REAL    NOT NULL,
                Comentario           TEXT,
                PalabrasClave        TEXT,
                IdentificadorUsuario TEXT    NOT NULL,
                FOREIGN KEY (ArticuloId) REFERENCES Articulos(Id) ON DELETE CASCADE
            );
            """;

        using var cmd = new SqliteCommand(sql, conexion);
        cmd.ExecuteNonQuery();
    }

    // ── CRUD Artículos ────────────────────────────────────────────────────────

    public void InsertarArticulo(Articulo articulo)
    {
        using var conexion = CrearConexionBD();
        const string sql = """
            INSERT INTO Articulos
                (Tipo, Titulo, Autor, Anio, FechaAdquisicion,
                 Isbn10, Prestado, FechaInicioDisponibilidad, FechaFinDisponibilidad)
            VALUES
                (@tipo, @titulo, @autor, @anio, @fechaAdq,
                 @isbn, @prestado, @fechaInicio, @fechaFin);
            """;

        using var cmd = new SqliteCommand(sql, conexion);
        RellenarParametros(cmd, articulo);
        cmd.ExecuteNonQuery();

        using var cmdId = new SqliteCommand("SELECT last_insert_rowid();", conexion);
        articulo.Id = Convert.ToInt32(cmdId.ExecuteScalar());
    }

    public void ActualizarArticulo(Articulo articulo)
    {
        using var conexion = CrearConexionBD();
        const string sql = """
            UPDATE Articulos SET
                Tipo = @tipo, Titulo = @titulo, Autor = @autor, Anio = @anio,
                FechaAdquisicion = @fechaAdq, Isbn10 = @isbn, Prestado = @prestado,
                FechaInicioDisponibilidad = @fechaInicio, FechaFinDisponibilidad = @fechaFin
            WHERE Id = @id;
            """;

        using var cmd = new SqliteCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@id", articulo.Id);
        RellenarParametros(cmd, articulo);
        cmd.ExecuteNonQuery();
    }

    public void EliminarArticulo(int id)
    {
        using var conexion = CrearConexionBD();
        using var cmd = new SqliteCommand("DELETE FROM Articulos WHERE Id = @id;", conexion);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public List<Articulo> ObtenerTodosLosArticulos()
    {
        using var conexion = CrearConexionBD();
        using var cmd = new SqliteCommand("SELECT * FROM Articulos;", conexion);
        using var reader = cmd.ExecuteReader();

        var lista = new List<Articulo>();
        while (reader.Read())
            lista.Add(LeerArticulo(reader));

        foreach (var articulo in lista)
            CargarValoraciones(articulo, conexion);

        return lista;
    }

    public Articulo? ObtenerArticuloPorId(int id)
    {
        using var conexion = CrearConexionBD();
        using var cmd = new SqliteCommand("SELECT * FROM Articulos WHERE Id = @id;", conexion);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();

        if (!reader.Read()) return null;
        var articulo = LeerArticulo(reader);
        CargarValoraciones(articulo, conexion);
        return articulo;
    }

    // ── CRUD Valoraciones ─────────────────────────────────────────────────────

    public void InsertarValoracion(Valoracion val)
    {
        using var conexion = CrearConexionBD();
        const string sql = """
            INSERT INTO Valoraciones (ArticuloId, Nota, Comentario, PalabrasClave, IdentificadorUsuario)
            VALUES (@artId, @nota, @comentario, @palabras, @usuario);
            """;

        using var cmd = new SqliteCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@artId", val.ArticuloId);
        cmd.Parameters.AddWithValue("@nota", val.Nota);
        cmd.Parameters.AddWithValue("@comentario", (object?)val.Comentario ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@palabras", (object?)val.PalabrasClave ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@usuario", val.IdentificadorUsuario);
        cmd.ExecuteNonQuery();

        using var cmdId = new SqliteCommand("SELECT last_insert_rowid();", conexion);
        val.Id = Convert.ToInt32(cmdId.ExecuteScalar());
    }

    public List<Valoracion> ObtenerValoracionesPorArticulo(int articuloId)
    {
        using var conexion = CrearConexionBD();
        return ObtenerValoraciones(articuloId, conexion);
    }

    // ── Helpers privados ──────────────────────────────────────────────────────

    private static void RellenarParametros(SqliteCommand cmd, Articulo articulo)
    {
        cmd.Parameters.AddWithValue("@tipo", articulo.TipoArticulo);
        cmd.Parameters.AddWithValue("@titulo", articulo.Titulo);
        cmd.Parameters.AddWithValue("@anio", articulo.Anio);
        cmd.Parameters.AddWithValue("@fechaAdq", articulo.FechaAdquisicion.ToString("yyyy-MM-dd"));

        if (articulo is Libro libro)
        {
            cmd.Parameters.AddWithValue("@autor", libro.Autor);
            cmd.Parameters.AddWithValue("@isbn", libro.Isbn10);
            cmd.Parameters.AddWithValue("@prestado", libro.Prestado ? 1 : 0);
            cmd.Parameters.AddWithValue("@fechaInicio", DBNull.Value);
            cmd.Parameters.AddWithValue("@fechaFin", DBNull.Value);
        }
        else if (articulo is Audiolibro audio)
        {
            cmd.Parameters.AddWithValue("@autor", audio.Autor);
            cmd.Parameters.AddWithValue("@isbn", DBNull.Value);
            cmd.Parameters.AddWithValue("@prestado", DBNull.Value);
            cmd.Parameters.AddWithValue("@fechaInicio", audio.FechaInicioDisponibilidad.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@fechaFin", audio.FechaFinDisponibilidad.ToString("yyyy-MM-dd"));
        }
    }

    private static Articulo LeerArticulo(SqliteDataReader r)
    {
        var tipo = r["Tipo"].ToString()!;
        var titulo = r["Titulo"].ToString()!;
        var autor = r["Autor"].ToString()!;
        var anio = Convert.ToInt32(r["Anio"]);
        var fechaAdq = DateTime.Parse(r["FechaAdquisicion"].ToString()!);
        var id = Convert.ToInt32(r["Id"]);

        Articulo articulo;
        if (tipo == "Libro")
        {
            articulo = new Libro
            {
                Titulo = titulo,
                Autor = autor,
                Anio = anio,
                FechaAdquisicion = fechaAdq,
                Isbn10 = r["Isbn10"]?.ToString() ?? "",
                Prestado = Convert.ToInt32(r["Prestado"]) == 1
            };
        }
        else
        {
            articulo = new Audiolibro
            {
                Titulo = titulo,
                Autor = autor,
                Anio = anio,
                FechaAdquisicion = fechaAdq,
                FechaInicioDisponibilidad = DateTime.Parse(r["FechaInicioDisponibilidad"].ToString()!),
                FechaFinDisponibilidad = DateTime.Parse(r["FechaFinDisponibilidad"].ToString()!)
            };
        }

        articulo.Id = id;
        return articulo;
    }

    private static void CargarValoraciones(Articulo articulo, SqliteConnection conexion)
    {
        var valoraciones = ObtenerValoraciones(articulo.Id, conexion);
        if (articulo is IValorable valorable)
            foreach (var v in valoraciones)
                valorable.AnadirValoracion(v);
    }

    private static List<Valoracion> ObtenerValoraciones(int articuloId, SqliteConnection conexion)
    {
        using var cmd = new SqliteCommand(
            "SELECT * FROM Valoraciones WHERE ArticuloId = @id;", conexion);
        cmd.Parameters.AddWithValue("@id", articuloId);
        using var reader = cmd.ExecuteReader();

        var lista = new List<Valoracion>();
        while (reader.Read())
        {
            lista.Add(new Valoracion
            {
                Id = Convert.ToInt32(reader["Id"]),
                ArticuloId = articuloId,
                Nota = Convert.ToDouble(reader["Nota"]),
                Comentario = reader["Comentario"] as string,
                PalabrasClave = reader["PalabrasClave"] as string,
                IdentificadorUsuario = reader["IdentificadorUsuario"].ToString()!
            });
        }

        return lista;
    }
}
