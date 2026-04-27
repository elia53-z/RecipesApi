# Recipes API

Backend-застосунок для управління рецептами на **ASP.NET Core + EF Core + PostgreSQL**.

## Функціонал

- CRUD для `Recipe`
- Фільтрація списку:
  - `name` (частковий пошук, case-insensitive)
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

## Технології

- .NET / ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- FluentValidation

## Структура проєкту

- `Controllers/` — API endpoints
- `Services/` — бізнес-логіка + мапінг DTO/Entity
- `Repositories/` — доступ до БД
- `Models/` — entity моделі
- `DTOs/` — request/response контракти
- `Validators/` — FluentValidation правила
- `Database/` — `AppDbContext` та конфігурація БД
- `Migrations/` — міграції EF Core

## Запуск локально

dotnet restore
dotnet ef database update
dotnet run