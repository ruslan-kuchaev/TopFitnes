# Инструкция по развертыванию проекта ТопФит

## Запуск на новом компьютере

### 1. Клонирование репозитория
```bash
git clone <url-репозитория>
cd TopFitnes
```

### 2. Установка зависимостей
```bash
cd TopFitnes
dotnet restore
```

### 3. Создание базы данных
База данных создастся автоматически при первом запуске, но можно создать вручную:
```bash
dotnet ef database update
```

### 4. Запуск приложения
```bash
dotnet run
```

Приложение будет доступно по адресу: https://localhost:5001

### 5. Первый вход
- **Администратор**: admin@topfitnes.ru / admin123
- При первом запуске автоматически создаются:
  - Администратор
  - 3 клуба (Арбатская, Нагорная, Нагатинская)
  - 2 тренера
  - 3 типа абонементов (Light, Infinity, Smart)

## Что игнорируется в Git (.gitignore)

### Игнорируются:
- `bin/` и `obj/` - скомпилированные файлы (пересоздаются при сборке)
- `*.db`, `*.db-shm`, `*.db-wal` - файлы базы данных SQLite
- `wwwroot/uploads/*` - загруженные пользователями файлы (фото тренеров)

### НЕ игнорируются:
- Все файлы кода (.cs, .cshtml)
- Миграции (папка Migrations/)
- Конфигурационные файлы (appsettings.json)
- Статические файлы (CSS, JS, изображения в wwwroot)

## Миграции базы данных

### Текущие миграции:
1. InitialCreate - начальная структура БД
2. UpdateMemberships - обновление абонементов
3. AddReviews - добавление отзывов
4. AddMetroToClubs - добавление метро к клубам
5. UpdateClubsMetro - обновление данных клубов
6. AddTrialRequests - добавление заявок на пробное

### Если нужно "почистить" миграции:

**ВНИМАНИЕ**: Делай это только если нет продакшн базы данных!

```bash
# 1. Удалить базу данных
dotnet ef database drop -f

# 2. Удалить все миграции
rm -rf Migrations/

# 3. Создать одну новую миграцию
dotnet ef migrations add Initial

# 4. Применить миграцию
dotnet ef database update
```

## Структура проекта

```
TopFitnes/
├── Data/                    # DbContext и начальные данные
├── Models/                  # Модели данных
├── Pages/                   # Razor Pages
│   ├── Account/            # Авторизация
│   ├── Admin/              # Админ-панель
│   ├── Clubs/              # Клубы
│   ├── Trainers/           # Тренеры
│   └── Shared/             # Общие компоненты
├── Migrations/             # Миграции БД
├── wwwroot/                # Статические файлы
│   ├── css/               # Стили
│   ├── js/                # JavaScript
│   ├── lib/               # Библиотеки (Bootstrap, jQuery)
│   └── uploads/           # Загруженные файлы
└── appsettings.json       # Конфигурация
```

## Возможные проблемы и решения

### Ошибка: "Database does not exist"
```bash
dotnet ef database update
```

### Ошибка: "Port already in use"
Измени порт в `Properties/launchSettings.json` или останови другое приложение.

### Ошибка: "Cannot find dotnet-ef"
```bash
dotnet tool install --global dotnet-ef
```

### Загруженные фото тренеров не отображаются
Это нормально - файлы в `wwwroot/uploads/` не попадают в Git.
Загрузи фото заново через админ-панель.

## Обновление на продакшене

1. Сделай бэкап базы данных:
```bash
cp topfitnes.db topfitnes.db.backup
```

2. Получи изменения:
```bash
git pull
```

3. Примени миграции:
```bash
dotnet ef database update
```

4. Перезапусти приложение:
```bash
dotnet run
```

## Полезные команды

```bash
# Сборка проекта
dotnet build

# Запуск в режиме разработки
dotnet run

# Запуск в режиме продакшена
dotnet run --environment Production

# Создание новой миграции
dotnet ef migrations add <ИмяМиграции>

# Применение миграций
dotnet ef database update

# Откат последней миграции
dotnet ef database update <ПредыдущаяМиграция>

# Удаление базы данных
dotnet ef database drop -f

# Просмотр SQL миграции
dotnet ef migrations script
```

## Требования

- .NET 9.0 SDK
- SQLite (встроен в .NET)
- Браузер с поддержкой современных стандартов

## Контакты

При возникновении проблем обращайтесь к документации:
- ASP.NET Core: https://docs.microsoft.com/aspnet/core
- Entity Framework Core: https://docs.microsoft.com/ef/core
