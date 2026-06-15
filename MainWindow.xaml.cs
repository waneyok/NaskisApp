using System;
using System.Windows;
using System.Windows.Controls;
using NaskisApp.Pages;

namespace NaskisApp
{
    public partial class MainWindow : Window
    {
        private ClientsPage _clientsPage;
        private PoliciesPage _policiesPage;
        private InsuranceCasesPage _casesPage;
        private PaymentsPage _paymentsPage;
        private UsersPage _usersPage;
        private RolesPage _rolesPage;

        public MainWindow()
        {
            if (string.IsNullOrEmpty(App.CurrentUserRole))
            {
                var loginWindow = new LoginWindow();
                if (loginWindow.ShowDialog() == true)
                {
                    App.CurrentUserRole = loginWindow.UserRole;
                    App.CurrentUserLogin = loginWindow.UserLogin;
                }
                else
                {
                    Loaded += (s, e) => Close();
                    return;
                }
            }

            InitializeComponent();

            _clientsPage = new ClientsPage();
            _policiesPage = new PoliciesPage();
            _casesPage = new InsuranceCasesPage();
            _paymentsPage = new PaymentsPage();
            _usersPage = new UsersPage();
            _rolesPage = new RolesPage();

            ClientsFrame.Navigate(_clientsPage);
            PoliciesFrame.Navigate(_policiesPage);
            CasesFrame.Navigate(_casesPage);
            PaymentsFrame.Navigate(_paymentsPage);
            UsersFrame.Navigate(_usersPage);
            RolesFrame.Navigate(_rolesPage);

            ApplyRolePermissions();
        }

        private void ApplyRolePermissions()
        {
            string role = (App.CurrentUserRole ?? "").ToLower();

            if (role == "operator")
            {
                MainTabControl.Items.RemoveAt(5);
                MainTabControl.Items.RemoveAt(4);
                MainTabControl.Items.RemoveAt(3);
                MainTabControl.Items.RemoveAt(2);
                _clientsPage.SetReadOnlyMode();
                _policiesPage.SetReadOnlyMode();
            }
            else if (role == "manager")
            {
                MainTabControl.Items.RemoveAt(5);
                MainTabControl.Items.RemoveAt(4);
            }

            Title = $"Наскис — {App.CurrentUserRole} ({App.CurrentUserLogin})";
        }

        private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!(e.Source is TabControl)) return;

            switch (MainTabControl.SelectedIndex)
            {
                case 0: _clientsPage.LoadData(); break;
                case 1: _policiesPage.LoadData(); break;
                case 2: _casesPage.LoadData(); break;
                case 3: _paymentsPage.LoadData(); break;
                case 4: _usersPage.LoadData(); break;
                case 5: _rolesPage.LoadData(); break;
            }
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            var aboutPage = new AboutPage();
            var aboutWindow = new Window
            {
                Title = "О программе — Наскис",
                Content = aboutPage,
                Width = 550,
                Height = 600,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Background = FindResource("Background") as System.Windows.Media.Brush,
                ResizeMode = ResizeMode.NoResize
            };
            aboutWindow.ShowDialog();
        }
    }
}
