using AppForBD.Helpers;
using AppForBD.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using System.Collections.ObjectModel;

namespace AppForBD.Views
{
    public sealed partial class OrdersPage : Page
    {
        private readonly MyBaseContext _context = new MyBaseContext();
        public ObservableCollection<Order> OrdersList { get; set; } = new();

        public OrdersPage()
        {
            this.InitializeComponent();
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            // Подгружаем связанные данные через навигационные свойства с помощью Include
            var query = _context.Orders
                .Include(o => o.IdCustNavigation)
                .Include(o => o.IdProdNavigation);

            var orders = await EntityFrameworkQueryableExtensions.ToListAsync(query);
            OrdersList = new ObservableCollection<Order>(orders);
            OrdersListView.ItemsSource = OrdersList;
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            await ShowOrderDialogAsync(null);
        }

        private async void ItemGrid_DoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is Order selectedOrder)
            {
                await ShowOrderDialogAsync(selectedOrder);
            }
        }

        private async Task ShowOrderDialogAsync(Order? order)
        {
            bool isNew = order == null;

            // Загружаем актуальные справочники клиентов и товаров для выпадающих списков
            var customers = await EntityFrameworkQueryableExtensions.ToListAsync(_context.Customers);
            var products = await EntityFrameworkQueryableExtensions.ToListAsync(_context.Products);

            // Выпадающий список клиентов
            var customerCombo = new ComboBox
            {
                Header = "Клиент",
                ItemsSource = customers,
                DisplayMemberPath = "Name",     // Отображаемое поле
                SelectedValuePath = "Id",       // Значение ключа (IdCust)
                SelectedValue = order?.IdCust,
                HorizontalAlignment = HorizontalAlignment.Stretch
            };

            // Выпадающий список товаров
            var productCombo = new ComboBox
            {
                Header = "Товар",
                ItemsSource = products,
                DisplayMemberPath = "Name",
                SelectedValuePath = "Id",       // Значение ключа (IdProd)
                SelectedValue = order?.IdProd,
                HorizontalAlignment = HorizontalAlignment.Stretch
            };

            // Поле ввода количества
            var countBox = new NumberBox
            {
                Header = "Количество",
                Value = order?.Count ?? 1,
                Minimum = 1,
                SmallChange = 1,
                SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Inline
            };

            // Поле итоговой суммы
            var amountBox = new NumberBox
            {
                Header = "Сумма заказа",
                Value = order?.Amount != null ? (double)order.Amount : 0,
                Minimum = 0,
                SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Inline
            };

            // Локальная функция для автоматического расчета суммы (Цена * Количество)
            void RecalculateAmount()
            {
                if (productCombo.SelectedItem is Product selectedProd && selectedProd.Price.HasValue)
                {
                    int qty = double.IsNaN(countBox.Value) ? 0 : (int)countBox.Value;
                    amountBox.Value = (double)(selectedProd.Price.Value * qty);
                }
            }

            // Пересчитываем сумму при смене товара или количества
            productCombo.SelectionChanged += (s, args) => RecalculateAmount();
            countBox.ValueChanged += (s, args) => RecalculateAmount();

            // Календарь для выбора даты заказа
            var datePicker = new CalendarDatePicker
            {
                Header = "Дата заказа",
                Date = order != null ? new DateTimeOffset(order.Orderdate) : DateTimeOffset.Now,
                HorizontalAlignment = HorizontalAlignment.Stretch
            };

            var panel = new StackPanel { Spacing = 12 };
            panel.Children.Add(customerCombo);
            panel.Children.Add(productCombo);
            panel.Children.Add(countBox);
            panel.Children.Add(amountBox);
            panel.Children.Add(datePicker);

            var dialog = new ContentDialog
            {
                Title = isNew ? "Новый заказ" : $"Редактирование заказа №{order!.Id}",
                Content = new ScrollViewer
                {
                    Content = panel,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto
                },
                PrimaryButtonText = "Сохранить",
                CloseButtonText = "Отмена",
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = this.XamlRoot
            };

            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            {
                // Проверяем, что выбраны клиент и товар
                if (customerCombo.SelectedValue is not int idCust ||
                    productCombo.SelectedValue is not int idProd)
                {
                    await DialogHelper.ShowMessageAsync(this.XamlRoot, "Внимание", "Необходимо выбрать клиента и товар из списка.");
                    return;
                }

                int? count = double.IsNaN(countBox.Value) ? null : (int)countBox.Value;
                decimal? amount = double.IsNaN(amountBox.Value) ? null : (decimal)amountBox.Value;
                DateTime orderDate = datePicker.Date?.DateTime ?? DateTime.Now;

                try
                {
                    if (isNew)
                    {
                        var newOrder = new Order
                        {
                            IdCust = idCust,
                            IdProd = idProd,
                            Count = count,
                            Amount = amount,
                            Orderdate = orderDate
                        };
                        _context.Orders.Add(newOrder);
                    }
                    else
                    {
                        order!.IdCust = idCust;
                        order.IdProd = idProd;
                        order.Count = count;
                        order.Amount = amount;
                        order.Orderdate = orderDate;
                    }

                    await _context.SaveChangesAsync();
                    await LoadOrdersAsync();
                }
                catch (DbUpdateException ex)
                {
                    _context.ChangeTracker.Clear();
                    await LoadOrdersAsync();
                    await DialogHelper.ShowMessageAsync(this.XamlRoot, "Ошибка сохранения",
                        $"Не удалось сохранить заказ.\nДетали: {ex.InnerException?.Message ?? ex.Message}");
                }
                catch (Exception ex)
                {
                    await DialogHelper.ShowMessageAsync(this.XamlRoot, "Ошибка", ex.Message);
                }
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersListView.SelectedItem is Order selectedOrder)
            {
                var confirmDialog = new ContentDialog
                {
                    Title = "Подтверждение удаления",
                    Content = $"Вы действительно хотите удалить заказ №{selectedOrder.Id} от {selectedOrder.Orderdate.ToShortDateString()}?",
                    PrimaryButtonText = "Удалить",
                    CloseButtonText = "Отмена",
                    DefaultButton = ContentDialogButton.Close,
                    XamlRoot = this.XamlRoot
                };

                if (await confirmDialog.ShowAsync() == ContentDialogResult.Primary)
                {
                    try
                    {
                        _context.Orders.Remove(selectedOrder);
                        await _context.SaveChangesAsync();
                        OrdersList.Remove(selectedOrder);
                    }
                    catch (Exception ex)
                    {
                        _context.ChangeTracker.Clear();
                        await DialogHelper.ShowMessageAsync(this.XamlRoot, "Ошибка удаления", ex.Message);
                    }
                }
            }
        }
    }
}
