-- Только демонстрационные SQL-данные для ЛР9; пароли не хранятся в SQL seed.
INSERT INTO rooms (id,name) VALUES
(1,'Игровой зал №1'),(2,'Тренажёрный зал №2'),(3,'Зал групповых занятий №3'),(4,'Зал единоборств №4');
INSERT INTO users (id,name,role) VALUES
(1,'Иванов Иван','Teacher'),(2,'Петров Пётр','RoomAdmin'),(3,'Смирнова Анна','RoomAdmin'),(4,'Соколов Максим','RoomAdmin');
INSERT INTO bookings (number,title,description,booking_date,booking_time,status,room_id,created_by_user_id,assignee_user_id) VALUES
('B-0001','Волейбол · общая группа','Разминка, техника передачи и командная игра.',CURRENT_DATE,'09:00','Closed',1,1,2),
('B-0002','Силовая подготовка','Круговая тренировка общей физической подготовки.',CURRENT_DATE,'09:00','InProgress',2,1,4),
('B-0003','Мобильность и растяжка','Групповое занятие по мобильности суставов.',CURRENT_DATE,'10:00','New',3,1,3),
('B-0004','Йога для начинающих','Занятие отменено, зал доступен для бронирования.',CURRENT_DATE,'15:00','Cancelled',3,1,3);
SELECT setval(pg_get_serial_sequence('rooms','id'), (SELECT MAX(id) FROM rooms));
SELECT setval(pg_get_serial_sequence('users','id'), (SELECT MAX(id) FROM users));
