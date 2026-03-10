using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using BibliotecaApp.Vista;
using BibliotecaApp.Controlador;
using BibliotecaApp.Modelo;

namespace BibliotecaApp;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var gestorBd = new GestorBD("biblioteca.db");
            gestorBd.InicializarBD();

            var controlador = new ControladorBiblioteca(gestorBd);
            var ventanaPrincipal = new VentanaPrincipal(controlador);

            desktop.MainWindow = ventanaPrincipal;
        }

        base.OnFrameworkInitializationCompleted();
    }
}
