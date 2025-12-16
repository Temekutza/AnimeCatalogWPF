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

    STUDIOS {
        INT id PK
        VARCHAR name UK
    }

    ANIME {
        INT id PK
        VARCHAR title
        INT genre_id FK
        INT episodes
        INT rating_id FK
        INT studio_id FK
        INT year
        VARCHAR image_path
    }

    GENRES ||--o{ ANIME : "genre_id"
    RATINGS ||--o{ ANIME : "rating_id"
    STUDIOS ||--o{ ANIME : "studio_id"
```

## Связи и смысл

- **`genres (1) -> (N) anime`**: один жанр может относиться к многим аниме (`anime.genre_id`).
- **`ratings (1) -> (N) anime`**: одно значение рейтинга может относиться к многим аниме (`anime.rating_id`).
- **`studios (1) -> (N) anime`**: одна студия может относиться к многим аниме (`anime.studio_id`).
- **`users`** сейчас используется для **авторизации/ролей** и не связан внешними ключами с `anime` (нет полей `created_by/updated_by`).



