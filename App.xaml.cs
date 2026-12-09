namespace MauiAppShellBinding
{
    public partial class App : Application
    {
        private readonly AppShellModel _model;

        public App(AppShellModel model)
        {
            _model = model;
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell(_model));
        }
    }
}