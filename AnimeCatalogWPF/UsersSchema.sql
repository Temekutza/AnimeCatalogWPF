-- Таблица users для авторизации (SHA256 hex)
-- Минимальный вариант (хватит для текущего кода):
CREATE TABLE IF NOT EXISTS users (
  id INT AUTO_INCREMENT PRIMARY KEY,
  username VARCHAR(50) NOT NULL UNIQUE,
  password_hash VARCHAR(64) NOT NULL
) ENGINE=InnoDB
  DEFAULT CHARSET=utf8mb4
  COLLATE=utf8mb4_unicode_ci;

-- Рекомендуемо добавить роль (если хочешь управлять правами в БД):
ALTER TABLE users
  ADD COLUMN IF NOT EXISTS role VARCHAR(20) NULL;

-- Либо вариант через флаг:
ALTER TABLE users
  ADD COLUMN IF NOT EXISTS is_admin TINYINT(1) NULL DEFAULT 0;

-- Примеры: создать админа/пользователя (SHA2 в MySQL = SHA256 hex)
-- (если используешь role)
INSERT INTO users (username, password_hash, role) VALUES
('admin', SHA2('admin123', 256), 'admin')
ON DUPLICATE KEY UPDATE password_hash=VALUES(password_hash), role=VALUES(role);

INSERT INTO users (username, password_hash, role) VALUES
('user1', SHA2('password1', 256), 'user')
ON DUPLICATE KEY UPDATE password_hash=VALUES(password_hash), role=VALUES(role);


<<<<<<< HEAD

=======
>>>>>>> a3a5eff19aa7b6ad8fc736530c5e1ca5b760889e
