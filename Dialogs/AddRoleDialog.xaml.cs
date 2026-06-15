using System.Windows;
using NaskisApp.Models;

namespace NaskisApp.Dialogs
{
    public partial class AddRoleDialog : Window
    {
        public AddRoleDialog()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtRoleName.Text))
            {
                MessageBox.Show("Введите название роли.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var role = new Roles { RoleName = TxtRoleName.Text.Trim() };
            AppData.db.Roles.Add(role);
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
