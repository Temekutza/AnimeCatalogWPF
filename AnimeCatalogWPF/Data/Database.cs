using MySql.Data.MySqlClient;
using AnimeCatalogWPF.Models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace AnimeCatalogWPF.Data
{
    public class Database
    {
        // Строка подключения (поменяй password=... под свой MySQL)
        private string connectionString =
            "server=localhost;port=3306;database=anime_catalog;user=root;password=root;";

        private bool ColumnExists(MySqlConnection conn, string table, string column)
        {
            const string sql = @"SELECT COUNT(*)
FROM information_schema.columns
WHERE table_schema = DATABASE()
  AND table_name = @table
  AND column_name = @column;";

            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@table", table);
                cmd.Parameters.AddWithValue("@column", column);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

<<<<<<< HEAD
        private bool TableExists(MySqlConnection conn, string table)
        {
            const string sql = @"SELECT COUNT(*)
FROM information_schema.tables
WHERE table_schema = DATABASE()
  AND table_name = @table;";

            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@table", table);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
        private static string Sha256Hex(string text)
        {
            // Совместимо с MySQL SHA2(..., 256): hex-string
            if (text == null) text = "";
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(text);
                var hash = sha.ComputeHash(bytes);
                var sb = new StringBuilder(hash.Length * 2);
                for (var i = 0; i < hash.Length; i++)
                {
                    sb.Append(hash[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }

        public UserContext AuthenticateUser(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username)) return null;

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                // подстроимся под схему users
                var hasRole = ColumnExists(conn, "users", "role");
                var hasIsAdmin = ColumnExists(conn, "users", "is_admin");

                var sql = "SELECT id, username, password_hash";
                if (hasRole) sql += ", role";
                if (hasIsAdmin) sql += ", is_admin";
                sql += " FROM users WHERE username=@u LIMIT 1;";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return null;

                        var id = reader.GetInt32(reader.GetOrdinal("id"));
                        var dbUser = reader.GetString(reader.GetOrdinal("username"));
                        var dbHash = reader.GetString(reader.GetOrdinal("password_hash"));

                        var inputHash = Sha256Hex(password);
                        if (!string.Equals(dbHash, inputHash, StringComparison.OrdinalIgnoreCase))
                            return null;

                        var isAdmin = false;

                        if (hasRole)
                        {
                            var roleOrd = reader.GetOrdinal("role");
                            if (!reader.IsDBNull(roleOrd))
                            {
                                var role = reader.GetString(roleOrd);
                                if (string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase)) isAdmin = true;
                            }
                        }
                        if (!isAdmin && hasIsAdmin)
                        {
                            var ord = reader.GetOrdinal("is_admin");
                            if (!reader.IsDBNull(ord))
                            {
                                isAdmin = reader.GetInt32(ord) == 1;
                            }
                        }
                        // fallback: если нет колонок ролей — считаем admin только по логину
                        if (!hasRole && !hasIsAdmin && string.Equals(dbUser, "admin", StringComparison.OrdinalIgnoreCase))
                            isAdmin = true;

                        return new UserContext { Id = id, Username = dbUser, IsAdmin = isAdmin };
                    }
                }
            }
        }

        public void RegisterUser(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username)) throw new Exception("Логин обязателен.");
            if (password == null || password.Length < 4) throw new Exception("Пароль должен быть минимум 4 символа.");

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                var hasRole = ColumnExists(conn, "users", "role");
                var hasIsAdmin = ColumnExists(conn, "users", "is_admin");

                var hash = Sha256Hex(password);

                string sql;
                if (hasRole)
                {
                    sql = "INSERT INTO users (username, password_hash, role) VALUES (@u, @h, 'user');";
                }
                else if (hasIsAdmin)
                {
                    sql = "INSERT INTO users (username, password_hash, is_admin) VALUES (@u, @h, 0);";
                }
                else
                {
                    sql = "INSERT INTO users (username, password_hash) VALUES (@u, @h);";
                }

                try
                {
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@h", hash);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (MySqlException ex)
                {
                    // 1062: Duplicate entry
                    if (ex.Number == 1062)
                        throw new Exception("Такой логин уже существует.");
                    throw;
                }
            }
        }

        public List<Genre> GetGenres()
        {
            var list = new List<Genre>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                const string sql = "SELECT id, name FROM genres ORDER BY name;";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Genre
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("id")),
                            Name = reader.GetString(reader.GetOrdinal("name"))
                        });
                    }
                }
            }
            return list;
        }

        public List<RatingOption> GetRatings()
        {
            var list = new List<RatingOption>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                const string sql = "SELECT id, value FROM ratings ORDER BY value DESC;";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new RatingOption
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("id")),
                            Value = Convert.ToDecimal(reader.GetValue(reader.GetOrdinal("value")))
                        });
                    }
                }
            }
            return list;
        }

<<<<<<< HEAD
        public List<Studio> GetStudios()
        {
            var list = new List<Studio>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                const string sql = "SELECT id, name FROM studios ORDER BY name;";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Studio
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("id")),
                            Name = reader.GetString(reader.GetOrdinal("name"))
                        });
                    }
                }
            }
            return list;
        }

=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
        public List<Anime> GetAnimeList()
        {
            var list = new List<Anime>();

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                var hasGenreId = ColumnExists(conn, "anime", "genre_id");
                var hasRatingId = ColumnExists(conn, "anime", "rating_id");
<<<<<<< HEAD
                var hasStudioId = ColumnExists(conn, "anime", "studio_id");
                var hasImagePath = ColumnExists(conn, "anime", "image_path");
                var hasStudiosTable = TableExists(conn, "studios");
=======
                var hasImagePath = ColumnExists(conn, "anime", "image_path");
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e

                // Новая схема: anime.genre_id + anime.rating_id + JOIN на справочники
                var sql = (hasGenreId && hasRatingId)
                    ? (hasImagePath
<<<<<<< HEAD
                        ? (hasStudioId
                            ? @"SELECT a.id, a.title, a.genre_id, g.name AS genre_name, a.episodes, a.rating_id, r.value AS rating_value, a.year, a.image_path, a.studio_id, s.name AS studio_name
FROM anime a
LEFT JOIN genres g ON g.id = a.genre_id
LEFT JOIN ratings r ON r.id = a.rating_id
LEFT JOIN studios s ON s.id = a.studio_id
ORDER BY a.id DESC;"
                            : @"SELECT a.id, a.title, a.genre_id, g.name AS genre_name, a.episodes, a.rating_id, r.value AS rating_value, a.year, a.image_path
=======
                        ? @"SELECT a.id, a.title, a.genre_id, g.name AS genre_name, a.episodes, a.rating_id, r.value AS rating_value, a.year, a.image_path
FROM anime a
LEFT JOIN genres g ON g.id = a.genre_id
LEFT JOIN ratings r ON r.id = a.rating_id
ORDER BY a.id DESC;"
                        : @"SELECT a.id, a.title, a.genre_id, g.name AS genre_name, a.episodes, a.rating_id, r.value AS rating_value, a.year
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
FROM anime a
LEFT JOIN genres g ON g.id = a.genre_id
LEFT JOIN ratings r ON r.id = a.rating_id
ORDER BY a.id DESC;")
<<<<<<< HEAD
                        : (hasStudioId
                            ? @"SELECT a.id, a.title, a.genre_id, g.name AS genre_name, a.episodes, a.rating_id, r.value AS rating_value, a.year, a.studio_id, s.name AS studio_name
FROM anime a
LEFT JOIN genres g ON g.id = a.genre_id
LEFT JOIN ratings r ON r.id = a.rating_id
LEFT JOIN studios s ON s.id = a.studio_id
ORDER BY a.id DESC;"
                            : @"SELECT a.id, a.title, a.genre_id, g.name AS genre_name, a.episodes, a.rating_id, r.value AS rating_value, a.year
FROM anime a
LEFT JOIN genres g ON g.id = a.genre_id
LEFT JOIN ratings r ON r.id = a.rating_id
ORDER BY a.id DESC;"))
                    : (hasStudioId && hasStudiosTable
                        ? @"SELECT a.*, s.name AS studio_name
FROM anime a
LEFT JOIN studios s ON s.id = a.studio_id
ORDER BY a.id DESC;"
                        : "SELECT * FROM anime ORDER BY id DESC;"); // старая схема (genre/rating)
=======
                    : "SELECT * FROM anime ORDER BY id DESC;"; // старая схема (genre/rating)
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e

                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    var idOrd = reader.GetOrdinal("id");
                    var titleOrd = reader.GetOrdinal("title");

                    var episodesOrd = -1;
                    try { episodesOrd = reader.GetOrdinal("episodes"); } catch (IndexOutOfRangeException) { episodesOrd = -1; }

                    var yearOrd = -1;
                    try { yearOrd = reader.GetOrdinal("year"); } catch (IndexOutOfRangeException) { yearOrd = -1; }

                    // старая схема
                    var genreOrd = -1;
                    try { genreOrd = reader.GetOrdinal("genre"); } catch (IndexOutOfRangeException) { genreOrd = -1; }
                    var ratingOrd = -1;
                    try { ratingOrd = reader.GetOrdinal("rating"); } catch (IndexOutOfRangeException) { ratingOrd = -1; }

                    // новая схема (JOIN)
                    var genreIdOrd = -1;
                    try { genreIdOrd = reader.GetOrdinal("genre_id"); } catch (IndexOutOfRangeException) { genreIdOrd = -1; }
                    var genreNameOrd = -1;
                    try { genreNameOrd = reader.GetOrdinal("genre_name"); } catch (IndexOutOfRangeException) { genreNameOrd = -1; }

                    var ratingIdOrd = -1;
                    try { ratingIdOrd = reader.GetOrdinal("rating_id"); } catch (IndexOutOfRangeException) { ratingIdOrd = -1; }
                    var ratingValueOrd = -1;
                    try { ratingValueOrd = reader.GetOrdinal("rating_value"); } catch (IndexOutOfRangeException) { ratingValueOrd = -1; }

<<<<<<< HEAD
                    var studioIdOrd = -1;
                    try { studioIdOrd = reader.GetOrdinal("studio_id"); } catch (IndexOutOfRangeException) { studioIdOrd = -1; }
                    var studioNameOrd = -1;
                    try { studioNameOrd = reader.GetOrdinal("studio_name"); } catch (IndexOutOfRangeException) { studioNameOrd = -1; }

=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
                    var imagePathOrd = -1;
                    try { imagePathOrd = reader.GetOrdinal("image_path"); } catch (IndexOutOfRangeException) { imagePathOrd = -1; }

                    while (reader.Read())
                    {
                        int? genreId = null;
                        if (genreIdOrd >= 0 && !reader.IsDBNull(genreIdOrd)) genreId = reader.GetInt32(genreIdOrd);

                        int? ratingId = null;
                        if (ratingIdOrd >= 0 && !reader.IsDBNull(ratingIdOrd)) ratingId = reader.GetInt32(ratingIdOrd);

<<<<<<< HEAD
                        int? studioId = null;
                        if (studioIdOrd >= 0 && !reader.IsDBNull(studioIdOrd)) studioId = reader.GetInt32(studioIdOrd);

=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
                        string genreName = null;
                        if (genreNameOrd >= 0 && !reader.IsDBNull(genreNameOrd)) genreName = reader.GetString(genreNameOrd);
                        else if (genreOrd >= 0 && !reader.IsDBNull(genreOrd)) genreName = reader.GetString(genreOrd);

<<<<<<< HEAD
                        string studioName = null;
                        if (studioNameOrd >= 0 && !reader.IsDBNull(studioNameOrd)) studioName = reader.GetString(studioNameOrd);

=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
                        decimal? ratingValue = null;
                        if (ratingValueOrd >= 0 && !reader.IsDBNull(ratingValueOrd)) ratingValue = Convert.ToDecimal(reader.GetValue(ratingValueOrd));
                        else if (ratingOrd >= 0 && !reader.IsDBNull(ratingOrd)) ratingValue = Convert.ToDecimal(reader.GetValue(ratingOrd));

                        list.Add(new Anime
                        {
                            Id = reader.GetInt32(idOrd),
                            Title = reader.GetString(titleOrd),
                            GenreId = genreId,
                            RatingId = ratingId,
<<<<<<< HEAD
                            StudioId = studioId,
                            Genre = genreName,
                            Studio = studioName,
=======
                            Genre = genreName,
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
                            Episodes = (episodesOrd < 0 || reader.IsDBNull(episodesOrd)) ? (int?)null : reader.GetInt32(episodesOrd),
                            Rating = ratingValue,
                            Year = (yearOrd < 0 || reader.IsDBNull(yearOrd)) ? (int?)null : reader.GetInt32(yearOrd),
                            ImagePath = (imagePathOrd < 0 || reader.IsDBNull(imagePathOrd)) ? null : reader.GetString(imagePathOrd),
                        });
                    }
                }
            }

            return list;
        }

        public int AddAnime(Anime anime)
        {
            if (anime == null) throw new ArgumentNullException("anime");
            if (string.IsNullOrWhiteSpace(anime.Title)) throw new ArgumentException("Title is required.", "anime");

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                var hasGenreId = ColumnExists(conn, "anime", "genre_id");
                var hasRatingId = ColumnExists(conn, "anime", "rating_id");
<<<<<<< HEAD
                var hasStudioId = ColumnExists(conn, "anime", "studio_id");
=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
                var hasImagePath = ColumnExists(conn, "anime", "image_path");

                string sql;
                if (hasGenreId && hasRatingId)
                {
                    sql = hasImagePath
<<<<<<< HEAD
                        ? (hasStudioId
                            ? @"INSERT INTO anime (title, genre_id, episodes, rating_id, year, image_path, studio_id)
VALUES (@title, @genre_id, @episodes, @rating_id, @year, @image_path, @studio_id);
SELECT LAST_INSERT_ID();"
                            : @"INSERT INTO anime (title, genre_id, episodes, rating_id, year, image_path)
VALUES (@title, @genre_id, @episodes, @rating_id, @year, @image_path);
SELECT LAST_INSERT_ID();")
                        : (hasStudioId
                            ? @"INSERT INTO anime (title, genre_id, episodes, rating_id, year, studio_id)
VALUES (@title, @genre_id, @episodes, @rating_id, @year, @studio_id);
SELECT LAST_INSERT_ID();"
                            : @"INSERT INTO anime (title, genre_id, episodes, rating_id, year)
VALUES (@title, @genre_id, @episodes, @rating_id, @year);
SELECT LAST_INSERT_ID();");
=======
                        ? @"INSERT INTO anime (title, genre_id, episodes, rating_id, year, image_path)
VALUES (@title, @genre_id, @episodes, @rating_id, @year, @image_path);
SELECT LAST_INSERT_ID();"
                        : @"INSERT INTO anime (title, genre_id, episodes, rating_id, year)
VALUES (@title, @genre_id, @episodes, @rating_id, @year);
SELECT LAST_INSERT_ID();";
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
                }
                else
                {
                    // старая схема
                    sql = hasImagePath
<<<<<<< HEAD
                        ? (hasStudioId
                            ? @"INSERT INTO anime (title, genre, episodes, rating, year, image_path, studio_id)
VALUES (@title, @genre, @episodes, @rating, @year, @image_path, @studio_id);
SELECT LAST_INSERT_ID();"
                            : @"INSERT INTO anime (title, genre, episodes, rating, year, image_path)
VALUES (@title, @genre, @episodes, @rating, @year, @image_path);
SELECT LAST_INSERT_ID();")
                        : (hasStudioId
                            ? @"INSERT INTO anime (title, genre, episodes, rating, year, studio_id)
VALUES (@title, @genre, @episodes, @rating, @year, @studio_id);
SELECT LAST_INSERT_ID();"
                            : @"INSERT INTO anime (title, genre, episodes, rating, year)
VALUES (@title, @genre, @episodes, @rating, @year);
SELECT LAST_INSERT_ID();");
=======
                        ? @"INSERT INTO anime (title, genre, episodes, rating, year, image_path)
VALUES (@title, @genre, @episodes, @rating, @year, @image_path);
SELECT LAST_INSERT_ID();"
                        : @"INSERT INTO anime (title, genre, episodes, rating, year)
VALUES (@title, @genre, @episodes, @rating, @year);
SELECT LAST_INSERT_ID();";
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
                }

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@title", anime.Title);
                    cmd.Parameters.AddWithValue("@episodes", (object)anime.Episodes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@year", (object)anime.Year ?? DBNull.Value);

                    if (hasGenreId && hasRatingId)
                    {
                        cmd.Parameters.AddWithValue("@genre_id", (object)anime.GenreId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@rating_id", (object)anime.RatingId ?? DBNull.Value);
<<<<<<< HEAD
                        if (hasStudioId) cmd.Parameters.AddWithValue("@studio_id", (object)anime.StudioId ?? DBNull.Value);
=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@genre", (object)anime.Genre ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@rating", (object)anime.Rating ?? DBNull.Value);
<<<<<<< HEAD
                        if (hasStudioId) cmd.Parameters.AddWithValue("@studio_id", (object)anime.StudioId ?? DBNull.Value);
=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
                    }

                    if (hasImagePath) cmd.Parameters.AddWithValue("@image_path", (object)anime.ImagePath ?? DBNull.Value);

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public void UpdateAnime(Anime anime)
        {
            if (anime == null) throw new ArgumentNullException("anime");
            if (anime.Id <= 0) throw new ArgumentException("Invalid Id.", "anime");
            if (string.IsNullOrWhiteSpace(anime.Title)) throw new ArgumentException("Title is required.", "anime");

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                var hasGenreId = ColumnExists(conn, "anime", "genre_id");
                var hasRatingId = ColumnExists(conn, "anime", "rating_id");
<<<<<<< HEAD
                var hasStudioId = ColumnExists(conn, "anime", "studio_id");
=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
                var hasImagePath = ColumnExists(conn, "anime", "image_path");

                string sql;
                if (hasGenreId && hasRatingId)
                {
                    sql = hasImagePath
<<<<<<< HEAD
                        ? (hasStudioId
                            ? @"UPDATE anime
SET title=@title, genre_id=@genre_id, episodes=@episodes, rating_id=@rating_id, year=@year, image_path=@image_path, studio_id=@studio_id
WHERE id=@id;"
                            : @"UPDATE anime
SET title=@title, genre_id=@genre_id, episodes=@episodes, rating_id=@rating_id, year=@year, image_path=@image_path
WHERE id=@id;")
                        : (hasStudioId
                            ? @"UPDATE anime
SET title=@title, genre_id=@genre_id, episodes=@episodes, rating_id=@rating_id, year=@year, studio_id=@studio_id
WHERE id=@id;"
                            : @"UPDATE anime
SET title=@title, genre_id=@genre_id, episodes=@episodes, rating_id=@rating_id, year=@year
WHERE id=@id;");
=======
                        ? @"UPDATE anime
SET title=@title, genre_id=@genre_id, episodes=@episodes, rating_id=@rating_id, year=@year, image_path=@image_path
WHERE id=@id;"
                        : @"UPDATE anime
SET title=@title, genre_id=@genre_id, episodes=@episodes, rating_id=@rating_id, year=@year
WHERE id=@id;";
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
                }
                else
                {
                    sql = hasImagePath
<<<<<<< HEAD
                        ? (hasStudioId
                            ? @"UPDATE anime
SET title=@title, genre=@genre, episodes=@episodes, rating=@rating, year=@year, image_path=@image_path, studio_id=@studio_id
WHERE id=@id;"
                            : @"UPDATE anime
SET title=@title, genre=@genre, episodes=@episodes, rating=@rating, year=@year, image_path=@image_path
WHERE id=@id;")
                        : (hasStudioId
                            ? @"UPDATE anime
SET title=@title, genre=@genre, episodes=@episodes, rating=@rating, year=@year, studio_id=@studio_id
WHERE id=@id;"
                            : @"UPDATE anime
SET title=@title, genre=@genre, episodes=@episodes, rating=@rating, year=@year
WHERE id=@id;");
=======
                        ? @"UPDATE anime
SET title=@title, genre=@genre, episodes=@episodes, rating=@rating, year=@year, image_path=@image_path
WHERE id=@id;"
                        : @"UPDATE anime
SET title=@title, genre=@genre, episodes=@episodes, rating=@rating, year=@year
WHERE id=@id;";
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
                }

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", anime.Id);
                    cmd.Parameters.AddWithValue("@title", anime.Title);
                    cmd.Parameters.AddWithValue("@episodes", (object)anime.Episodes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@year", (object)anime.Year ?? DBNull.Value);

                    if (hasGenreId && hasRatingId)
                    {
                        cmd.Parameters.AddWithValue("@genre_id", (object)anime.GenreId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@rating_id", (object)anime.RatingId ?? DBNull.Value);
<<<<<<< HEAD
                        if (hasStudioId) cmd.Parameters.AddWithValue("@studio_id", (object)anime.StudioId ?? DBNull.Value);
=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@genre", (object)anime.Genre ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@rating", (object)anime.Rating ?? DBNull.Value);
<<<<<<< HEAD
                        if (hasStudioId) cmd.Parameters.AddWithValue("@studio_id", (object)anime.StudioId ?? DBNull.Value);
=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
                    }

                    if (hasImagePath) cmd.Parameters.AddWithValue("@image_path", (object)anime.ImagePath ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteAnime(int id)
        {
            if (id <= 0) throw new ArgumentOutOfRangeException("id");

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                const string sql = "DELETE FROM anime WHERE id=@id;";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
