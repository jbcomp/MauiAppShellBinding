namespace MauiAppShellBinding;

public partial class AppShellModel : BindableObject
{
    private bool _itemsVisible = true;

    public static readonly BindableProperty IsItem2VisibleProperty
        = BindableProperty.Create(nameof(IsItem2Visible), typeof(bool), typeof(AppShellModel), true, BindingMode.OneWay);

    public bool IsItem2Visible
    {
        get => (bool)GetValue(IsItem2VisibleProperty);
        set => SetValue(IsItem2VisibleProperty, value);
    }

    public void ToggleVisibility()
    {
        _itemsVisible = !_itemsVisible;

        // Set the visibility of Item 2 (bound)
        IsItem2Visible = _itemsVisible;

        // Set the visibility of Item 3 (code-behind)
        AppShell.Current.Items[2].FlyoutItemIsVisible = _itemsVisible;
    }

}
