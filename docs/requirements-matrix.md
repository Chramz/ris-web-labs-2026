# Матрица требований

Соответствие актуальному [ТЗ ЛР1](lab-01-requirements.md). ФТ-1–15 соответствуют порядку перечисления функциональных требований. К1–К3 — три обязательных сквозных критерия курса. Дополнительные строки задают проверяемые условия, а не утверждают повторное выполнение тестов.

| ФТ | Поля и сущности | API или компонент | Ожидаемый результат |
|---|---|---|---|
| 1. Вход | User.login, password_hash, role (FK), id | POST /api/auth/login | 200 и JWT; неверные данные — 401 |
| 2. Расписание администратора | Booking, User.role | GET /api/bookings | 200; все записи в сетке и списке |
| 3. Расписание тренера | Booking.assigneeUserId, User.id | GET /api/bookings | 200; только назначения вошедшего тренера |
| 4. Справочник | Room.id, Room.name | GET /api/bookings/rooms | 200; числовой hallId выбора, имя только для отображения |
| 5. Дата и час | bookingDate, bookingTime | POST /api/bookings | 400 при прошлой дате или невалидном часу |
| 6. Валидация | title, description, hallId | POST /api/bookings | 400 при пустом/коротком тексте или неизвестном зале |
| 7. Конфликт залов | Room.id, дата, час, status | POST /api/bookings | 409 для пересекающейся неотменённой брони |
| 8. Создать занятие | Booking.id, number, status, assigneeUserId | POST /api/bookings | **К1:** 201, New, номер/id, исполнитель null |
| 9. Назначить тренера | Booking.assigneeUserId, дата, час | PATCH /api/bookings/{id}/assignee | **К2:** 200, исполнитель сохранён, статус New; 409 при занятости |
| 10. Начать занятие | Booking.status, assigneeUserId | PATCH /api/bookings/{id}/status | **К3:** 200, InProgress; чужое назначение — 403 |
| 11. Завершить занятие | Booking.status | PATCH /api/bookings/{id}/status | 200, Closed при переходе из InProgress своим тренером |
| 12. Отменить | status, createdByUserId, assigneeUserId | PATCH /api/bookings/{id}/status | Cancelled; запись сохранена; слот освободился |
| 13. Фильтры | bookingDate, hallId, status, title, number | GET /api/bookings; TicketList.vue | отображается только подходящее под фильтры подмножество разрешённых записей |
| 14. Запрет доступа | User.role, assigneeUserId | защищённые GET/POST/PATCH | 401 без токена; 403 для запрещённой операции |
| 15. Справочник и сводка | Room, Booking.bookingDate, status | GET /api/bookings/rooms и /api/bookings; Rooms.vue | карточки залов; администратор видит нагрузку дня |

## Нефункциональные требования

| Требование ТЗ | Проверка |
|---|---|
| Сохранность | После перезапуска API GET /api/bookings/{id} возвращает ту же запись, id и number; строка остаётся в PostgreSQL |
| Серверные ограничения | Прямой запрос с неподходящей ролью — 403, пересечение — 409 |
| Пароли и секреты | В users хранится password_hash (varchar(256)); строка подключения и ключ JWT не должны находиться в Git |
| Состояния UI | Loading / empty / data / error; кнопка отправки блокируется до ответа |
| Коды и ошибки | Четыре допустимых статуса; клиенту не возвращается внутренний stack trace |

Для повторной проверки используйте [приёмочные сценарии](acceptance-check.md), [контракт API](api-contract.md) и `tests/api_smoke.py`. Методика: [ЛР2](https://martitrofan.github.io/ris-web-labs-2026/#/labs/02/method).
