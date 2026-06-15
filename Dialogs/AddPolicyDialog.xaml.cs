using System;
using System.Linq;
using System.Windows;
using NaskisApp.Models;

namespace NaskisApp.Dialogs
{
    public partial class AddPolicyDialog : Window
    {
        public AddPolicyDialog()
        {
            InitializeComponent();
            CmbClient.ItemsSource = AppData.db.Clients.ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (CmbClient.SelectedItem == null || string.IsNullOrWhiteSpace(TxtPolicyNumber.Text) ||
                string.IsNullOrWhiteSpace(TxtPolicyType.Text) || !DpStartDate.SelectedDate.HasValue ||
                !DpEndDate.SelectedDate.HasValue || string.IsNullOrWhiteSpace(TxtPremium.Text))
            {
                MessageBox.Show("Заполните все обязательные поля.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(TxtPremium.Text, out decimal premium))
            {
                MessageBox.Show("Премия должна быть числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var policy = new Policies
            {
                ClientID = ((Clients)CmbClient.SelectedItem).ClientID,
                PolicyNumber = TxtPolicyNumber.Text.Trim(),
                PolicyType = TxtPolicyType.Text.Trim(),
                StartDate = DpStartDate.SelectedDate.Value,
                EndDate = DpEndDate.SelectedDate.Value,
                Premium = premium,
                Status = TxtStatus.Text.Trim()
            };

            AppData.db.Policies.Add(policy);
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
