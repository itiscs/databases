using AppForBD.Views;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AppForBD
{
    /// <summary>
    /// The application window. This hosts a Frame that displays pages. Add your
    /// UI and logic to MainPage.xaml / MainPage.xaml.cs instead of here so you
    /// can use Page features such as navigation events and the Loaded lifecycle.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            AppWindow.SetIcon("Assets/AppIcon.ico");
        }
        private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItem is NavigationViewItem selectedItem)
            {
                string? pageTag = selectedItem.Tag?.ToString();

                switch (pageTag)
                {
                    case "Customers":
                        ContentFrame.Navigate(typeof(CustomersPage));
                        break;
                    case "Products":
                        ContentFrame.Navigate(typeof(ProductsPage));
                        break;
                    case "Orders":
                        ContentFrame.Navigate(typeof(OrdersPage));
                        break;
                    case "OrdersView":
                        ContentFrame.Navigate(typeof(OrdersViewPage));
                        break;
                    case "Task1":
                        ContentFrame.Navigate(typeof(Task1Page));
                        break;
                    case "Task2":
                        ContentFrame.Navigate(typeof(Task2Page));
                        break;
                    case "Task3":
                        ContentFrame.Navigate(typeof(Task3Page));
                        break;
                }
            }
        }
    }
}
