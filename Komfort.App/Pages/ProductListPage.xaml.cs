using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Komfort.App.Data;
using Microsoft.Data.SqlClient;

namespace Komfort.App.Pages
{
    public partial class ProductListPage : UserControl, IPage
    {
        private readonly MainWindow mainWindow;

        public string PageTitle => "Комфорт — Список продукции";

        public ProductListPage(MainWindow mainWindow)
        {
            InitializeComponent();
            this.mainWindow = mainWindow;
            LoadProducts();
        }

        public bool CanLeave()
        {
            return true;
        }

        public void OnReturned()
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            List<ProductListItem> products;
            try
            {
                products = mainWindow.Database.GetProducts();
            }
            catch (SqlException error)
            {
                MessageBox.Show(
                    "Не удалось загрузить список продукции.\n" +
                    "Проверьте, что SQL Server запущен, база Komfort создана скриптом database\\komfort_mssql.sql, " +
                    "а строка подключения в appsettings.json верна, и перезапустите приложение.\n\nПодробности: " + error.Message,
                    "Ошибка базы данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                products = new List<ProductListItem>();
            }
            ProductsItemsControl.ItemsSource = products;
            EmptyTextBlock.Visibility = products.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            mainWindow.NavigateTo(new ProductEditPage(mainWindow, null));
        }

        private void Card_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var product = (ProductListItem)((FrameworkElement)sender).DataContext;
            mainWindow.NavigateTo(new ProductEditPage(mainWindow, product.ProductId));
        }

        private void WorkshopsButton_Click(object sender, RoutedEventArgs e)
        {
            var product = (ProductListItem)((FrameworkElement)sender).DataContext;
            mainWindow.NavigateTo(new WorkshopListPage(mainWindow, product.ProductId));
        }
    }
}
