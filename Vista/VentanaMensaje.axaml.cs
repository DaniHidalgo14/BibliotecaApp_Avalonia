using Avalonia.Controls;
using Avalonia.Media;

namespace BibliotecaApp.Vista;

public partial class VentanaMensaje : Window
{
    public VentanaMensaje(string titulo, string mensaje, bool esError = false)
    {
        InitializeComponent();
        Title = titulo;
        TxtMensaje.Text = mensaje;

        if (esError)
            TxtMensaje.Foreground = Brushes.DarkRed;

        BtnAceptar.Click += (_, _) => Close();
    }
}
