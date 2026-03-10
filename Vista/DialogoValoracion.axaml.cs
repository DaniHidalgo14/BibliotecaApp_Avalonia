using System;
using Avalonia.Controls;
using BibliotecaApp.Controlador;

namespace BibliotecaApp.Vista;

public partial class DialogoValoracion : Window
{
    private readonly ControladorBiblioteca _controlador;
    private readonly int _articuloId;

    public DialogoValoracion(ControladorBiblioteca controlador, int articuloId, string tituloArticulo)
    {
        _controlador = controlador;
        _articuloId = articuloId;
        InitializeComponent();

        TxtTituloArticulo.Text = $"Valorar: {tituloArticulo}";
        BtnGuardar.Click += (_, _) => Guardar();
        BtnCancelar.Click += (_, _) => Close();
    }

    private void Guardar()
    {
        TxtError.IsVisible = false;

        try
        {
            var usuario = TxtUsuario.Text?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(usuario))
            {
                MostrarError("El identificador de usuario es obligatorio.");
                return;
            }

            if (!double.TryParse(TxtNota.Text?.Replace(",", "."),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out var nota))
            {
                MostrarError("La nota debe ser un número (ej: 7.5).");
                return;
            }

            _controlador.AnadirValoracion(
                _articuloId,
                nota,
                usuario,
                string.IsNullOrWhiteSpace(TxtComentario.Text) ? null : TxtComentario.Text,
                string.IsNullOrWhiteSpace(TxtPalabrasClave.Text) ? null : TxtPalabrasClave.Text
            );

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
