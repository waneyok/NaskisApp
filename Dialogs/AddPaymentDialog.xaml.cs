using System;
using System.Linq;
using System.Windows;
using NaskisApp.Models;

namespace NaskisApp.Dialogs
{
    public partial class AddPaymentDialog : Window
    {
        public AddPaymentDialog()
        {
            InitializeComponent();
            CmbCase.ItemsSource = AppData.db.InsuranceCases.ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (CmbCase.SelectedItem == null || !DpPaymentDate.SelectedDate.HasValue ||
                string.IsNullOrWhiteSpace(TxtAmount.Text) || string.IsNullOrWhiteSpace(TxtPaymentNumber.Text))
            {
                MessageBox.Show("Заполните все обязательные поля.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(TxtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Сумма должна быть числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var payment = new Payments
            {
                CaseID = ((InsuranceCases)CmbCase.SelectedItem).CaseID,
                PaymentDate = DpPaymentDate.SelectedDate.Value,
                Amount = amount,
                PaymentNumber = TxtPaymentNumber.Text.Trim()
            };

            AppData.db.Payments.Add(payment);
            AppData.db.SaveChanges();
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
