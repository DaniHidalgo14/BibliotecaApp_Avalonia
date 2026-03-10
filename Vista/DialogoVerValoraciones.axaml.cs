using System.Linq;
using Avalonia.Controls;
using BibliotecaApp.Controlador;

namespace BibliotecaApp.Vista;

public partial class DialogoVerValoraciones : Window
{
    public DialogoVerValoraciones(ControladorBiblioteca controlador,
                                   int articuloId, string tituloArticulo)
    {
        InitializeComponent();

        var valoraciones = controlador.ObtenerValoraciones(articuloId);

        TxtTituloArticulo.Text = $"Valoraciones de: {tituloArticulo}";

        if (valoraciones.Count == 0)
        {
            TxtMedia.Text = "Sin valoraciones todavía.";
        }
        else
        {
            var media = valoraciones.Average(v => v.Nota);
            TxtMedia.Text = $"⭐ Valoración media: {media:F2}/10  ({valoraciones.Count} votos)";
        }

        GridValoraciones.ItemsSource = valoraciones;
        BtnCerrar.Click += (_, _) => Close();
    }
}
