namespace kvalladaresExamen
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            //Navegación y el inicio de la APP
            return new Window(new NavigationPage (new Views.Login()));
        }
    }
}