# Модель данных (актуальная версия)

## Словарь

Ticket = Booking (бронь занятия); Site = Room (зал); User = сотрудник. API /api/bookings. Коды ролей Teacher (администратор) и RoomAdmin (тренер) не менялись ради сохранения исходной БД.

## ER-модель

```mermaid
erDiagram
    ROOM ||--o{ BOOKING : "относится к залу"
    USER ||--o{ BOOKING : "создаёт"
    USER o|--o{ BOOKING : "назначен тренером"
    ROOM {
        int id PK
        string name
    }
    USER {
        int id PK
        string name
        string role
        string PasswordHash
    }
    BOOKING {
        int id PK
        string number UK
        string title
        string description
        date booking_date
        time booking_time
        string status
        int room_id FK
        int created_by_user_id FK
        int assignee_user_id FK "nullable"
        timestamptz created_at
    }
```

Типы: Room.name varchar(100) unique; User.name varchar(100), role varchar(30), PasswordHash text; Booking.number varchar(20) unique; title varchar(80), description varchar(500); date, time without time zone; status varchar(20) с CHECK на New/InProgress/Closed/Cancelled; индексы status, room_id, created_at, booking_date + booking_time + room_id. Остальные поля соответствуют EF-модели. Пароль — только хэш ASP.NET Identity.

Один зал и создатель связаны со многими бронями. Исполнитель необязателен до отдельного назначения. Ключ FK в БД room_id, свойство C# RoomId, клиентский hallId (слой Vue также поддерживает siteId). Имена зала и тренера в API получаются JOIN/Include, не дублируются в Booking.

## Проверка 3НФ

Название зала и имя пользователя хранятся только в соответствующем справочнике; запись бронирования содержит внешние ключи. Поля бронирования зависят от ключа, а не от имени зала или тренера. Человекочитаемый number не заменяет PK id.

## Статусы

| Код | UI | Действие |
|---|---|---|
| New | Запланировано | Создание, назначение не меняет статус |
| InProgress | В процессе | Тренер начал |
| Closed | Завершено | Тренер закончил |
| Cancelled | Отменено | Тренер/администратор по правилам |

Интервалы 60 минут, полуоткрытые [начало, конец). Cancelled освобождает слот; Closed не удаляется. Конкурентный контроль в сервисе: транзакция с PostgreSQL advisory lock, затем проверка пересечения. Ручные SQL-записи в рабочую БД обходят правила, поэтому приложение является единственным писателем.

## Допустимые переходы

```mermaid
stateDiagram-v2
    [*] --> New
    New --> InProgress: назначенный тренер
    New --> Cancelled: назначенный тренер / создатель
    InProgress --> Closed: назначенный тренер
    InProgress --> Cancelled: назначенный тренер
    Closed --> [*]
    Cancelled --> [*]
```

Отдельное назначение или переназначение тренера не меняет состояние New. Терминальные статусы не удаляют запись; обратные переходы отклоняются. Неизвестный код даёт 400, нарушение прав — 403, недопустимый переход — 409. В информационной модели нет операции удаления брони.
