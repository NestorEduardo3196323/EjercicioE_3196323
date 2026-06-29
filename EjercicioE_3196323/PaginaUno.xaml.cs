namespace EjercicioE_3196323
{
    public partial class PaginaUno : ContentPage
    {
        public PaginaUno()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new PaginaDos());
        }
    }
}
