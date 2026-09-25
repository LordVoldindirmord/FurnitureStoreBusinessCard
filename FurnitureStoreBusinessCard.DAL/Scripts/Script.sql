-- #0
-- ============================================
-- 1. Пользователи и авторизация
-- ============================================
CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    email VARCHAR(255) NOT NULL UNIQUE,                       -- Электронная почта (уникальная, используется для входа)
    password_hash VARCHAR(255) NOT NULL,                      -- Хеш пароля (никогда не храним пароли в открытом виде)
    created_at TIMESTAMP NOT NULL DEFAULT NOW(),              -- Дата и время создания аккаунта
    is_active BOOLEAN NOT NULL DEFAULT TRUE,                  -- Флаг активности (true = активен, false = заблокирован)
    is_email_confirmed BOOLEAN NOT NULL DEFAULT FALSE,        -- Подтверждена ли почта (true = подтверждена)
    email_confirmed_at TIMESTAMP,                             -- Дата и время подтверждения почты (NULL если не подтверждена)
    user_role VARCHAR(50) NOT NULL DEFAULT 'user' CHECK (user_role IN ('admin', 'manager', 'user')) -- Роль пользователя
);

-- Ускоряет поиск пользователя по email при входе в систему
CREATE INDEX idx_users_email ON users(email);

-- ============================================
-- 2. Токены (подтверждение email и сброс пароля)
-- ============================================
CREATE TABLE user_tokens (
    id SERIAL PRIMARY KEY,
    user_id INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE, -- Внешний ключ на пользователя (каскадное удаление)
    token VARCHAR(128) NOT NULL UNIQUE,                       -- Сам токен (уникальная строка, передаётся в ссылке)
    token_type VARCHAR(20) NOT NULL CHECK (token_type IN ('email_confirm', 'password_reset')), -- Тип токена
    expires_at TIMESTAMP NOT NULL,                            -- Срок действия токена
    is_used BOOLEAN NOT NULL DEFAULT FALSE,                   -- Был ли токен уже использован
    created_at TIMESTAMP NOT NULL DEFAULT NOW()               -- Дата и время создания токена
);

-- Ускоряет поиск токена, когда пользователь переходит по ссылке из письма
CREATE INDEX idx_user_tokens_token ON user_tokens(token);

-- Ускоряет получение всех токенов конкретного пользователя
CREATE INDEX idx_user_tokens_user ON user_tokens(user_id);

-- ============================================
-- 3. Категории (группировка проектов в портфолио)
-- ============================================
CREATE TABLE categories (
    id SERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL,                               -- Название категории (например: "Кухни", "Шкафы-купе")
    display_order INTEGER NOT NULL DEFAULT 0                  -- Порядок отображения категорий (чем меньше число, тем выше в списке)
);

-- ============================================
-- 4. Проекты (карточки работ в портфолио)
-- ============================================
CREATE TABLE projects (
    id SERIAL PRIMARY KEY,
    category_id INTEGER NOT NULL REFERENCES categories(id) ON DELETE CASCADE, -- Внешний ключ на категорию (каскадное удаление)
    title VARCHAR(255) NOT NULL,                              -- Название проекта (1-2 слова)
    short_description VARCHAR(255),                           -- Краткое описание для карточки (3-4 слова)
    main_image VARCHAR(500) NOT NULL,                         -- Путь к главной картинке на карточке
    full_description TEXT,                                    -- Полное описание (видно при клике на карточку)
    display_order INTEGER NOT NULL DEFAULT 0,                 -- Порядок отображения проектов внутри категории (чем меньше число, тем выше)
    created_at TIMESTAMP NOT NULL DEFAULT NOW()               -- Дата и время создания проекта
);

-- Ускоряет получение всех проектов внутри конкретной категории с сортировкой по порядку
CREATE INDEX idx_projects_category ON projects(category_id, display_order);

-- ============================================
-- 5. Фотографии проектов (галерея)
-- ============================================
CREATE TABLE project_images (
    id SERIAL PRIMARY KEY,
    project_id INTEGER NOT NULL REFERENCES projects(id) ON DELETE CASCADE, -- Внешний ключ на проект (каскадное удаление)
    image_path VARCHAR(500) NOT NULL,                         -- Путь к фотографии в галерее
    display_order INTEGER NOT NULL DEFAULT 0                  -- Порядок отображения фотографий внутри проекта (чем меньше число, тем раньше в галерее)
);

-- Ускоряет получение всех фотографий конкретного проекта с сортировкой по порядку
CREATE INDEX idx_images_project ON project_images(project_id, display_order);



-- #1 Починки
-- Unique уже создает индекс для email, поэтому второй индекс не понадобится
DROP INDEX IF EXISTS idx_users_email;

-- Удаляем дублирующийся индекс на token (уникальный индекс от UNIQUE уже существует)
DROP INDEX IF EXISTS idx_user_tokens_token;



-- #2 Добавление возможности оставлять заявку на консультацию
-- ============================================
-- 6. Заявки на консультацию
-- ============================================
CREATE TABLE consultation_requests (
    id SERIAL PRIMARY KEY,
    client_name VARCHAR(255) NOT NULL,                        -- Имя клиента
    phone VARCHAR(20) NOT NULL,                               -- Телефон для связи
    email VARCHAR(255),                                       -- Email (необязательное поле)
    message TEXT,                                             -- Сообщение/комментарий от клиента
    is_processed BOOLEAN NOT NULL DEFAULT FALSE,              -- Статус заявки (false = не обработана, true = обработана)
    created_at TIMESTAMP NOT NULL DEFAULT NOW(),              -- Дата создания заявки
    processed_at TIMESTAMP,                                   -- Дата обработки заявки
    processed_by INTEGER REFERENCES users(id) ON DELETE SET NULL -- Кто обработал заявку (менеджер)
);

-- Ускоряет фильтрацию по статусу и дате создания
CREATE INDEX idx_consultation_status ON consultation_requests(is_processed, created_at);