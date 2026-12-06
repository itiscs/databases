using AppForBD.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AppForBD.Views
{
    public sealed partial class OrdersViewPage : Page
    {
        public OrdersViewPage()
        {
            this.InitializeComponent();
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadDataAsync();
        }

        // Универсальный метод загрузки с учетом активных фильтров
        private async Task LoadDataAsync()
        {
            using var context = new MyBaseContext();

            IQueryable<OrdersView> query = context.OrdersViews;

            string customerFilter = CustomerFilterBox.Text.Trim();
            string productFilter = ProductFilterBox.Text.Trim();

            if (!string.IsNullOrEmpty(customerFilter))
            {
                query = query.Where(o => o.Cname.Contains(customerFilter));
            }

            if (!string.IsNullOrEmpty(productFilter))
            {
                query = query.Where(o => o.Pname.Contains(productFilter));
            }

            // Передаем полученный список List<OrdersView> напрямую в ListView
            OrdersViewListView.ItemsSource = await query.AsAsyncEnumerable().ToListAsync();
        }

        // Срабатывает при изменении текста в любом из полей поиска
        private async void FilterBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            await LoadDataAsync();
        }

        // Очистка полей фильтрации
        private async void ClearFilterButton_Click(object sender, RoutedEventArgs e)
        {
            CustomerFilterBox.Text = string.Empty;
            ProductFilterBox.Text = string.Empty;
            await LoadDataAsync();
        }
    }
}
