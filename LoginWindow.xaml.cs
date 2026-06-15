using System.Linq;
using System.Windows;
using NaskisApp.Models;

namespace NaskisApp
{
    public partial class LoginWindow : Window
    {
        public string UserRole { get; private set; }
        public string UserLogin { get; private set; }

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string password = TxtPassword.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                TxtError.Text = "Введите логин и пароль.";
                return;
            }

            var user = AppData.db.Users.Include("Roles")
                .FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user == null)
            {
                TxtError.Text = "Неверный логин или пароль.";
                return;
            }

            UserRole = user.Roles?.RoleName ?? "";
            UserLogin = user.Login;
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
