using System;
using System.Windows;
using AnimeCatalogWPF.Data;

namespace AnimeCatalogWPF
{
    public partial class RegisterWindow : Window
    {
        private readonly Database _db = new Database();

        public string RegisteredUsername { get; private set; }

        public RegisterWindow()
        {
            InitializeComponent();
            UsernameBox.Focus();
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            StatusText.Text = "";

            var username = (UsernameBox.Text ?? "").Trim();
            var password = PasswordBox.Password ?? "";
            var confirm = ConfirmBox.Password ?? "";

            if (string.IsNullOrWhiteSpace(username))
            {
                StatusText.Text = "Логин обязателен.";
                return;
            }
            if (password.Length < 4)
            {
                StatusText.Text = "Пароль должен быть минимум 4 символа.";
                return;
            }
            if (!string.Equals(password, confirm, StringComparison.Ordinal))
            {
                StatusText.Text = "Пароли не совпадают.";
                return;
            }

            try
            {
                _db.RegisterUser(username, password);
                RegisteredUsername = username;
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                StatusText.Text = ex.Message;
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}


<<<<<<< HEAD

=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
