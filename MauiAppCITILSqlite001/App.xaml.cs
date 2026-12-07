namespace MauiAppCITILSqlite001
{
    public partial class App : Application
    {
        private readonly IServiceProvider _servicios;

        public App(IServiceProvider servicios)
        {
            InitializeComponent();
            _servicios = servicios;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Se inicia con la página de categorías (maestro) usando pila de navegación
            var inicio = _servicios.GetRequiredService<CategoriasPage>();
            var navegacion = new NavigationPage(inicio)
            {
                BarBackgroundColor = Color.FromArgb("#512BD4"),
                BarTextColor = Colors.White
            };
            return new Window(navegacion);
        }
    }
}
