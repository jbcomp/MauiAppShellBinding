namespace MauiAppShellBinding
{
    public partial class AppShell : Shell
    {
        public AppShell(AppShellModel model)
        {
            BindingContext = model;
            InitializeComponent();
        }
    }
}
