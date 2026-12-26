# Исправления замечаний преподавателя

Дата доработки: 26.12.2026. Состояние замечаний взято из [Issues репозитория](https://github.com/Chramz/ris-web-labs-2026/issues). Исправления не переписывают первоначальные миграции и коммиты лабораторных работ. Решение о закрытии замечаний остаётся за преподавателем.

| Issue | Изменение | Файлы |
|---|---|---|
| [#1](https://github.com/Chramz/ris-web-labs-2026/issues/1) | Статус темы «утверждено 24.12.2026» указан одинаково, дата подтверждена студентом | project-proposal.md, lab-01-requirements.md |
| [#5](https://github.com/Chramz/ris-web-labs-2026/issues/5) | Пример конфигурации с плейсхолдерами, реальные секреты вне Git | backend/appsettings.Development.json.example |
| [#6](https://github.com/Chramz/ris-web-labs-2026/issues/6) | Роли и статусы — отдельные справочники. users.role и bookings.status являются FK на естественные PK code. Русские наименования хранятся отдельно | db/schema.sql, db/seed.sql, AppDbContext, миграция NormalizeReferencesAndLogin |
| [#7](https://github.com/Chramz/ris-web-labs-2026/issues/7) | Уникальный login и непустые учебные хэши в SQL seed. Backend ищет сотрудника по login; прежний JSON-параметр name совместим | db/schema.sql, db/seed.sql, User, LoginRequest, AuthController, frontend |
| [#9](https://github.com/Chramz/ris-web-labs-2026/issues/9) | Колонка password_hash в snake_case имеет varchar(256), данные существующих хэшей сохранены при переименовании | db/schema.sql, AppDbContext, миграция NormalizeReferencesAndLogin |

Замечания #2 (каркас Vue), #3 (русские статусы UI) и #4 (Postman) ранее закрыты. Их реализации сохранены.

## Проверки после исправления

На отдельном экземпляре PostgreSQL 18.6, .NET SDK 8.0.428, Node.js 24:
- сборки Backend (0 ошибок, 0 предупреждений) и Frontend — успешно; mock-тест — успешно;
- чистая БД: все четыре миграции применены;
- обновление БД с предыдущей миграции SportComplexSchedule: сохранены ID, номер, статус и назначенный тренер старой записи; все четыре хэша до и после побайтово совпадают;
- в новой схеме password_hash — character varying(256), roles — 2 записи, booking_statuses — 4 записи;
- недопустимые коды ролей и статусов отклонены FK с SQLSTATE 23503; дублирующийся логин — SQLSTATE 23505;
- отдельная SQL-БД: schema.sql, seed.sql, queries.sql выполнены, логины и хэши присутствуют; реальный Backend подтвердил вход администратора и тренера с хэшами из SQL seed;
- существующий tests/api_smoke.py прошёл (37 строк PASS, включая конкурентную бронь); вход с обоими JSON-полями login и старым name — 200.

## Как обновить существующую рабочую БД

1. Остановить Backend и сделать резервную копию своей БД через pgAdmin.
2. В папке backend выполнить `dotnet ef database update` с уже настроенной строкой подключения. Создавать новую базу или вручную выполнять schema.sql не нужно.
3. Запустить `dotnet run --launch-profile http`, затем Frontend. Старые учебные логины и пароли не меняются.
4. Для проверки в pgAdmin можно выполнить:

```sql
SELECT * FROM roles ORDER BY code;
SELECT * FROM booking_statuses ORDER BY code;
SELECT id, login, name, role, length(password_hash) AS hash_length FROM users ORDER BY id;
SELECT column_name, data_type, character_maximum_length
FROM information_schema.columns
WHERE table_name = 'users' AND column_name = 'password_hash';
```

Отдельные SQL-скрипты ЛР9 разворачивают учебную БД с нуля и не запускаются поверх рабочей EF-БД. Миграция переносит прежние имена в логины, поэтому существующие имена должны быть уникальны; при дублировании миграция откатится. Данные не удалять, а предварительно устранить неоднозначность на резервной копии.
