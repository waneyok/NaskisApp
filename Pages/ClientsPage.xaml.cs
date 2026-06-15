using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NaskisApp.Dialogs;
using NaskisApp.Models;

namespace NaskisApp.Pages
{
    public partial class ClientsPage : Page
    {
        private List<Clients> _allClients;

        public ClientsPage()
        {
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
            try
            {
                _allClients = AppData.db.Clients.ToList();
                ClientsGrid.ItemsSource = _allClients;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клиентов:\n{ex.Message}\n\n{ex.InnerException?.Message}", "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddClientDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (ClientsGrid.SelectedItem is Clients selected)
            {
                if (MessageBox.Show($"Удалить клиента {selected.LastName} {selected.FirstName}?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    try
                    {
                        var client = AppData.db.Clients.Find(selected.ClientID);
                        if (client != null)
                        {
                            AppData.db.Clients.Remove(client);
                            AppData.db.SaveChanges();
                            LoadData();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите клиента для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        public void SetReadOnlyMode()
        {
            BtnAdd.Visibility = Visibility.Collapsed;
            BtnDelete.Visibility = Visibility.Collapsed;
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_allClients == null) return;
            string filter = TxtSearch.Text.ToLower();
            if (string.IsNullOrWhiteSpace(filter))
            {
                ClientsGrid.ItemsSource = _allClients;
                return;
            }
            ClientsGrid.ItemsSource = _allClients.Where(c =>
                (c.LastName != null && c.LastName.ToLower().Contains(filter)) ||
                (c.FirstName != null && c.FirstName.ToLower().Contains(filter)) ||
                (c.Phone != null && c.Phone.ToLower().Contains(filter)) ||
                (c.INN != null && c.INN.ToLower().Contains(filter))
            ).ToList();
        }
    }
}
