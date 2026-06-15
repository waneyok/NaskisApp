using System;
using System.Linq;
using System.Windows;
using NaskisApp.Models;

namespace NaskisApp.Dialogs
{
    public partial class AddInsuranceCaseDialog : Window
    {
        public AddInsuranceCaseDialog()
        {
            InitializeComponent();
            CmbPolicy.ItemsSource = AppData.db.Policies.ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (CmbPolicy.SelectedItem == null || !DpCaseDate.SelectedDate.HasValue ||
                string.IsNullOrWhiteSpace(TxtDescription.Text) || string.IsNullOrWhiteSpace(TxtDamage.Text))
            {
                MessageBox.Show("Заполните все обязательные поля.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(TxtDamage.Text, out decimal damage))
            {
                MessageBox.Show("Сумма ущерба должна быть числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var item = new InsuranceCases
            {
                PolicyID = ((Policies)CmbPolicy.SelectedItem).PolicyID,
                CaseDate = DpCaseDate.SelectedDate.Value,
                Description = TxtDescription.Text.Trim(),
                DamageAmount = damage,
                Status = TxtStatus.Text.Trim()
            };

            AppData.db.InsuranceCases.Add(item);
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
