using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using AnimeCatalogWPF.Models;
using Microsoft.Win32;
using AnimeCatalogWPF.Data;

namespace AnimeCatalogWPF
{
    public partial class AnimeEditorWindow : Window
    {
        private readonly Anime _original;
        private readonly Database _db = new Database();

        public Anime ResultAnime { get; private set; }

        public AnimeEditorWindow(Anime original)
        {
            InitializeComponent();
            _original = original;

            LoadLookups();

            if (original != null)
            {
                Title = "Редактирование аниме";
                TitleBox.Text = original.Title ?? "";
                EpisodesBox.Text = original.Episodes.HasValue ? original.Episodes.Value.ToString(CultureInfo.InvariantCulture) : "";
                YearBox.Text = original.Year.HasValue ? original.Year.Value.ToString(CultureInfo.InvariantCulture) : "";
                ImagePathBox.Text = original.ImagePath ?? "";
                UpdatePreview(original.ImageFullPath);

                SelectGenre(original);
                SelectRating(original);
<<<<<<< HEAD
                SelectStudio(original);
=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
            }
            else
            {
                Title = "Добавить аниме";
<<<<<<< HEAD
                // Чтобы не сохранялось NULL случайно — выберем первое значение, если список есть
                if (GenreCombo.Items.Count > 0 && GenreCombo.SelectedIndex < 0) GenreCombo.SelectedIndex = 0;
                if (RatingCombo.Items.Count > 0 && RatingCombo.SelectedIndex < 0) RatingCombo.SelectedIndex = 0;
                if (StudioCombo.Items.Count > 0 && StudioCombo.SelectedIndex < 0) StudioCombo.SelectedIndex = 0;
=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
            }
        }

        private void LoadLookups()
        {
            try
            {
                GenreCombo.ItemsSource = _db.GetGenres();
                RatingCombo.ItemsSource = _db.GetRatings();
<<<<<<< HEAD
                StudioCombo.ItemsSource = _db.GetStudios();
=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
            }
            catch
            {
                // Если таблиц нет/не созданы — просто оставим комбобоксы пустыми
                GenreCombo.ItemsSource = null;
                RatingCombo.ItemsSource = null;
<<<<<<< HEAD
                StudioCombo.ItemsSource = null;
=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
            }
        }

        private void SelectGenre(Anime original)
        {
            var list = GenreCombo.ItemsSource as System.Collections.IEnumerable;
            if (list == null) return;

            foreach (var item in list)
            {
                var g = item as Genre;
                if (g == null) continue;
                if (original.GenreId.HasValue && g.Id == original.GenreId.Value)
                {
                    GenreCombo.SelectedItem = g;
                    return;
                }
                if (!string.IsNullOrWhiteSpace(original.Genre) && string.Equals(g.Name, original.Genre, StringComparison.OrdinalIgnoreCase))
                {
                    GenreCombo.SelectedItem = g;
                    return;
                }
            }
        }

        private void SelectRating(Anime original)
        {
            var list = RatingCombo.ItemsSource as System.Collections.IEnumerable;
            if (list == null) return;

            foreach (var item in list)
            {
                var r = item as RatingOption;
                if (r == null) continue;
                if (original.RatingId.HasValue && r.Id == original.RatingId.Value)
                {
                    RatingCombo.SelectedItem = r;
                    return;
                }
                if (original.Rating.HasValue && r.Value == original.Rating.Value)
                {
                    RatingCombo.SelectedItem = r;
                    return;
                }
            }
        }

<<<<<<< HEAD
        private void SelectStudio(Anime original)
        {
            var list = StudioCombo.ItemsSource as System.Collections.IEnumerable;
            if (list == null) return;

            foreach (var item in list)
            {
                var s = item as Studio;
                if (s == null) continue;
                if (original.StudioId.HasValue && s.Id == original.StudioId.Value)
                {
                    StudioCombo.SelectedItem = s;
                    return;
                }
                if (!string.IsNullOrWhiteSpace(original.Studio) && string.Equals(s.Name, original.Studio, StringComparison.OrdinalIgnoreCase))
                {
                    StudioCombo.SelectedItem = s;
                    return;
                }
            }
        }

=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
        private void BrowseImage_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog();
            dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*";
            dlg.Multiselect = false;
            if (dlg.ShowDialog(this) != true) return;

            try
            {
                var imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
                if (!Directory.Exists(imagesDir)) Directory.CreateDirectory(imagesDir);

                var fileName = Path.GetFileName(dlg.FileName);
                var destFullPath = Path.Combine(imagesDir, fileName);
                File.Copy(dlg.FileName, destFullPath, true);

                // В БД храним относительный путь, чтобы работало на другом ПК
                ImagePathBox.Text = Path.Combine("images", fileName);
                UpdatePreview(destFullPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить картинку:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdatePreview(string fullPath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fullPath) || !File.Exists(fullPath))
                {
                    PreviewImage.Source = null;
                    return;
                }

                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.UriSource = new Uri(fullPath, UriKind.Absolute);
                bmp.EndInit();
                PreviewImage.Source = bmp;
            }
            catch
            {
                PreviewImage.Source = null;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var title = (TitleBox.Text ?? "").Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Название обязательно.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            int? episodes = null;
            if (!string.IsNullOrWhiteSpace(EpisodesBox.Text))
            {
                int parsed;
                if (!int.TryParse(EpisodesBox.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed))
                {
                    MessageBox.Show("Серии: введи целое число.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                episodes = parsed;
            }

            int? genreId = null;
            string genreName = null;
            var selectedGenre = GenreCombo.SelectedItem as Genre;
            if (selectedGenre != null)
            {
                genreId = selectedGenre.Id;
                genreName = selectedGenre.Name;
            }

            int? ratingId = null;
            decimal? ratingValue = null;
            var selectedRating = RatingCombo.SelectedItem as RatingOption;
            if (selectedRating != null)
            {
                ratingId = selectedRating.Id;
                ratingValue = selectedRating.Value;
            }

<<<<<<< HEAD
            int? studioId = null;
            string studioName = null;
            var selectedStudio = StudioCombo.SelectedItem as Studio;
            if (selectedStudio != null)
            {
                studioId = selectedStudio.Id;
                studioName = selectedStudio.Name;
            }

=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
            int? year = null;
            if (!string.IsNullOrWhiteSpace(YearBox.Text))
            {
                int parsed;
                if (!int.TryParse(YearBox.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed))
                {
                    MessageBox.Show("Год: введи целое число.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                year = parsed;
            }

            ResultAnime = new Anime
            {
                Id = _original != null ? _original.Id : 0,
                Title = title,
                GenreId = genreId,
                RatingId = ratingId,
<<<<<<< HEAD
                StudioId = studioId,
                Genre = genreName,
                Studio = studioName,
=======
                Genre = genreName,
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
                Episodes = episodes,
                Rating = ratingValue,
                Year = year,
                ImagePath = string.IsNullOrWhiteSpace(ImagePathBox.Text) ? null : ImagePathBox.Text.Trim()
            };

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


