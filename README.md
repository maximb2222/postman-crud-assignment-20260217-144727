# Postman CRUD Assignment

Репозиторий для задания по Postman (CRUD + проверки).

## Состав

- `src/PostmanCrudAssignment.Api` - API для тестирования
- `postman/Book-CRUD.postman_collection.json` - коллекция (5 запросов)
- `postman/Book-CRUD-Local.postman_environment.json` - окружение (`userId`, `bookId`, `bookTitle`)

## Что закрыто по условиям

- 5 запросов CRUD созданы.
- `baseUrl` задан на уровне коллекции.
- В `POST` есть Pre-request Script для случайного названия книги.
- В каждом запросе есть проверка времени ответа.
- Переменные сохраняются и переиспользуются (`bookId`, `bookTitle`, `userId`).
- В каждом запросе есть минимум 2 проверки.

## Запуск API

```bash
dotnet restore
dotnet run --project src/PostmanCrudAssignment.Api --urls http://127.0.0.1:5180
```

## Запуск коллекции в Postman

1. Импортируй коллекцию и окружение из папки `postman/`.
2. Выбери окружение `Book CRUD Local`.
3. Запусти всю коллекцию через Collection Runner.
