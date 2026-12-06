using AppForBD.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AppForBD.Views
{
    public sealed partial class Task2Page : Page
    {
        private List<Task2Result> _data = new();
        private string _currentSortColumn = string.Empty;
        private bool _isAscending = true;

        public Task2Page()
        {
            InitializeComponent();
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            using var context = new MyBaseContext();

            var query = context.Database.SqlQuery<Task2Result>($@"
                SELECT 
                    c.name AS Cname, 
                    p.name AS Pname, 
                    o.orderdate, 
                    o.amount,
                    SUM(o.amount) OVER (PARTITION BY o.id_prod) AS Totalsum,
                    RANK() OVER (PARTITION BY o.id_cust ORDER BY o.orderdate) AS Rank
                FROM Orders o 
                JOIN Customers c ON o.id_cust = c.id
                JOIN Products p ON o.id_prod = p.id");

            _data = await query.AsAsyncEnumerable().ToListAsync();
            ResultListView.ItemsSource = _data;
        }

        // Сортировка по клиенту или товару при нажатии на заголовок
        private void SortHeader_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string column)
            {
                if (_currentSortColumn == column)
                {
                    _isAscending = !_isAscending;
                }
                else
                {
                    _currentSortColumn = column;
                    _isAscending = true;
                }

                IEnumerable<Task2Result> sorted = column switch
                {
                    "Cname" => _isAscending ? _data.OrderBy(x => x.Cname) : _data.OrderByDescending(x => x.Cname),
                    "Pname" => _isAscending ? _data.OrderBy(x => x.Pname) : _data.OrderByDescending(x => x.Pname),
                    _ => _data
                };

                ResultListView.ItemsSource = sorted.ToList();
            }
        }
    }
}
