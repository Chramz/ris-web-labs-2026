# Контракт API (актуальная версия)

Адрес: http://localhost:5000, JSON, JWT Bearer. Коды ролей Teacher (администратор), RoomAdmin (тренер). Swagger — /swagger.

| Метод | Путь | Тело запроса | Результат | Ошибки |
|---|---|---|---|---|
| POST | /api/auth/login | login, password | 200, token, id, name, role | 400, 401 |
| GET | /api/bookings | — | 200, массив или [] | 401 |
| GET | /api/bookings/{id} | — | 200 | 401, 403, 404 |
| GET | /api/bookings/rooms | — | 200, [{id,name}] | 401 |
| GET | /api/bookings/assignees | — | 200, [{id,name}] | 401, 403 |
| POST | /api/bookings | title, hallId, description, bookingDate, bookingTime | 201, объект + Location | 400, 401, 403, 409 |
| PATCH | /api/bookings/{id}/assignee | assigneeUserId | 200, объект | 400, 401, 403, 404, 409 |
| PATCH | /api/bookings/{id}/status | status | 200, объект | 400, 401, 403, 404, 409 |

При ошибке бизнес-правил возвращается {"message":"..."}; при автоматической валидации ASP.NET — ValidationProblemDetails. 500 — безопасный ProblemDetails, без трассировки в клиенте. DELETE отсутствует.

## POST /api/auth/login

Тело: `{"login":"Иванов Иван","password":"<учебный пароль>"}`. Поле login сопоставляется с уникальным users.login. Для совместимости с исходными клиентами также принимается прежнее имя JSON-поля name. Оно тоже сопоставляется именно с login, а не с отображаемым name. При пустом логине — 400, при неверном пароле или неизвестном логине — 401. JWT и формат ответа не изменились.

## POST /api/bookings

```json
{
  "title": "Волейбол — общая группа",
  "hallId": 1,
  "description": "Разминка и отработка техники подачи.",
  "bookingDate": "2027-01-15",
  "bookingTime": "10:00:00"
}
```

Дата в примере условная: выбирайте сегодняшнюю или будущую. Время строго 08:00–21:00 по целому часу, занятие занимает 60 минут. Поля title 5–80, description 10–500, hallId существующий положительный PK. id, number, status, создатель, исполнитель не принимаются от клиента.

Пример ответа (201):
```json
{
  "id": 17,
  "number": "B-0017",
  "title": "Волейбол — общая группа",
  "hallId": 1,
  "hallName": "Игровой зал №1",
  "description": "Разминка и отработка техники подачи.",
  "status": "New",
  "bookingDate": "2027-01-15",
  "bookingTime": "10:00:00",
  "createdByUserId": 1,
  "creatorName": "Иванов Иван",
  "assigneeUserId": null,
  "assigneeName": null
}
```

## Назначить

PATCH /api/bookings/17/assignee, тело `{"assigneeUserId":2}`. Только администратор, только статус New. Код 409 при занятом тренере. Статус остаётся New. Клиент передаёт поле отдельно.

## Изменить статус

PATCH /api/bookings/17/status, тело `{"status":"InProgress"}`. Назначенный тренер может New → InProgress → Closed, New/InProgress → Cancelled. Администратор может отменить собственную New. Неизвестный код — 400; конфликт процесса — 409; чужая назначенная запись — 403. Не назначенная запись не переводится в InProgress (409).

В списке администратора все брони; тренера — только его назначения. Номер и id одинаковы во всех ответах, в SQL и на экране.

## Границы API

В запросах списка не передаётся идентификатор тренера: сервер определяет пользователя и роль по JWT. Фильтрация в интерфейсе работает над уже разрешённым сервером набором записей. Схема и DTO согласованы: `hallId` — это `RoomId`, а не текстовое название; `assigneeUserId` может быть null в новой брони. Человекочитаемый `number` не используется вместо `id` в URL.
