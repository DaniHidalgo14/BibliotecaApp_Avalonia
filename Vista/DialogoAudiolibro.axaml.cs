using System;
using Avalonia.Controls;
using BibliotecaApp.Controlador;
using BibliotecaApp.Modelo;
using BibliotecaApp.Utilidades;

namespace BibliotecaApp.Vista;

public partial class DialogoAudiolibro : Window
{
    private readonly ControladorBiblioteca _controlador;
    private readonly Audiolibro? _audioEditar;

    public DialogoAudiolibro(ControladorBiblioteca controlador, Audiolibro? audio = null)
    {
        _controlador = controlador;
        _audioEditar = audio;
        InitializeComponent();
        ConfigurarEventos();

        if (_audioEditar != null)
            CargarDatos(_audioEditar);
    }

    private void ConfigurarEventos()
    {
        BtnGuardar.Click += (_, _) => Guardar();
        BtnCancelar.Click += (_, _) => Close();
    }

    private void CargarDatos(Audiolibro audio)
    {
        TxtTituloVentana.Text = "Editar Audiolibro";
        TxtTitulo.Text = audio.Titulo;
        TxtAutor.Text = audio.Autor;
        TxtAnio.Text = audio.Anio.ToString();
        DateAdquisicion.SelectedDate = new DateTimeOffset(audio.FechaAdquisicion);
        DateInicio.SelectedDate = new DateTimeOffset(audio.FechaInicioDisponibilidad);
        DateFin.SelectedDate = new DateTimeOffset(audio.FechaFinDisponibilidad);
    }

    private void Guardar()
    {
        TxtError.IsVisible = false;

        try
        {
            var titulo = TxtTitulo.Text?.Trim() ?? "";
            var autor = TxtAutor.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(titulo) || string.IsNullOrWhiteSpace(autor))
            {
                MostrarError("Título y autor son obligatorios.");
                return;
            }

            if (!int.TryParse(TxtAnio.Text, out var anio))
            {
                MostrarError("El año debe ser un número entero.");
                return;
            }

            if (DateAdquisicion.SelectedDate == null ||
                DateInicio.SelectedDate == null ||
                DateFin.SelectedDate == null)
            {
                MostrarError("Todas las fechas son obligatorias.");
                return;
            }

            var fechaAdq = DateAdquisicion.SelectedDate.Value.DateTime;
            var fechaInicio = DateInicio.SelectedDate.Value.DateTime;
            var fechaFin = DateFin.SelectedDate.Value.DateTime;

            if (_audioEditar == null)
            {
                _controlador.CrearAudiolibro(titulo, anio, fechaAdq, autor, fechaInicio, fechaFin);
            }
            else
            {
                _audioEditar.Titulo = Formateador.FormatearTitulo(titulo);
                _audioEditar.Autor = autor;
                _audioEditar.Anio = anio;
                _audioEditar.FechaAdquisicion = fechaAdq;
                _audioEditar.FechaInicioDisponibilidad = fechaInicio;
                _audioEditar.FechaFinDisponibilidad = fechaFin;
                _controlador.ActualizarArticulo(_audioEditar);
            }

            Close();
        }
        catch (Exception ex)
        {
            MostrarError(ex.Message);
        }
    }

    private void MostrarError(string mensaje)
    {
        TxtError.Text = $"⚠️ {mensaje}";
        TxtError.IsVisible = true;
    }
}
