# Точка спорта — информационная система бронирования спортивных залов

**Студент:** Закиров Рамзиль Ангамович  
**Группа:** ТРИС-2-23  
**Курс:** РИС, семестр 1, 2026/2027

## Назначение

«Точка спорта» — учебный прототип внутренней системы вымышленного спортивного комплекса. Он решает проблему разрозненных таблиц и переписок: администратор планирует занятия, бронирует конкретный зал и назначает тренера; тренер видит собственные назначения и отмечает проведение. Общая сетка помогает не допускать пересечений по времени.

Это развитие исходного проекта бронирования залов после ЛР13, а не новая лабораторная работа. Статус уточнённой темы: утверждено 25.11.2026 (по сообщению студента). Исходная версия: коммит `5f31811334c72fb017f871e984557205ce4fe04a`. Исторические отчёты лабораторных работ сохранены.

Исправления замечаний преподавателя и результаты проверки: [docs/issues-resolution.md](docs/issues-resolution.md).

## Возможности

- Два рабочих кабинета: администратор и тренер.
- Расписание по датам, сетка залов и список с поиском и фильтрами.
- Четыре спортивных зала с уникальными идентификаторами.
- Бронирование часовых слотов 08:00–22:00; защита от пересечения залов и тренеров.
- Раздельные операции создания, назначения и смены статуса.
- Карточка занятия, отмена без удаления, сохранение в PostgreSQL.
- JWT, серверное разграничение ролей, хэширование паролей.
- Mock-режим для демонстрации интерфейса без API и базы данных (данные в памяти).

## Стек и структура

Vue 3 / Vite 8 / JavaScript / CSS, ASP.NET Core Web API (.NET 8), EF Core 8, PostgreSQL, JWT.

```text
frontend/           Vue: компоненты, страницы, маршруты, API-слой, mock
backend/            ASP.NET Core: Controllers, Dtos, Services, Models, Data, Migrations
db/                 учебные SQL-скрипты ЛР9
docs/               требования, модель, API, роли, приёмка, исходные отчёты
tests/              интеграционный тест настоящего API
```

## Запуск полноценной системы (Windows / PowerShell)

Требования: .NET SDK 8, PostgreSQL, Node.js 22.18+ (ветка 22) или 24.12+, npm.

**1. База данных.** Запустите PostgreSQL. В pgAdmin или psql создайте новую БД:

```sql
CREATE DATABASE course_bookings_ef;
```

Если такая база уже есть и содержит данные прежней версии, **не удаляйте её**. Сделайте резервную копию перед миграцией. Миграция SportComplexSchedule добавляет залы и тренеров. Следующая NormalizeReferencesAndLogin добавляет справочники roles и booking_statuses, уникальный login и внешний ключ к каждому справочнику; существующие хэши переименовываются в password_hash (varchar(256)), а прежние имена становятся логинами. Бронирования и пароли не удаляются. Если имена существующих пользователей дублируются, устраните неоднозначность на резервной копии перед миграцией.

**2. Настройка API.** Пример всех параметров — [backend/appsettings.Development.json.example](backend/appsettings.Development.json.example). Файл содержит только плейсхолдеры; реальные значения устанавливайте через User Secrets, не копируйте секреты в отслеживаемый JSON. Откройте терминал в корне проекта:

```powershell
cd backend
dotnet restore
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_bookings_ef;Username=postgres;Password=YOUR_PASSWORD"
dotnet user-secrets set "Jwt:Issuer" "SportPoint"
dotnet user-secrets set "Jwt:Audience" "SportPointFrontend"
$key = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
dotnet user-secrets set "Jwt:Key" "$key"
dotnet user-secrets set "SeedUsers:TeacherPassword" "TeacherLab11!2026"
dotnet user-secrets set "SeedUsers:RoomAdminPassword" "RoomAdminLab11!2026"
dotnet user-secrets set "SeedUsers:DemoBookings" "true"
dotnet ef database update
dotnet run --launch-profile http
```

Если dotnet-ef уже установлен, проверьте `dotnet ef --version`; для совместимости используйте 8.x. Вместо YOUR_PASSWORD введите локальный пароль PostgreSQL. Команда генерации ключа работает в PowerShell 7; в Windows PowerShell 5.1 можно создать ключ так:
```powershell
$bytes = New-Object byte[] 32
$rng = [Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$key = [Convert]::ToBase64String($bytes)
$rng.Dispose()
dotnet user-secrets set "Jwt:Key" "$key"
```

API: http://localhost:5000 · Swagger: http://localhost:5000/swagger · Проверка: http://localhost:5000/health

Демонстрационные занятия создаются только в пустой таблице и только при `SeedUsers:DemoBookings=true`. Если нужны чистые данные: выставьте false **до первого запуска**. Уже заданные хэши паролей не перезаписываются. Для ранее настроенной БД используйте существующие пароли первых двух пользователей.

**3. Клиент.** Во втором терминале, из корня:

```powershell
cd frontend
Copy-Item .env.example .env
npm ci
npm run dev
```

В `.env` должно быть:
```env
VITE_API_BASE_URL=http://localhost:5000
VITE_USE_MOCK=false
```
Откройте **http://localhost:5173**. Для production-сборки интерфейса: `npm run build`.

### Учебные аккаунты

| Имя пользователя | Роль в интерфейсе | Код роли API/БД | Пароль при новой настройке |
|---|---|---|---|
| Иванов Иван | Администратор | Teacher | TeacherLab11!2026 |
| Петров Пётр | Тренер | RoomAdmin | RoomAdminLab11!2026 |
| Смирнова Анна | Тренер | RoomAdmin | RoomAdminLab11!2026 |
| Соколов Максим | Тренер | RoomAdmin | RoomAdminLab11!2026 |

Пароли — исключительно для учебного запуска. Идентификаторы ролей Teacher/RoomAdmin сохранены от первоначального проекта, но бизнес-роли в обновлённом UI — администратор/тренер. Регистрация через сайт не предусмотрена: аккаунты сотрудников создаются при учебном заполнении справочника.

## Быстрый визуальный демо-режим без PostgreSQL и .NET

В папке frontend:
```powershell
Copy-Item .env.example .env
(Get-Content .env) -replace 'VITE_USE_MOCK=false','VITE_USE_MOCK=true' | Set-Content .env
npm ci
npm run dev
```
Откройте http://localhost:5173, выберите демо-аккаунт и войдите. После выхода из аккаунта записи остаются в памяти в рамках открытой вкладки, после F5 — восстанавливается начальный набор. Mock **не** заменяет полноценную проверку безопасности и сохранности. Для сдачи ЛР12/13 верните false и запустите API.

## Сценарий защиты (до 7 минут)

1. Администратор входит, открывает расписание и выбирает свободную ячейку.
2. Заполняет название, зал, дату, время и описание. POST возвращает 201, номер, id, `New`, пустого исполнителя.
3. Открывает карточку. Отдельным действием назначает Петрова Петра (PATCH /assignee).
4. Выходит и входит тренером. Выбирает дату первоначальной записи, начинает занятие (PATCH /status, InProgress).
5. Завершает занятие (Closed). Проверяет, что чужой тренер получает 403, гость — 401.
6. Показывает тот же id в Network, UI и PostgreSQL. После рестарта API данные остаются.
7. Демонстрирует отказ 409 при повторной брони зала или конфликте тренера.

```sql
SELECT id, number, title, booking_date, booking_time, status, assignee_user_id
FROM bookings WHERE id = 17; -- подставить ID созданной записи
```

## Проверки и документация

- [История всех лабораторных работ и исходные коммиты](docs/lab-history.md).

- `python tests/api_smoke.py` — интеграционные проверки API (создаёт учебные записи; запускать только на тестовой БД).
- [Актуальные требования](docs/lab-01-requirements.md), [заявка](docs/project-proposal.md).
- [Архитектура](docs/architecture.md), [модель](docs/data-model.md), [контракт](docs/api-contract.md), [материал для защиты](docs/kursovaya-zapiska.md).
- [Матрица ролей](docs/role-matrix.md), [матрица требований](docs/requirements-matrix.md).
- [Приёмка](docs/acceptance-check.md), [проверка предзащиты](docs/predefense-check.md), [известные ограничения](docs/known-defects.md).
- [Что изменилось и соответствие лабораторным](docs/post-lab-upgrade.md).
- [Коллекция Postman](docs/api-collection/bookings.postman_collection.json).
- `docs/reports/` — сохранённые исторические отчёты исходного проекта.
- SQL ЛР9: `db/schema.sql`, `db/seed.sql`, `db/queries.sql`. Выполнять на **отдельной** учебной базе (не совмещать с EF migrations).

## Ограничения

Учебное локальное приложение. Фиксированные 60-минутные слоты; без онлайн-платежей, массовых повторов, внешних уведомлений и самостоятельной регистрации. Дата определяется по локальному времени сервера комплекса; рекомендуется одинаковый часовой пояс клиента и сервера. Для промышленной эксплуатации нужны HTTPS, управление пользователями, резервные копии, аудит и безопасные настройки развёртывания. Секреты, `.env`, файлы сборки и дампы в Git не включаются.
