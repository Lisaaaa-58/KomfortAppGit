using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Komfort.App.Data;
using Komfort.App.Pages;

namespace Komfort.App
{
    public partial class MainWindow : Window
    {
        private readonly Stack<UserControl> history = new Stack<UserControl>();
        private UserControl currentPage;

        public Database Database { get; }

        public MainWindow()
        {
            InitializeComponent();
            try
            {
                string connectionString = DatabaseInitializer.PrepareDatabase(Database.ReadConnectionString());
                Database = new Database(connectionString);
            }
            catch (InvalidOperationException error)
            {
                MessageBox.Show(
                    error.Message,
                    "Нет подключения к базе данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Application.Current.Shutdown();
                return;
            }
            catch (Exception error) when (error is System.IO.IOException || error is System.Text.Json.JsonException ||
                                          error is KeyNotFoundException)
            {
                MessageBox.Show(
                    "Не удалось прочитать строку подключения из файла appsettings.json рядом с программой.\n" +
                    "Проверьте, что файл существует и содержит параметр ConnectionString.\n\n" + error.Message,
                    "Ошибка настроек",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Application.Current.Shutdown();
                return;
            }
            NavigateTo(new ProductListPage(this), rememberCurrent: false);
        }

        public void NavigateTo(UserControl page, bool rememberCurrent = true)
        {
            if (currentPage != null && rememberCurrent)
            {
                history.Push(currentPage);
            }
            ShowPage(page);
        }

        public void GoBack()
        {
            if (history.Count == 0)
            {
                return;
            }
            if (!((IPage)currentPage).CanLeave())
            {
                return;
            }
            UserControl previousPage = history.Pop();
            ShowPage(previousPage);
            ((IPage)previousPage).OnReturned();
        }

        private void ShowPage(UserControl page)
        {
            currentPage = page;
            PageHost.Content = page;
            Title = ((IPage)page).PageTitle;
        }
    }
}
