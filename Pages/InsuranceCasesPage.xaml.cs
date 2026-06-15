using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NaskisApp.Dialogs;
using NaskisApp.Models;

namespace NaskisApp.Pages
{
    public partial class InsuranceCasesPage : Page
    {
        public InsuranceCasesPage()
        {
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
            CasesGrid.ItemsSource = AppData.db.InsuranceCases.ToList();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddInsuranceCaseDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (CasesGrid.SelectedItem is InsuranceCases selected)
            {
                if (MessageBox.Show($"Удалить страховой случай #{selected.CaseID}?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    try
                    {
                        var item = AppData.db.InsuranceCases.Find(selected.CaseID);
                        if (item != null)
                        {
                            AppData.db.InsuranceCases.Remove(item);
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
                MessageBox.Show("Выберите страховой случай для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }
    }
}
