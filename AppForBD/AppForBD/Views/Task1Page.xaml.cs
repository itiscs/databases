using AppForBD.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.EntityFrameworkCore;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AppForBD.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class Task1Page : Page
    {
        public Task1Page()
        {
            InitializeComponent();
        }
        private async void FillButtonOrm_Click(object sender, RoutedEventArgs e)
        {
            int minCount = double.IsNaN(CountNumberBox.Value) ? 0 : (int)CountNumberBox.Value;
            var resultList = new List<Task1Result>();

            using var context = new MyBaseContext();

            // Выгружаем заказы в память приложения
            var allOrders = await context.Orders.AsAsyncEnumerable().ToListAsync();

            foreach (var o in allOrders)
            {
                if (o.Count <= minCount)
                    continue;

                // Поиск связанного товара по первичному ключу в контексте данных
                var product = await context.Products.FindAsync(o.IdProd);
                if (product != null)
                {
                    resultList.Add(new Task1Result
                    {
                        Name = product.Name,
                        Orderdate = o.Orderdate,
                        Count = o.Count,
                        Price = product.Price,
                        Amount = o.Amount
                    });
                }
            }

            ResultListView.ItemsSource = resultList;
        }


        private async void FillButtonSql_Click(object sender, RoutedEventArgs e)
        {
            int minCount = double.IsNaN(CountNumberBox.Value) ? 0 : (int)CountNumberBox.Value;

            using var context = new MyBaseContext();

            // ПРАВИЛЬНО: SqlQuery принимает FormattableString и автоматически превращает {minCount} в безопасный SQL-параметр
            var query = context.Database.SqlQuery<Task1Result>($@"
            SELECT 
                Products.name, 
                Orders.orderdate, 
                Orders.count, 
                Products.price, 
                Orders.amount 
            FROM Orders 
            INNER JOIN Products ON Orders.id_prod = Products.id 
            WHERE Orders.count > {minCount}");

            ResultListView.ItemsSource = await query.AsAsyncEnumerable().ToListAsync();
        }



}
}
