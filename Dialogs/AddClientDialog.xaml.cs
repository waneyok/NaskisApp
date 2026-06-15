using System.Windows;
using NaskisApp.Models;

namespace NaskisApp.Dialogs
{
    public partial class AddClientDialog : Window
    {
        public AddClientDialog()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtLastName.Text) || string.IsNullOrWhiteSpace(TxtFirstName.Text) ||
                string.IsNullOrWhiteSpace(TxtAddress.Text) || string.IsNullOrWhiteSpace(TxtPhone.Text) ||
                string.IsNullOrWhiteSpace(TxtINN.Text))
            {
                MessageBox.Show("Заполните все обязательные поля.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var client = new Clients
            {
                LastName = TxtLastName.Text.Trim(),
                FirstName = TxtFirstName.Text.Trim(),
                MiddleName = TxtMiddleName.Text.Trim(),
                Address = TxtAddress.Text.Trim(),
                Phone = TxtPhone.Text.Trim(),
                INN = TxtINN.Text.Trim()
            };

            AppData.db.Clients.Add(client);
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
