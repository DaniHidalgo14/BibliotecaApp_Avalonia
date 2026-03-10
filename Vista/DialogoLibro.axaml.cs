using System;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using BibliotecaApp.Controlador;
using BibliotecaApp.Modelo;
using BibliotecaApp.Utilidades;

namespace BibliotecaApp.Vista;

public partial class DialogoLibro : Window
{
    private readonly ControladorBiblioteca _controlador;
    private readonly Libro? _libroEditar;

    public DialogoLibro(ControladorBiblioteca controlador, Libro? libro = null)
    {
        _controlador = controlador;
        _libroEditar = libro;
        InitializeComponent();
        ConfigurarEventos();

        if (_libroEditar != null)
            CargarDatos(_libroEditar);
    }

    private void ConfigurarEventos()
    {
        BtnGuardar.Click += (_, _) => Guardar();
        BtnCancelar.Click += (_, _) => Close();
        TxtIsbn.TextChanged += (_, _) => ValidarIsbnEnVivo();
    }

    private void CargarDatos(Libro libro)
    {
        TxtTituloVentana.Text = "Editar Libro";
        TxtTitulo.Text = libro.Titulo;
        TxtAutor.Text = libro.Autor;
        TxtIsbn.Text = libro.Isbn10;
        TxtAnio.Text = libro.Anio.ToString();
        DateAdquisicion.SelectedDate = new DateTimeOffset(libro.FechaAdquisicion);
        ChkPrestado.IsChecked = libro.Prestado;
    }

    private void ValidarIsbnEnVivo()
    {
        if (string.IsNullOrWhiteSpace(TxtIsbn.Text))
        {
            TxtIsbnOk.Text = "";
            return;
        }

        bool valido = ValidadorIsbn.ValidarIsbn10(TxtIsbn.Text);
        TxtIsbnOk.Text = valido ? "✅" : "❌";
        TxtIsbnOk.Foreground = valido
            ? Avalonia.Media.Brushes.Green
            : Avalonia.Media.Brushes.Red;
    }

    private void Guardar()
    {
        TxtError.IsVisible = false;

        try
        {
            var titulo = TxtTitulo.Text?.Trim() ?? "";
            var autor = TxtAutor.Text?.Trim() ?? "";
            var isbn = TxtIsbn.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(titulo) ||
                string.IsNullOrWhiteSpace(autor) ||
                string.IsNullOrWhiteSpace(isbn))
            {
                MostrarError("Título, autor e ISBN son obligatorios.");
                return;
            }

            if (!int.TryParse(TxtAnio.Text, out var anio))
            {
                MostrarError("El año debe ser un número entero.");
                return;
            }

            if (DateAdquisicion.SelectedDate == null)
            {
                MostrarError("La fecha de adquisición es obligatoria.");
                return;
            }

            var fechaAdq = DateAdquisicion.SelectedDate.Value.DateTime;

            if (_libroEditar == null)
            {
                _controlador.CrearLibro(titulo, anio, fechaAdq, autor, isbn);
            }
            else
            {
                _libroEditar.Titulo = Formateador.FormatearTitulo(titulo);
                _libroEditar.Autor = autor;
                _libroEditar.Isbn10 = isbn;
                _libroEditar.Anio = anio;
                _libroEditar.FechaAdquisicion = fechaAdq;
                _libroEditar.Prestado = ChkPrestado.IsChecked ?? false;
                _controlador.ActualizarArticulo(_libroEditar);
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
