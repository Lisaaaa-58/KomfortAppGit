using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Komfort.App.Data;
using Microsoft.Data.SqlClient;

namespace Komfort.App.Pages
{
    public partial class ProductEditPage : UserControl, IPage
    {
        private readonly MainWindow mainWindow;
        private readonly int? productId;
        private string initialState;

        public string PageTitle => productId == null
            ? "Комфорт — Добавление продукции"
            : "Комфорт — Редактирование продукции";

        public ProductEditPage(MainWindow mainWindow, int? productId)
        {
            InitializeComponent();
            this.mainWindow = mainWindow;
            this.productId = productId;
            HeaderTextBlock.Text = productId == null ? "Новая продукция" : "Редактирование продукции";
            LoadLookups();
            if (productId != null)
            {
                FillFromDatabase(productId.Value);
            }
            initialState = GetState();
        }

        public bool CanLeave()
        {
            if (GetState() == initialState)
            {
                return true;
            }
            MessageBoxResult answer = MessageBox.Show(
                "Введённые данные не сохранены и будут потеряны.\nВернуться к списку без сохранения?",
                "Несохранённые изменения",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            return answer == MessageBoxResult.Yes;
        }

        public void OnReturned()
        {
        }

        private void LoadLookups()
        {
            try
            {
                ProductTypeComboBox.ItemsSource = mainWindow.Database.GetProductTypes();
                MaterialTypeComboBox.ItemsSource = mainWindow.Database.GetMaterialTypes();
            }
            catch (SqlException error)
            {
                ShowError("Ошибка базы данных", "Не удалось загрузить справочники типов.\n\n" + error.Message);
            }
        }

        private void FillFromDatabase(int id)
        {
            ProductRecord product;
            try
            {
                product = mainWindow.Database.GetProduct(id);
            }
            catch (SqlException error)
            {
                ShowError("Ошибка базы данных", "Не удалось загрузить данные продукции.\n\n" + error.Message);
                return;
            }
            if (product == null)
            {
                ShowError(
                    "Продукция не найдена",
                    "Выбранная продукция отсутствует в базе данных (возможно, она была удалена).\n" +
                    "Вернитесь к списку и выберите другой элемент.");
                return;
            }
            ArticleTextBox.Text = product.Article.ToString();
            NameTextBox.Text = product.Name;
            PriceTextBox.Text = product.MinPartnerPrice.ToString("F2");
            ProductTypeComboBox.SelectedValue = product.ProductTypeId;
            MaterialTypeComboBox.SelectedValue = product.MaterialTypeId;
        }

        private string GetState()
        {
            return string.Join(
                "|",
                ArticleTextBox.Text,
                ProductTypeComboBox.SelectedValue,
                NameTextBox.Text,
                PriceTextBox.Text,
                MaterialTypeComboBox.SelectedValue);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ProductValidator.TryParseArticle(ArticleTextBox.Text, out long article, out string error))
            {
                ShowInputError(error);
                return;
            }
            if (ProductTypeComboBox.SelectedValue == null)
            {
                ShowInputError("Не выбран тип продукта. Выберите тип из выпадающего списка.");
                return;
            }
            if (!ProductValidator.TryParseName(NameTextBox.Text, out string name, out error))
            {
                ShowInputError(error);
                return;
            }
            if (!ProductValidator.TryParsePrice(PriceTextBox.Text, out decimal price, out error))
            {
                ShowInputError(error);
                return;
            }
            if (MaterialTypeComboBox.SelectedValue == null)
            {
                ShowInputError("Не выбран основной материал. Выберите материал из выпадающего списка.");
                return;
            }

            var product = new ProductRecord
            {
                ProductId = productId ?? 0,
                Article = article,
                Name = name,
                ProductTypeId = (int)ProductTypeComboBox.SelectedValue,
                MaterialTypeId = (int)MaterialTypeComboBox.SelectedValue,
                MinPartnerPrice = price
            };
            try
            {
                if (productId == null)
                {
                    mainWindow.Database.AddProduct(product);
                }
                else
                {
                    mainWindow.Database.UpdateProduct(product);
                }
            }
            catch (SqlException databaseError)
            {
                ShowError(
                    "Ошибка сохранения",
                    "Не удалось записать данные в базу.\nПроверьте введённые значения и повторите попытку.\n\n" +
                    databaseError.Message);
                return;
            }
            MessageBox.Show(
                "Данные о продукции успешно сохранены.",
                "Сохранено",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            initialState = GetState();
            mainWindow.GoBack();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            mainWindow.GoBack();
        }

        private static void ShowInputError(string text)
        {
            ShowError("Ошибка ввода данных", text);
        }

        private static void ShowError(string title, string text)
        {
            MessageBox.Show(text, title, MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
