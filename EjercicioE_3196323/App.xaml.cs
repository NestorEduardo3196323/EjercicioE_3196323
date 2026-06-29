using Microsoft.Extensions.DependencyInjection;

namespace EjercicioE_3196323
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new PaginaUno()));
        }
    }
}