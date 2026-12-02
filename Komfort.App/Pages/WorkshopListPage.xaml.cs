using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Komfort.App.Data;
using Microsoft.Data.SqlClient;

namespace Komfort.App.Pages
{
    public partial class WorkshopListPage : UserControl, IPage
    {
        private readonly MainWindow mainWindow;

        public string PageTitle => "Комфорт — Цеха для производства продукции";

        public WorkshopListPage(MainWindow mainWindow, int productId)
        {
            InitializeComponent();
            this.mainWindow = mainWindow;
            LoadWorkshops(productId);
        }

        public bool CanLeave()
        {
            return true;
        }

        public void OnReturned()
        {
        }

        private void LoadWorkshops(int productId)
        {
            var workshops = new List<WorkshopRow>();
            try
            {
                ProductRecord product = mainWindow.Database.GetProduct(productId);
                ProductNameTextBlock.Text = product == null ? string.Empty : product.Name;
                workshops = mainWindow.Database.GetProductWorkshops(productId);
            }
            catch (SqlException error)
            {
                MessageBox.Show(
                    "Не удалось загрузить список цехов.\nВернитесь назад и повторите попытку.\n\n" + error.Message,
                    "Ошибка базы данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            WorkshopsDataGrid.ItemsSource = workshops;
            EmptyTextBlock.Visibility = workshops.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            mainWindow.GoBack();
        }
    }
}
