using System.Windows;
using AnimeCatalogWPF.Data;
using AnimeCatalogWPF.Models;

namespace AnimeCatalogWPF
{
    public partial class MainWindow : Window
    {
        private readonly Database db = new Database();
        private readonly UserContext _user;

        public MainWindow() : this(new UserContext { Username = "(design)", IsAdmin = true })
        {
        }

        public MainWindow(UserContext user)
        {
            _user = user ?? new UserContext { Username = "user", IsAdmin = false };
            InitializeComponent();
            ApplyPermissions();
            LoadAnime();
        }

        private Anime SelectedAnime
        {
            get { return AnimeGrid.SelectedItem as Anime; }
        }

        private void LoadAnime(string search = null)
        {
            try
            {
                // Пока без поискового запроса в SQL: фильтрация по названию сделаем позже при необходимости
                var items = db.GetAnimeList();
                if (!string.IsNullOrWhiteSpace(search))
                {
                    search = search.Trim().ToLowerInvariant();
                    items = items.FindAll(a => (a.Title ?? "").ToLowerInvariant().Contains(search));
                }

                AnimeGrid.ItemsSource = items;
                StatusText.Text = "Пользователь: " + _user.Username + (_user.IsAdmin ? " (admin)" : "") + " | Записей: " + items.Count;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyPermissions()
        {
            var canEdit = _user != null && _user.IsAdmin;
            if (AddButton != null) AddButton.IsEnabled = canEdit;
            if (EditButton != null) EditButton.IsEnabled = canEdit;
            if (DeleteButton != null) DeleteButton.IsEnabled = canEdit;
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadAnime(SearchBox.Text);
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            LoadAnime(SearchBox.Text);
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (_user == null || !_user.IsAdmin) return;
            var win = new AnimeEditorWindow(null) { Owner = this };
            if (win.ShowDialog() != true) return;

            try
            {
                db.AddAnime(win.ResultAnime);
                LoadAnime(SearchBox.Text);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка добавления:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (_user == null || !_user.IsAdmin) return;
            if (SelectedAnime == null)
            {
                MessageBox.Show("Выбери строку в таблице.", "Редактирование", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var win = new AnimeEditorWindow(SelectedAnime) { Owner = this };
            if (win.ShowDialog() != true) return;

            try
            {
                db.UpdateAnime(win.ResultAnime);
                LoadAnime(SearchBox.Text);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка редактирования:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (_user == null || !_user.IsAdmin) return;
            if (SelectedAnime == null)
            {
                MessageBox.Show("Выбери строку в таблице.", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var confirm = MessageBox.Show("Удалить «" + SelectedAnime.Title + "» (Id=" + SelectedAnime.Id + ")?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                db.DeleteAnime(SelectedAnime.Id);
                LoadAnime(SearchBox.Text);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка удаления:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AnimeGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (SelectedAnime != null)
            {
                Edit_Click(sender, new RoutedEventArgs());
            }
        }
    }
}
