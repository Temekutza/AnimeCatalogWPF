-- Нормализация БД anime_catalog: таблицы genres/ratings + anime с genre_id/rating_id
-- Кодировка: utf8mb4

-- 1) Справочник жанров
CREATE TABLE IF NOT EXISTS genres (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(50) NOT NULL UNIQUE
) ENGINE=InnoDB
  DEFAULT CHARSET=utf8mb4
  COLLATE=utf8mb4_unicode_ci;

-- 2) Справочник рейтингов (значение 0.0..10.0 или как ты решишь)
CREATE TABLE IF NOT EXISTS ratings (
    id INT AUTO_INCREMENT PRIMARY KEY,
    value DECIMAL(3,1) NOT NULL UNIQUE
) ENGINE=InnoDB
  DEFAULT CHARSET=utf8mb4
  COLLATE=utf8mb4_unicode_ci;

<<<<<<< HEAD
-- 3) Справочник студий
CREATE TABLE IF NOT EXISTS studios (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE
) ENGINE=InnoDB
  DEFAULT CHARSET=utf8mb4
  COLLATE=utf8mb4_unicode_ci;

=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
-- ============================================================
-- ВАРИАНТ A (проще): пересоздать таблицу anime (данные удалятся)
-- ============================================================
-- DROP TABLE IF EXISTS anime;
-- CREATE TABLE anime (
--     id INT AUTO_INCREMENT PRIMARY KEY,
--     title VARCHAR(255) NOT NULL,
--     genre_id INT NULL,
--     episodes INT NULL,
--     rating_id INT NULL,
--     year INT NULL,
--     image_path VARCHAR(255) NULL,
<<<<<<< HEAD
--     studio_id INT NULL,
--     CONSTRAINT fk_anime_genre FOREIGN KEY (genre_id) REFERENCES genres(id),
--     CONSTRAINT fk_anime_rating FOREIGN KEY (rating_id) REFERENCES ratings(id)
--     ,CONSTRAINT fk_anime_studio FOREIGN KEY (studio_id) REFERENCES studios(id)
=======
--     CONSTRAINT fk_anime_genre FOREIGN KEY (genre_id) REFERENCES genres(id),
--     CONSTRAINT fk_anime_rating FOREIGN KEY (rating_id) REFERENCES ratings(id)
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
-- ) ENGINE=InnoDB
--   DEFAULT CHARSET=utf8mb4
--   COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- ВАРИАНТ B (сохранить данные): миграция со старой схемы
-- Ожидается, что в anime есть старые поля: genre (VARCHAR) и rating (DECIMAL)
-- ============================================================

-- 1) Добавим новые колонки (если их нет)
ALTER TABLE anime
    ADD COLUMN IF NOT EXISTS genre_id INT NULL,
<<<<<<< HEAD
    ADD COLUMN IF NOT EXISTS rating_id INT NULL,
    ADD COLUMN IF NOT EXISTS studio_id INT NULL;
=======
    ADD COLUMN IF NOT EXISTS rating_id INT NULL;
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e

-- 2) Заполним справочники из существующих значений
INSERT IGNORE INTO genres(name)
SELECT DISTINCT TRIM(genre) AS name
FROM anime
WHERE genre IS NOT NULL AND TRIM(genre) <> '';

INSERT IGNORE INTO ratings(value)
SELECT DISTINCT rating
FROM anime
WHERE rating IS NOT NULL;

-- 3) Проставим foreign keys в anime
UPDATE anime a
JOIN genres g ON g.name = TRIM(a.genre)
SET a.genre_id = g.id
WHERE a.genre IS NOT NULL AND TRIM(a.genre) <> '';

UPDATE anime a
JOIN ratings r ON r.value = a.rating
SET a.rating_id = r.id
WHERE a.rating IS NOT NULL;

-- 4) (Опционально) добавить внешние ключи
-- Если ругнётся на несовпадающие типы/индексы, скажи — подправлю под твою версию MySQL.
ALTER TABLE anime
    ADD CONSTRAINT IF NOT EXISTS fk_anime_genre FOREIGN KEY (genre_id) REFERENCES genres(id),
<<<<<<< HEAD
    ADD CONSTRAINT IF NOT EXISTS fk_anime_rating FOREIGN KEY (rating_id) REFERENCES ratings(id),
    ADD CONSTRAINT IF NOT EXISTS fk_anime_studio FOREIGN KEY (studio_id) REFERENCES studios(id);
=======
    ADD CONSTRAINT IF NOT EXISTS fk_anime_rating FOREIGN KEY (rating_id) REFERENCES ratings(id);
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e

-- 5) (Опционально) после проверки можно удалить старые колонки:
-- ALTER TABLE anime DROP COLUMN genre, DROP COLUMN rating;


<<<<<<< HEAD

=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
