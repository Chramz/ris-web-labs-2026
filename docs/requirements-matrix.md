# Матрица требований

| Критерий | Поля/сущность | API | Ожидание |
|---|---|---|---|
| 1. Создать занятие | Booking, title, hallId, description, bookingDate, bookingTime | POST /api/bookings | 201, New, номер/id |
| 2. Назначить тренера | Booking.assigneeUserId | PATCH /api/bookings/{id}/assignee | 200, исполнитель сохранён, статус New |
| 3. Начать занятие | Booking.status, assigneeUserId | PATCH /api/bookings/{id}/status | 200, InProgress |
| Проверка зала | Room.id, дата/час | POST /api/bookings | 409 при пересечении |
| Проверка тренера | User.id, дата/час | PATCH /assignee | 409 при пересечении |
| Запрет доступа | User.role, assigneeUserId | POST/PATCH/GET | 401/403 |
| Завершить/отменить | status | PATCH /status | Closed/Cancelled |
| Сохранить после рестарта | все таблицы | GET /api/bookings/{id} | тот же id и номер |
