# ER-диаграмма (anime_catalog)

Ниже ER‑диаграмма базы данных `anime_catalog` в формате Mermaid.

```mermaid
erDiagram
    USERS {
        INT id PK
        VARCHAR username UK
        VARCHAR password_hash
        VARCHAR role
        TINYINT is_admin
    }

    GENRES {
        INT id PK
        VARCHAR name UK
    }

    RATINGS {
        INT id PK
        DECIMAL value UK
    }

<<<<<<< HEAD
    STUDIOS {
        INT id PK
        VARCHAR name UK
    }

=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
    ANIME {
        INT id PK
        VARCHAR title
        INT genre_id FK
        INT episodes
        INT rating_id FK
<<<<<<< HEAD
        INT studio_id FK
=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
        INT year
        VARCHAR image_path
    }

    GENRES ||--o{ ANIME : "genre_id"
    RATINGS ||--o{ ANIME : "rating_id"
<<<<<<< HEAD
    STUDIOS ||--o{ ANIME : "studio_id"
=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
```

## Связи и смысл

- **`genres (1) -> (N) anime`**: один жанр может относиться к многим аниме (`anime.genre_id`).
- **`ratings (1) -> (N) anime`**: одно значение рейтинга может относиться к многим аниме (`anime.rating_id`).
<<<<<<< HEAD
- **`studios (1) -> (N) anime`**: одна студия может относиться к многим аниме (`anime.studio_id`).
- **`users`** сейчас используется для **авторизации/ролей** и не связан внешними ключами с `anime` (нет полей `created_by/updated_by`).



=======
- **`users`** сейчас используется для **авторизации/ролей** и не связан внешними ключами с `anime` (нет полей `created_by/updated_by`).


>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
