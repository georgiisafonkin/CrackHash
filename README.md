# CrackHash
Распределённая система перебора (brute-force) для подбора строки по заданному MD5-хэшу

## Описание

CrackHash - это распределённая система для подбора строк по MD5-хэшам, состоящая из двух типов сервисов:
- **Manager** - принимает запросы от клиентов, распределяет задачи между воркерами и агрегирует результаты
- **Worker** - выполняет перебор строк в своём диапазоне и ищет совпадения MD5-хэшей

## Архитектура

Система построена на Clean Architecture с разделением на слои:
- **Domain** - доменные сущности и интерфейсы репозиториев
- **Application** - бизнес-логика и DTO
- **Infrastructure** - реализация репозиториев и HTTP-клиентов
- **API** - REST API контроллеры

## Запуск системы

### Требования
- Docker и Docker Compose

### Запуск
```bash
docker-compose up --build
```

Система запустит:
- 1 Manager на порту 5000
- 3 Worker (worker1, worker2, worker3)

## Использование API

### 1. Создание запроса на подбор

**POST** `/api/hash/crack`

```bash
curl -X POST http://localhost:5000/api/hash/crack \
  -H "Content-Type: application/json" \
  -d '{
    "hash": "e2fc714c4727ee9395f324cd2e7f331f",
    "maxLength": 4
  }'
```

**Ответ:**
```json
{
  "requestId": "730a04e6-4de9-41f9-9d5b-53b88b17afac"
}
```

### 2. Получение статуса запроса

**GET** `/api/hash/status?requestId={id}`

```bash
curl http://localhost:5000/api/hash/status?requestId=730a04e6-4de9-41f9-9d5b-53b88b17afac
```

**Ответ (выполняется):**
```json
{
  "status": "IN_PROGRESS",
  "data": null
}
```

**Ответ (найдено):**
```json
{
  "status": "READY",
  "data": ["abcd"]
}
```

**Ответ (ошибка/таймаут):**
```json
{
  "status": "ERROR",
  "data": null
}
```

## Пример использования

1. Запустите систему:
   ```bash
   docker-compose up --build
   ```

2. Создайте запрос на подбор (например, для хэша строки "test"):
   ```bash
   curl -X POST http://localhost:5000/api/hash/crack \
     -H "Content-Type: application/json" \
     -d '{
       "hash": "098f6bcd4621d373cade4e832627b4f6",
       "maxLength": 4
     }'
   ```

3. Получите requestId из ответа и проверяйте статус:
   ```bash
   curl http://localhost:5000/api/hash/status?requestId=YOUR_REQUEST_ID
   ```

4. Когда статус станет "READY", в поле "data" будут найденные строки.

## Алфавит перебора

По умолчанию используется алфавит: `abcdefghijklmnopqrstuvwxyz0123456789`

## Технические детали

- **Язык**: C# (.NET 8)
- **Архитектура**: Clean Architecture
- **Взаимодействие**: HTTP/JSON
- **Хранение состояния**: In-memory (потокобезопасные коллекции)
- **Таймаут запроса**: 30 минут
- **Количество воркеров**: 3 (настраивается в docker-compose.yml)

## Структура проекта

```
CrackHash/
├── src/
│   ├── Manager/
│   │   ├── Manager.Domain/
│   │   ├── Manager.Application/
│   │   ├── Manager.Infrastructure/
│   │   └── Manager.API/
│   └── Worker/
│       ├── Worker.Domain/
│       ├── Worker.Application/
│       ├── Worker.Infrastructure/
│       └── Worker.API/
├── docker-compose.yml
└── README.md
```
