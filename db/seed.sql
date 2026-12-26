-- Только учебные данные. PasswordHasher Identity V3: соль, PBKDF2-HMAC-SHA512, 100000 итераций.
-- В SQL находятся только хэши демонстрационных паролей; для эксплуатации эти учётки непригодны.
INSERT INTO roles (code,name) VALUES ('Teacher','Администратор'),('RoomAdmin','Тренер');
INSERT INTO booking_statuses (code,name) VALUES
('New','Запланировано'),('InProgress','В процессе'),('Closed','Завершено'),('Cancelled','Отменено');
INSERT INTO rooms (id,name) VALUES
(1,'Игровой зал №1'),(2,'Тренажёрный зал №2'),(3,'Зал групповых занятий №3'),(4,'Зал единоборств №4');
INSERT INTO users (id,name,login,role,password_hash) VALUES
(1,'Иванов Иван','Иванов Иван','Teacher','AQAAAAIAAYagAAAAEP16WpgPNItYtBE4ohujL1q0Hek53x6rLeSGn7OCaTiqydor7xpkiCYvOog8qxTcbQ=='),
(2,'Петров Пётр','Петров Пётр','RoomAdmin','AQAAAAIAAYagAAAAEOVsH2cHX4ohgMYZfS4xTankl5fUhaG/aKZPtLi8IqcgrqSkQ2jkzE0DV7eszyulhQ=='),
(3,'Смирнова Анна','Смирнова Анна','RoomAdmin','AQAAAAIAAYagAAAAEHR09Y9MuUCQnJyxA43TcrYiNIKyLEdQDbB4fUISSHf3x3aRvUN3hkBRx5yKy4jVMQ=='),
(4,'Соколов Максим','Соколов Максим','RoomAdmin','AQAAAAIAAYagAAAAEJ6y8SXyKN3wyO6mPML+TaKI/v4qhbiabEz6xyGqTJ92duXQd7DzfMEzn7seNzP++Q==');
INSERT INTO bookings (number,title,description,booking_date,booking_time,status,room_id,created_by_user_id,assignee_user_id) VALUES
('B-0001','Волейбол · общая группа','Разминка, техника передачи и командная игра.',CURRENT_DATE,'09:00','Closed',1,1,2),
('B-0002','Силовая подготовка','Круговая тренировка общей физической подготовки.',CURRENT_DATE,'09:00','InProgress',2,1,4),
('B-0003','Мобильность и растяжка','Групповое занятие по мобильности суставов.',CURRENT_DATE,'10:00','New',3,1,3),
('B-0004','Йога для начинающих','Занятие отменено, зал доступен для бронирования.',CURRENT_DATE,'15:00','Cancelled',3,1,3);
SELECT setval(pg_get_serial_sequence('rooms','id'), (SELECT MAX(id) FROM rooms));
SELECT setval(pg_get_serial_sequence('users','id'), (SELECT MAX(id) FROM users));
