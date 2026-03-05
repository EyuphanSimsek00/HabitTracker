using Avalonia.Controls;
using Avalonia.Input;


namespace HabitTracker.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

    }

    private void Window_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            this.BeginMoveDrag(e);
        }
    }
    private void PriorityBorder_PointerPressed(object? sender, Avalonia.Input.PointerPressedEventArgs e)
    {
        // Sadece SOL TIKA basýldýysa çalýþýr
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            if (sender is Avalonia.Controls.Control control)
            {
                // Menüyü zorla ekranda göster
                Avalonia.Controls.Primitives.FlyoutBase.ShowAttachedFlyout(control);

                // Týklamanýn arkadaki listeye kaçmasýný engelle! (SÝHÝRLÝ KOD)
                e.Handled = true;
            }
        }
    }
    public void OnPriorityTapped(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is Avalonia.Controls.Control control)
        {
            Avalonia.Controls.Primitives.FlyoutBase.ShowAttachedFlyout(control);
        }
    }
}