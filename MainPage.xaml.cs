namespace MauiAppShellBinding;

public partial class MainPage : ContentPage
{
    private readonly AppShellModel _appShellModel;

    public MainPage(AppShellModel appShellModel)
    {
        _appShellModel = appShellModel;
        InitializeComponent();
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        _appShellModel.ToggleVisibility();
    }
}
