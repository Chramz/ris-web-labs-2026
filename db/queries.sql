
-- Лабораторная работа 9
-- Примеры SQL-запросов

-- 1. Фильтрация и сортировка:
-- Получение новых бронирований, начиная с самых поздних дат.
SELECT number, title, status, booking_date
FROM bookings
WHERE status = 'New'
ORDER BY booking_date DESC;

-- 2. JOIN:
-- Получение бронирований вместе с названиями залов
-- и именами создавших их пользователей.
SELECT
    b.number,
    b.title,
    r.name AS room_name,
    u.name AS creator_name,
    b.status
FROM bookings AS b
JOIN rooms AS r
    ON r.id = b.room_id
JOIN users AS u
    ON u.id = b.created_by_user_id
ORDER BY b.booking_date DESC;

-- 3. GROUP BY:
-- Подсчёт количества бронирований по каждому статусу.
SELECT
    status,
    COUNT(*) AS booking_count
FROM bookings
GROUP BY status
ORDER BY status;

-- 4. GROUP BY:
-- Подсчёт количества бронирований в каждом спортивном зале.
SELECT
    r.name AS room_name,
    COUNT(b.id) AS booking_count
FROM rooms AS r
LEFT JOIN bookings AS b
    ON b.room_id = r.id
GROUP BY r.id, r.name
ORDER BY r.name;
