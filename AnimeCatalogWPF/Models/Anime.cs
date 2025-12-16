using System;
using System.IO;

namespace AnimeCatalogWPF.Models
{
    public class Anime
    {
        public int Id { get; set; }
        public string Title { get; set; }
        // Для новой схемы (genres/ratings)
        public int? GenreId { get; set; }
        public int? RatingId { get; set; }
<<<<<<< HEAD
        public int? StudioId { get; set; }

        // Для отображения (и для обратной совместимости со старой схемой)
        public string Genre { get; set; }
        public string Studio { get; set; }
=======

        // Для отображения (и для обратной совместимости со старой схемой)
        public string Genre { get; set; }
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
        public int? Episodes { get; set; }
        public decimal? Rating { get; set; }
        public int? Year { get; set; }
        public string ImagePath { get; set; }

        public string ImageFullPath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(ImagePath)) return null;
                if (Path.IsPathRooted(ImagePath)) return ImagePath;
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ImagePath);
            }
        }
    }
}
