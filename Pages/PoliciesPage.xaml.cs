using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NaskisApp.Dialogs;
using NaskisApp.Models;

namespace NaskisApp.Pages
{
    public partial class PoliciesPage : Page
    {
        public PoliciesPage()
        {
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
            PoliciesGrid.ItemsSource = AppData.db.Policies.ToList();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddPolicyDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (PoliciesGrid.SelectedItem is Policies selected)
            {
                if (MessageBox.Show($"Удалить полис {selected.PolicyNumber}?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    try
                    {
                        var policy = AppData.db.Policies.Find(selected.PolicyID);
                        if (policy != null)
                        {
                            AppData.db.Policies.Remove(policy);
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
                MessageBox.Show("Выберите полис для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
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
    }
}
