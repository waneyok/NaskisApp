using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NaskisApp.Dialogs;
using NaskisApp.Models;

namespace NaskisApp.Pages
{
    public partial class PaymentsPage : Page
    {
        public PaymentsPage()
        {
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
            PaymentsGrid.ItemsSource = AppData.db.Payments.ToList();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddPaymentDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (PaymentsGrid.SelectedItem is Payments selected)
            {
                if (MessageBox.Show($"Удалить платёж #{selected.PaymentID}?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    try
                    {
                        var item = AppData.db.Payments.Find(selected.PaymentID);
                        if (item != null)
                        {
                            AppData.db.Payments.Remove(item);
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
                MessageBox.Show("Выберите платёж для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }
    }
}
