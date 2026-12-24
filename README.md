# Информационная система бронирования спортивного зала

**Студент:** Закиров Рамзиль Ангамович  
**Группа:** ТРИС-2-23  
**Курс:** РИС, семестр 1, 2026/2027

## Описание проекта

Информационная система предназначена для создания и обработки бронирований спортивного зала. Система поддерживает регистрацию пользователей, разграничение прав доступа, назначение исполнителей и изменение статусов бронирований.

## Технологический стек

| Компонент | Технология |
|---|---|
| Frontend | Vue 3, Vite |
| Backend | ASP.NET Core Web API, .NET 8 |
| ORM | Entity Framework Core |
| База данных | PostgreSQL |
| Авторизация | JWT |
| Стилизация | CSS |

## Структура проекта

```text
ris-web-labs-2026/
├── frontend/
│   ├── .env.example
│   └── src/
├── backend/
│   ├── Controllers/
│   ├── Data/
│   ├── Dtos/
│   ├── Migrations/
│   ├── Models/
│   ├── Services/
│   └── Program.cs
├── db/
│   ├── schema.sql
│   ├── seed.sql
│   └── queries.sql
└── docs/
    ├── acceptance-check.md
    ├── known-defects.md
    ├── role-matrix.md
    └── reports/
        ├── lab-11.md
        └── lab-12.md
```

## Требования

- .NET SDK 8;
- Node.js и npm;
- PostgreSQL;
- Git.

## Настройка базы данных

Создайте базу данных PostgreSQL:

```sql
CREATE DATABASE course_bookings_ef;
```

Настройте строку подключения через User Secrets в папке backend:

```bash
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_bookings_ef;Username=postgres;Password=YOUR_PASSWORD"
```

Вместо `YOUR_PASSWORD` укажите пароль PostgreSQL.

Примените миграции:

```bash
cd backend
dotnet ef database update
```

## Настройка frontend

В папке frontend создайте файл `.env` на основе `.env.example`.

Параметры:

```env
VITE_API_BASE_URL=http://localhost:5000
VITE_USE_MOCK=false
```

## Запуск backend

```bash
cd backend
dotnet run
```

API: http://localhost:5000

Swagger: http://localhost:5000/swagger

## Запуск frontend

Во втором терминале:

```bash
cd frontend
npm install
npm run dev
```

Frontend: http://localhost:5173

## Учебные пользователи

| Пользователь | Роль | Пароль |
|---|---|---|
| Иванов Иван | Teacher | TeacherLab11!2026 |
| Петров Пётр | RoomAdmin | RoomAdminLab11!2026 |

Пароли предназначены только для локального учебного запуска. В рабочей среде необходимо использовать собственные секреты.

## Основной сценарий работы

1. Преподаватель входит в систему.
2. Создаёт бронирование спортивного зала.
3. Назначает администратора зала исполнителем.
4. Администратор входит под своей учётной записью.
5. Исполнитель изменяет статус назначенного ему бронирования.
6. Данные сохраняются в PostgreSQL.

## Документация

- `docs/role-matrix.md` — матрица ролей.
- `docs/acceptance-check.md` — приёмочный лист.
- `docs/known-defects.md` — известные ограничения.
- `docs/reports/` — отчёты по лабораторным работам.

## Безопасность

Файлы `.env`, `appsettings.*.json` с секретами, `bin`, `obj`, `node_modules` и дампы базы данных не должны попадать в Git.

## Инструкция

#1. Первое окно — Backend:

cd /d C:\Users\New\Desktop\study\РИС\ris-web-labs-2026\backend
dotnet run


#2.Второе окно — Frontend:

cd /d C:\Users\New\Desktop\study\РИС\ris-web-labs-2026\frontend
npm run dev


#3.Открыть в браузере:

http://localhost:5173


#4.Демонстрация базы данных

Открыть pgAdmin 4.

SELECT id, number, title, status, assignee_user_id
FROM bookings
ORDER BY id DESC;
