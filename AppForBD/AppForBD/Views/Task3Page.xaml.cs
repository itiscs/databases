using AppForBD.Models;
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
    public sealed partial class Task3Page : Page
    {
        public Task3Page()
        {
            InitializeComponent();
            DateToPicker.Date = DateTimeOffset.Now;
        }

        private async void FillButtonSql_Click(object sender, RoutedEventArgs e)
        {
            string city = CityTextBox.Text.Trim();
            decimal price = double.IsNaN(PriceNumberBox.Value) ? 0m : (decimal)PriceNumberBox.Value;
            DateTime date = DateToPicker.Date?.DateTime ?? DateTime.Now;

            using var context = new MyBaseContext();

            var query = context.Database.SqlQuery<Task3Result>($@"
                SELECT name 
                FROM Customers c
                WHERE c.city = {city} 
                  AND NOT EXISTS (
                      SELECT * FROM Products p 
                      WHERE p.price > {price} 
                        AND NOT EXISTS (
                            SELECT * FROM Orders o 
                            WHERE o.id_prod = p.id 
                              AND o.id_cust = c.id 
                              AND o.orderdate < {date}
                        )
                  )");

            var result = await query.AsAsyncEnumerable().ToListAsync();
            ResultListView.ItemsSource = result;
            EmptyResultInfoBar.IsOpen = result.Count == 0;

        }

        private async void FillButtonOrm_Click(object sender, RoutedEventArgs e)
        {
            string city = CityTextBox.Text.Trim();
            decimal price = double.IsNaN(PriceNumberBox.Value) ? 0m : (decimal)PriceNumberBox.Value;
            DateTime date = DateToPicker.Date?.DateTime ?? DateTime.Now;

            using var context = new MyBaseContext();

            // Загружаем таблицы в память один раз перед циклами
            var customers = await context.Customers.AsAsyncEnumerable().ToListAsync();
            var products = await context.Products.AsAsyncEnumerable().ToListAsync();
            var orders = await context.Orders.AsAsyncEnumerable().ToListAsync();

            var lst = new List<Task3Result>();

            foreach (var c in customers)
            {
                // Если другой город — переходим к следующему покупателю
                if (c.City != city)
                    continue;

                bool allProd = true;
                foreach (var p in products)
                {
                    // Цена не выше заданной — переходим к следующему товару
                    if (p.Price <= price)
                        continue;

                    bool exOrder = false;
                    foreach (var o in orders)
                    {
                        if (o.IdCust == c.Id && o.IdProd == p.Id && o.Orderdate < date)
                        {
                            exOrder = true; // Нашли подходящий заказ
                            break;
                        }
                    }

                    if (!exOrder)
                    {
                        allProd = false; // Нет ни одного заказа подходящего товара
                        break;
                    }
                }

                if (allProd)
                {
                    // Для всех товаров с ценой больше заданной существуют заказы
                    lst.Add(new Task3Result { Name = c.Name });
                }
            }

            ResultListView.ItemsSource = lst;
            EmptyResultInfoBar.IsOpen = lst.Count == 0;
        }
    }
}
