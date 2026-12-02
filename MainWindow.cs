using System.Windows;
using System.Windows.Controls;

namespace GuiTools;

/// <summary>Main window for GuiTools.</summary>
public sealed class MainWindow : Window
{
    public MainWindow()
    {
        Title = Constants.AppName;
        Width = 800;
        Height = 500;
        MinWidth = 480;
        MinHeight = 320;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        Content = new Grid
        {
            Children =
            {
                new TextBlock
                {
                    Text = "GuiTools está pronto para começar.",
                    FontSize = 22,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            }
        };
    }
}
