# Livestock Management API

ASP.NET Core Web API для управления скотоводством и молочным производством.

## Описание

Этот проект представляет собой REST API для управления фермой крупного рогатого скота. API позволяет:

- Управлять данными животных (коровы, быки)
- Отслеживать здоровье и репродуктивный статус
- Управлять загонами и размещением животных
- Вести учет событий и истории животных
- Поиск и фильтрацию животных по различным критериям

## Технологии

- **ASP.NET Core 10.0** - веб-фреймворк
- **Entity Framework Core** - ORM для работы с базой данных
- **SQL Server** - система управления базами данных
- **Swagger/OpenAPI** - документация API

## Структура проекта

```
LivestockManagement.Api/
├── Controllers/          # Контроллеры API
├── Data/
│   ├── Entities/        # Модели данных (сущности EF)
│   └── ApplicationDbContext.cs  # Контекст базы данных
├── Models/              # DTO модели
└── Properties/
    └── launchSettings.json
```

## Основные сущности

- **Animal** - Животное (корова/бык)
- **Pen** - Загон
- **HealthStatus** - Статус здоровья
- **ReproductiveStatus** - Репродуктивный статус
- **Event** - События (осеменение, отел и т.д.)
- **User** - Пользователи системы

## API Endpoints

### Животные (Animals)
- `GET /api/animals` - Получить список животных с фильтрами
- `GET /api/animals/{id}` - Получить животное по ID
- `POST /api/animals` - Создать новое животное
- `PUT /api/animals/{id}` - Обновить животное
- `DELETE /api/animals/{id}` - Архивировать животное

## Запуск проекта

### Предварительные требования

1. **.NET 10.0 SDK** - [Скачать](https://dotnet.microsoft.com/download/dotnet/10.0)
2. **SQL Server** - LocalDB или полный SQL Server

### Установка и запуск

1. Клонируйте репозиторий:
```bash
git clone <repository-url>
cd DairyCompPro
```

2. Настройте строку подключения к базе данных в `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LivestockManagementDb;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

3. Запустите проект:
```bash
cd LivestockManagement.Api
dotnet restore
dotnet build
dotnet run
```

4. Откройте браузер и перейдите к:
   - **API**: https://localhost:5001
   - **Swagger документация**: https://localhost:5001/swagger

### Миграции базы данных

Для применения миграций Entity Framework:

```bash
dotnet ef database update
```

## Конфигурация

Файлы конфигурации:
- `appsettings.json` - Основные настройки
- `appsettings.Development.json` - Настройки для разработки

## Безопасность

⚠️ **Внимание**: В демонстрационных целях строка подключения к базе данных захардкожена. В продакшене используйте:
- User Secrets
- Azure Key Vault
- Переменные среды

## Разработка

Проект использует:
- **Entity Framework Core** для работы с данными
- **Code First** подход для создания схемы БД
- **Swagger** для автоматической генерации документации API
- **RESTful** принципы проектирования API

## Лицензия

Этот проект предназначен для демонстрационных целей.

## Контакты

Для вопросов и предложений обращайтесь к разработчику проекта.