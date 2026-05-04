# Recipes API

Backend-застосунок для управління рецептами на **ASP.NET Core + EF Core + PostgreSQL**.

## Функціонал

- CRUD для `Recipe`
- Фільтрація списку:
  - `name` (частковий пошук, case-insensitive; символи `%`, `_`, `\` у запиті екрануються)
  - `status` (точне співпадіння)
- Валідація:
  - `name` — обов’язкове
  - `batchSize` — `> 0`
  - `loss` — `0..100`
  - `status` — тільки `Draft | Approved | Archived`
- Багатошарова архітектура:
  - `Controllers`
  - `Services`
  - `Repositories`
  - `Database`
  - `DTOs`
  - `Validators`
- **Generic Repository** — базовий CRUD у `GenericRepository<TEntity, TKey>`; для `Recipe` додатково `GetFilteredAsync` та `GetByIdReadOnlyAsync` (читання без EF tracking).
- **Глобальна обробка помилок** — `IExceptionHandler` (`Infrastructure/GlobalExceptionHandler`): логування повного винятка на сервері, клієнту — `ProblemDetails` без деталей реалізації + `traceId`.

## Технології

- .NET / ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- FluentValidation

## Структура проєкту

- `Controllers/` — API endpoints
- `Services/` — бізнес-логіка + мапінг DTO/Entity
- `Repositories/` — доступ до БД (`GenericRepository`, `RecipeRepository`)
- `Models/` — entity моделі
- `DTOs/` — request/response контракти
- `Validators/` — FluentValidation правила
- `Database/` — `AppDbContext` та конфігурація БД
- `Migrations/` — міграції EF Core
- `Infrastructure/` — глобальний обробник винятків (`GlobalExceptionHandler`)
- `RecipesApi.http` — приклади HTTP-запитів для перевірки API

## Запуск локально

```bash
dotnet restore
dotnet ef database update
dotnet run
```

Рядок підключення до БД — у `appsettings.json` (для секретів краще використовувати [User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) або змінні середовища).
