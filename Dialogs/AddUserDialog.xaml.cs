using System.Linq;
using System.Windows;
using NaskisApp.Models;

namespace NaskisApp.Dialogs
{
    public partial class AddUserDialog : Window
    {
        public AddUserDialog()
        {
            InitializeComponent();
            CmbRole.ItemsSource = AppData.db.Roles.ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtLogin.Text) || string.IsNullOrWhiteSpace(TxtPassword.Password) || CmbRole.SelectedItem == null)
            {
                MessageBox.Show("Заполните все обязательные поля.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = new Users
            {
                Login = TxtLogin.Text.Trim(),
                Password = TxtPassword.Password,
                RoleID = ((Roles)CmbRole.SelectedItem).RoleID
            };

            AppData.db.Users.Add(user);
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
