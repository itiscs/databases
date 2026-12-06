using AppForBD.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;

namespace AppForBD.Views
{
    public sealed partial class CustomersPage : Page
    {
        private readonly MyBaseContext _context = new MyBaseContext();

        // Наблюдаемая коллекция для автоматического обновления списка на экране
        public ObservableCollection<Customer> CustomersList { get; set; } = new();

        public CustomersPage()
        {
            this.InitializeComponent();
        }

        // Асинхронная загрузка данных при открытии страницы
        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadCustomersAsync();
        }

        private async Task LoadCustomersAsync()
        {
            var customers = await _context.Customers.AsAsyncEnumerable().ToListAsync();
            CustomersList = new ObservableCollection<Customer>(customers);
            CustomersListView.ItemsSource = CustomersList;
        }

        // Добавление нового клиента
        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            await ShowCustomerDialogAsync(null);
        }

        // Диалоговое окно для создания и изменения записи
        private async Task ShowCustomerDialogAsync(Customer? customer)
        {
            bool isNew = customer == null;

            var nameBox = new TextBox
            {
                Header = "Имя клиента",
                Text = customer?.Name ?? ""
            };

            var cityBox = new TextBox
            {
                Header = "Город",
                Text = customer?.City ?? ""
            };

            var addressBox = new TextBox
            {
                Header = "Адрес",
                Text = customer?.Address ?? ""
            };

            var phoneBox = new NumberBox
            {
                Header = "Телефон (только цифры)",
                PlaceholderText = "79991234567",
                Value = customer?.Phone != null ? (double)customer.Phone : double.NaN,
                Minimum = 0,
                SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Hidden
            };

            var panel = new StackPanel { Spacing = 12, Padding = new Thickness(0, 0, 12, 0) };
            panel.Children.Add(nameBox);
            panel.Children.Add(cityBox);
            panel.Children.Add(addressBox);
            panel.Children.Add(phoneBox);

            var dialog = new ContentDialog
            {
                Title = isNew ? "Новый клиент" : "Редактирование клиента",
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
                string? city = string.IsNullOrWhiteSpace(cityBox.Text) ? null : cityBox.Text.Trim();
                string? address = string.IsNullOrWhiteSpace(addressBox.Text) ? null : addressBox.Text.Trim();
                decimal? phone = double.IsNaN(phoneBox.Value) ? null : (decimal)phoneBox.Value;

                if (isNew)
                {
                    var newCustomer = new Customer
                    {
                        Name = nameBox.Text.Trim(),
                        City = city,
                        Address = address,
                        Phone = phone
                    };
                    _context.Customers.Add(newCustomer);
                }
                else
                {
                    customer!.Name = nameBox.Text.Trim();
                    customer.City = city;
                    customer.Address = address;
                    customer.Phone = phone;
                }

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException ex)
                {
                    _context.ChangeTracker.Clear();
                    await ShowMessageAsync("Ошибка сохранения", ex.InnerException?.Message ?? ex.Message);
                }
                catch (Exception ex)
                {
                    await ShowMessageAsync("Ошибка сохранения", ex.Message);
                }

                await LoadCustomersAsync();
            }
        }

        // Удаление выбранного клиента
        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (CustomersListView.SelectedItem is Customer selectedCustomer)
            {
                var confirmDialog = new ContentDialog
                {
                    Title = "Подтверждение удаления",
                    Content = $"Вы действительно хотите удалить клиента «{selectedCustomer.Name}»?",
                    PrimaryButtonText = "Удалить",
                    CloseButtonText = "Отмена",
                    DefaultButton = ContentDialogButton.Close,
                    XamlRoot = this.XamlRoot
                };

                if (await confirmDialog.ShowAsync() == ContentDialogResult.Primary)
                {
                    try
                    {
                        _context.Customers.Remove(selectedCustomer);
                        await _context.SaveChangesAsync();
                        CustomersList.Remove(selectedCustomer);
                    }
                    catch (DbUpdateException)
                    {
                        _context.ChangeTracker.Clear();
                        await ShowMessageAsync("Невозможно удалить клиента",
                            "У этого клиента уже есть оформленные заказы. Сначала удалите связанные заказы.");
                    }
                    catch (Exception ex)
                    {
                        await ShowMessageAsync("Ошибка удаления", ex.Message);
                    }
                }
            }
        }

        private async void Grid_DoubleTapped(object sender, Microsoft.UI.Xaml.Input.DoubleTappedRoutedEventArgs e)
        {
            if (CustomersListView.SelectedItem is Customer selectedCustomer)
            {
                await ShowCustomerDialogAsync(selectedCustomer);
            }
        }

        private async Task ShowMessageAsync(string title, string message)
        {
            var messageDialog = new ContentDialog
            {
                Title = title,
                Content = message,
                CloseButtonText = "ОК",
                XamlRoot = this.XamlRoot
            };
            await messageDialog.ShowAsync();
        }
    }
}
