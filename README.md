#  WarehouseApp - Приложение для работы с базой товаров склада

Консольное приложение для управления товарами склада, реализованное согласно принципам "Чистой архитектуры" (Clean Architecture) и "Разделения обязанностей комнад и запросов" (CQRS). Поддерживает учёт поступлений, отгрузок, утилизации, поиск и фильтрацию данных. Хранение реализовано через JSON-сериализацию.

## Архитектура
Проект следует правилам [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html):
- **Domain** - бизнес-правила, сущности, объекты-значения, порты репозиториев;
- **Application** - сценарии использования (Commands/Queries), обработчики, DTO, валидация;
- **Infrastructure** - адаптеры хранения (JSON-файлы), сериализация, реализация портов;
- **Presentation** - консольный UI, валидация ввода, точка композиции (DI Host).

Зависимости направлены строго внутрь: `Presentation -> Infrastructure -> Application -> Domain`.

## Стек технологий
| Компонент | Технология |
|-----------|------------|
| Платформа | .NET 9 / C# 13 |
| Архитектура | Clean Architecture, CQRS, DDD (Rich Domain Model) |
| Медиация | MediatR |
| Валидация | FluentValidation |
| Сериализация | System.Text.Json |
| Тесты | NUnit, Moq, FluentAssertions |
| DI | Microsoft.Extensions.Hosting |

## Быстрый старт
### Требования
- [.NET 9 SDK](https://dotnet.microsoft.com/download);
- Любая IDE с поддержкой C# (VS 2022, Rider, VS Code).

### Установка и запуск
```bash
git clone https://github.com/Dronian/Warehouse-App.git

cd WarehouseApp

dotnet restore

dotnet build Warehouse.sln -c Debug

dotnet run --project src/Warehouse.Presentation/Warehouse.Presentation.csproj

# Лучше запустить в отдельном терминале
dotnet test Warehouse.sln -c Debug

# Команды на случай экстренной ситуации (полная пересборка)
dotnet clean Warehouse.sln
dotnet restore Warehouse.sln
dotnet build Warehouse.sln -c Release
```
