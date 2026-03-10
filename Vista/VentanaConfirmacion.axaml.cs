using Avalonia.Controls;

namespace BibliotecaApp.Vista;

public partial class VentanaConfirmacion : Window
{
    public VentanaConfirmacion(string titulo, string mensaje)
    {
        InitializeComponent();
        Title = titulo;
        TxtMensaje.Text = mensaje;

        BtnSi.Click += (_, _) => Close(true);
        BtnNo.Click += (_, _) => Close(false);
    }
}
