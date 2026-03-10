using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using BibliotecaApp.Controlador;
using BibliotecaApp.Modelo;

namespace BibliotecaApp.Vista;

public partial class VentanaPrincipal : Window
{
    private readonly ControladorBiblioteca _controlador;
    private ObservableCollection<ArticuloViewModel> _items = new();

    public VentanaPrincipal(ControladorBiblioteca controlador)
    {
        _controlador = controlador;
        InitializeComponent();
        ConfigurarEventos();
        CargarCatalogo();
    }

    // ── Inicialización ────────────────────────────────────────────────────────

    private void ConfigurarEventos()
    {
        BtnNuevoLibro.Click += async (_, _) => await AbrirDialogoNuevoLibro();
        BtnNuevoAudio.Click += async (_, _) => await AbrirDialogoNuevoAudio();
        BtnEditar.Click += async (_, _) => await EditarSeleccionado();
        BtnEliminar.Click += async (_, _) => await EliminarSeleccionado();
        BtnPrestar.Click += async (_, _) => await PrestarSeleccionado();
        BtnDevolver.Click += async (_, _) => await DevolverSeleccionado();
        BtnAnadirValoracion.Click += async (_, _) => await AnadirValoracionSeleccionado();
        BtnVerValoraciones.Click += async (_, _) => await VerValoracionesSeleccionado();
        BtnBuscar.Click += (_, _) => Buscar();
        BtnLimpiarFiltros.Click += (_, _) => LimpiarFiltros();
        BtnExportarCSV.Click += async (_, _) => await ExportarCSV();
        BtnImportarCSV.Click += async (_, _) => await ImportarCSV();
    }

    // ── Carga de datos ────────────────────────────────────────────────────────

    private void CargarCatalogo(List<Articulo>? articulos = null)
    {
        try
        {
            var lista = articulos ?? _controlador.ObtenerCatalogo();
            _items = new ObservableCollection<ArticuloViewModel>(
                lista.Select(a => new ArticuloViewModel(a)));

            GridCatalogo.ItemsSource = _items;
            ActualizarContador();
            SetEstado($"Catálogo cargado: {_items.Count} artículos.");
        }
        catch (Exception ex)
        {
            MostrarError("Error cargando catálogo", ex.Message);
        }
    }

    // ── Búsqueda ──────────────────────────────────────────────────────────────

    private void Buscar()
    {
        try
        {
            var titulo = TxtBuscarTitulo.Text;
            var autor = TxtBuscarAutor.Text;
            int? anio = int.TryParse(TxtBuscarAnio.Text, out var a) ? a : null;
            var tipo = (CbTipo.SelectedItem as ComboBoxItem)?.Content?.ToString();
            if (tipo == "Todos") tipo = null;

            var titulos = string.IsNullOrWhiteSpace(titulo)
                ? null : new[] { titulo };

            var resultados = _controlador.BuscarItems(titulos, autor, anio, tipo);
            CargarCatalogo(resultados);
            SetEstado($"Búsqueda: {resultados.Count} resultados.");
        }
        catch (Exception ex)
        {
            MostrarError("Error en búsqueda", ex.Message);
        }
    }

    private void LimpiarFiltros()
    {
        TxtBuscarTitulo.Text = string.Empty;
        TxtBuscarAutor.Text = string.Empty;
        TxtBuscarAnio.Text = string.Empty;
        CbTipo.SelectedIndex = 0;
        CargarCatalogo();
    }

    // ── Nuevo Libro ───────────────────────────────────────────────────────────

    private async Task AbrirDialogoNuevoLibro()
    {
        var dialogo = new DialogoLibro(_controlador);
        await dialogo.ShowDialog(this);
        CargarCatalogo();
    }

    // ── Nuevo Audiolibro ──────────────────────────────────────────────────────

    private async Task AbrirDialogoNuevoAudio()
    {
        var dialogo = new DialogoAudiolibro(_controlador);
        await dialogo.ShowDialog(this);
        CargarCatalogo();
    }

    // ── Editar ────────────────────────────────────────────────────────────────

    private async Task EditarSeleccionado()
    {
        var seleccionado = ObtenerSeleccionado();
        if (seleccionado == null) return;

        if (seleccionado.Articulo is Libro libro)
        {
            var dialogo = new DialogoLibro(_controlador, libro);
            await dialogo.ShowDialog(this);
        }
        else if (seleccionado.Articulo is Audiolibro audio)
        {
            var dialogo = new DialogoAudiolibro(_controlador, audio);
            await dialogo.ShowDialog(this);
        }

        CargarCatalogo();
    }

    // ── Eliminar ──────────────────────────────────────────────────────────────

    private async Task EliminarSeleccionado()
    {
        var seleccionado = ObtenerSeleccionado();
        if (seleccionado == null) return;

        var confirmar = await MostrarConfirmacion(
            "Eliminar artículo",
            $"¿Eliminar '{seleccionado.Titulo}'? Esta acción no se puede deshacer.");

        if (!confirmar) return;

        try
        {
            _controlador.EliminarArticulo(seleccionado.Id);
            CargarCatalogo();
            SetEstado($"Artículo '{seleccionado.Titulo}' eliminado.");
        }
        catch (Exception ex)
        {
            MostrarError("Error al eliminar", ex.Message);
        }
    }

    // ── Préstamos ─────────────────────────────────────────────────────────────

    private async Task PrestarSeleccionado()
    {
        var seleccionado = ObtenerSeleccionado();
        if (seleccionado == null) return;

        try
        {
            _controlador.PrestarLibro(seleccionado.Id);
            CargarCatalogo();
            SetEstado($"Libro '{seleccionado.Titulo}' prestado. Máx. {Libro.DiasMaximoPrestamo} días.");
        }
        catch (Exception ex)
        {
            MostrarError("Error al prestar", ex.Message);
        }
    }

    private async Task DevolverSeleccionado()
    {
        var seleccionado = ObtenerSeleccionado();
        if (seleccionado == null) return;

        try
        {
            _controlador.DevolverLibro(seleccionado.Id);
            CargarCatalogo();
            SetEstado($"Libro '{seleccionado.Titulo}' devuelto.");
        }
        catch (Exception ex)
        {
            MostrarError("Error al devolver", ex.Message);
        }
    }

    // ── Valoraciones ──────────────────────────────────────────────────────────

    private async Task AnadirValoracionSeleccionado()
    {
        var seleccionado = ObtenerSeleccionado();
        if (seleccionado == null) return;

        var dialogo = new DialogoValoracion(_controlador, seleccionado.Id,
                                             seleccionado.Titulo);
        await dialogo.ShowDialog(this);
        CargarCatalogo();
    }

    private async Task VerValoracionesSeleccionado()
    {
        var seleccionado = ObtenerSeleccionado();
        if (seleccionado == null) return;

        var dialogo = new DialogoVerValoraciones(_controlador,
                                                  seleccionado.Id,
                                                  seleccionado.Titulo);
        await dialogo.ShowDialog(this);
    }

    // ── CSV ───────────────────────────────────────────────────────────────────

    private async Task ExportarCSV()
    {
        try
        {
            var dialogo = new SaveFileDialog
            {
                Title = "Exportar catálogo a CSV",
                DefaultExtension = "csv",
                Filters = new List<FileDialogFilter>
                {
                    new() { Name = "CSV", Extensions = new List<string> { "csv" } }
                },
                InitialFileName = $"catalogo_{DateTime.Now:yyyyMMdd}.csv"
            };

            var ruta = await dialogo.ShowAsync(this);
            if (string.IsNullOrEmpty(ruta)) return;

            _controlador.ExportarCSV(ruta);
            SetEstado($"Catálogo exportado a: {Path.GetFileName(ruta)}");
        }
        catch (Exception ex)
        {
            MostrarError("Error al exportar", ex.Message);
        }
    }

    private async Task ImportarCSV()
    {
        try
        {
            var dialogo = new OpenFileDialog
            {
                Title = "Importar catálogo desde CSV",
                Filters = new List<FileDialogFilter>
                {
                    new() { Name = "CSV", Extensions = new List<string> { "csv" } }
                },
                AllowMultiple = false
            };

            var rutas = await dialogo.ShowAsync(this);
            var ruta = rutas?.FirstOrDefault();
            if (string.IsNullOrEmpty(ruta)) return;

            var articulos = _controlador.ImportarCSV(ruta);
            CargarCatalogo(articulos);
            SetEstado($"Importados {articulos.Count} artículos desde CSV.");
        }
        catch (Exception ex)
        {
            MostrarError("Error al importar", ex.Message);
        }
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private ArticuloViewModel? ObtenerSeleccionado()
    {
        if (GridCatalogo.SelectedItem is ArticuloViewModel vm) return vm;
        MostrarError("Selección requerida", "Por favor, selecciona un artículo de la tabla.");
        return null;
    }

    private void SetEstado(string mensaje)
    {
        TxtEstado.Text = mensaje;
    }

    private void ActualizarContador()
    {
        TxtContador.Text = $"{_items.Count} artículos";
    }

    private async Task<bool> MostrarConfirmacion(string titulo, string mensaje)
    {
        var dialogo = new VentanaConfirmacion(titulo, mensaje);
        return await dialogo.ShowDialog<bool>(this);
    }

    private void MostrarError(string titulo, string mensaje)
    {
        var dialogo = new VentanaMensaje(titulo, mensaje, esError: true);
        dialogo.ShowDialog(this);
    }
}
