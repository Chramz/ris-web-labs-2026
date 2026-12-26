-- ЛР9. Фильтр и сортировка.
SELECT number,title,status,booking_date,booking_time FROM bookings
WHERE status='New' ORDER BY booking_date,booking_time;

-- JOIN: название зала, создатель и назначенный тренер.
SELECT b.id,b.number,b.title,b.booking_date,b.booking_time,r.name AS room_name,
       u.name AS coordinator_name,c.name AS coach_name,b.status,bs.name AS status_name
FROM bookings b
JOIN rooms r ON r.id=b.room_id JOIN users u ON u.id=b.created_by_user_id
LEFT JOIN users c ON c.id=b.assignee_user_id
JOIN booking_statuses bs ON bs.code=b.status
ORDER BY b.booking_date,b.booking_time;

-- GROUP BY: все четыре статуса представлены в seed.
SELECT bs.code AS status, bs.name AS status_name, COUNT(b.id) AS booking_count
FROM booking_statuses bs LEFT JOIN bookings b ON b.status=bs.code
GROUP BY bs.code,bs.name ORDER BY bs.code;

-- Загрузка залов на день (число непересекающихся неотменённых слотов, 14 часов).
SELECT r.id,r.name,COUNT(b.id) AS sessions,
       ROUND(COUNT(b.id) * 100.0 / 14,1) AS occupancy_percent
FROM rooms r LEFT JOIN bookings b
ON b.room_id=r.id AND b.booking_date=CURRENT_DATE AND b.status<>'Cancelled'
GROUP BY r.id,r.name ORDER BY r.id;

-- Проверка записи по ID во время демонстрации:
-- SELECT id,number,title,status,booking_date,booking_time,assignee_user_id FROM bookings WHERE id=17;
