using System;
using System.Windows;
using AnimeCatalogWPF.Data;
using AnimeCatalogWPF.Models;

namespace AnimeCatalogWPF
{
    public partial class LoginWindow : Window
    {
        private readonly Database _db = new Database();

        public LoginWindow()
        {
            InitializeComponent();
            UsernameBox.Focus();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            StatusText.Text = "";

            var username = (UsernameBox.Text ?? "").Trim();
            var password = PasswordBox.Password ?? "";

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                StatusText.Text = "Введите логин и пароль.";
                return;
            }

            try
            {
                UserContext user = _db.AuthenticateUser(username, password);
                if (user == null)
                {
                    StatusText.Text = "Неверный логин или пароль.";
                    return;
                }

                var main = new MainWindow(user);
                Application.Current.MainWindow = main;
                main.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка авторизации:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            var win = new RegisterWindow { Owner = this };
            if (win.ShowDialog() == true)
            {
                UsernameBox.Text = win.RegisteredUsername ?? UsernameBox.Text;
                PasswordBox.Clear();
                PasswordBox.Focus();
                StatusText.Text = "Регистрация успешна. Теперь войдите.";
            }
        }
    }
}


<<<<<<< HEAD

=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
