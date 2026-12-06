using AppForBD.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;

namespace AppForBD.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class ProductsPage : Page
    {
        private readonly MyBaseContext _context = new MyBaseContext();

        // Наблюдаемая коллекция для автоматического обновления списка на экране
        public ObservableCollection<Product> ProductsList { get; set; } = new();

        public ProductsPage()
        {
            this.InitializeComponent();
        }

        // Асинхронная загрузка данных при открытии страницы
        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadProductsAsync();
        }

        private async Task LoadProductsAsync()
        {
            var products = await _context.Products.AsAsyncEnumerable().ToListAsync();
            ProductsList = new ObservableCollection<Product>(products);
            ProductsListView.ItemsSource = ProductsList;
        }

        // Добавление нового товара
        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            await ShowProductDialogAsync(null);
        }

       
        // Диалоговое окно для создания и изменения записи
        private async Task ShowProductDialogAsync(Product? product)
        {
            bool isNew = product == null;

            var nameBox = new TextBox
            {
                Header = "Наименование товара",
                Text = product?.Name ?? ""
            };

            var edIzmBox = new TextBox
            {
                Header = "Единица измерения",
                PlaceholderText = "шт., кг, уп.",
                Text = product?.EdIzm ?? ""
            };

            var priceBox = new NumberBox
            {
                Header = "Цена",
                Value = product?.Price != null ? (double)product.Price : 0,
                Minimum = 0,
                SmallChange = 10,
                LargeChange = 100,
                SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Inline
            };

            var countBox = new NumberBox
            {
                Header = "Количество на складе",
                Value = product?.Count ?? 0,
                Minimum = 0,
                SmallChange = 1,
                LargeChange = 10,
                SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Inline
            };

            var panel = new StackPanel { Spacing = 12 };
            panel.Children.Add(nameBox);
            panel.Children.Add(edIzmBox);
            panel.Children.Add(priceBox);
            panel.Children.Add(countBox);

            var dialog = new ContentDialog
            {
                Title = isNew ? "Новый товар" : "Редактирование товара",
                Content = panel,
                PrimaryButtonText = "Сохранить",
                CloseButtonText = "Отмена",
                DefaultButton = ContentDialogButton.Primary,
                // Обязательная привязка диалога к визуальному дереву текущей страницы
                XamlRoot = this.XamlRoot
            };

            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            {
                // Защита от пустых полей NumberBox (double.NaN) и приведение к типам модели
                decimal? price = double.IsNaN(priceBox.Value) ? null : (decimal)priceBox.Value;
                int? count = double.IsNaN(countBox.Value) ? null : (int)countBox.Value;
                string? edIzm = string.IsNullOrWhiteSpace(edIzmBox.Text) ? null : edIzmBox.Text.Trim();

                if (isNew)
                {
                    var newProduct = new Product
                    {
                        Name = nameBox.Text.Trim(),
                        EdIzm = edIzm,
                        Price = price,
                        Count = count
                    };
                    _context.Products.Add(newProduct);
                }
                else
                {
                    product!.Name = nameBox.Text.Trim();
                    product.EdIzm = edIzm;
                    product.Price = price;
                    product.Count = count;
                }

                try
                {
                    // Асинхронное сохранение изменений в MS SQL Server
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException ex)
                {
                    _context.ChangeTracker.Clear();
                    await ShowMessageAsync("Ошибка сохранения", ex.InnerException.Message);
                }
                catch (Exception ex)
                {
                    await ShowMessageAsync("Ошибка сохранения", ex.Message);
                }
                await LoadProductsAsync();
            }
        }

        // Удаление выбранного товара
        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsListView.SelectedItem is Product selectedProduct)
            {
                // Запрос подтверждения у пользователя
                var confirmDialog = new ContentDialog
                {
                    Title = "Подтверждение удаления",
                    Content = $"Вы действительно хотите удалить товар «{selectedProduct.Name}»?",
                    PrimaryButtonText = "Удалить",
                    CloseButtonText = "Отмена",
                    DefaultButton = ContentDialogButton.Close,
                    XamlRoot = this.XamlRoot
                };

                if (await confirmDialog.ShowAsync() == ContentDialogResult.Primary)
                {
                    try
                    {
                        _context.Products.Remove(selectedProduct);
                        await _context.SaveChangesAsync();
                        ProductsList.Remove(selectedProduct);
                    }
                    catch (DbUpdateException)
                    {
                        // Отменяем пометку на удаление в контексте EF Core
                        _context.ChangeTracker.Clear();
                        await ShowMessageAsync("Невозможно удалить товар",
                            "Этот товар уже используется в существующих заказах. Сначала удалите связанные заказы.");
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
            await ShowProductDialogAsync(ProductsListView.SelectedItem as Product);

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
