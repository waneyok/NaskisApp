using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NaskisApp.Dialogs;
using NaskisApp.Models;

namespace NaskisApp.Pages
{
    public partial class RolesPage : Page
    {
        public RolesPage()
        {
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
            RolesList.ItemsSource = AppData.db.Roles.ToList();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddRoleDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (RolesList.SelectedItem is Roles selected)
            {
                int userCount = AppData.db.Users.Count(u => u.RoleID == selected.RoleID);
                if (userCount > 0)
                {
                    MessageBox.Show("Нельзя удалить роль, к которой привязаны пользователи.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (MessageBox.Show($"Удалить роль '{selected.RoleName}'?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    try
                    {
                        var role = AppData.db.Roles.Find(selected.RoleID);
                        if (role != null)
                        {
                            AppData.db.Roles.Remove(role);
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
                MessageBox.Show("Выберите роль для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }
    }
}
