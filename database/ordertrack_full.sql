CREATE DATABASE IF NOT EXISTS ordertrack CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE ordertrack;

CREATE TABLE IF NOT EXISTS roles (
    role_id INT NOT NULL AUTO_INCREMENT,
    role_name VARCHAR(50) NOT NULL,
    description VARCHAR(255),
    PRIMARY KEY (role_id),
    UNIQUE KEY uq_role_name (role_name)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS departments (
    department_id INT NOT NULL AUTO_INCREMENT,
    name VARCHAR(100) NOT NULL,
    location VARCHAR(150),
    head_email VARCHAR(150),
    PRIMARY KEY (department_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS users (
    user_id INT NOT NULL AUTO_INCREMENT,
    login VARCHAR(80) NOT NULL,
    password_salt VARCHAR(32) NOT NULL,
    password_hash VARCHAR(64) NOT NULL,
    full_name VARCHAR(150) NOT NULL,
    email VARCHAR(150),
    role_id INT NOT NULL,
    department_id INT,
    is_active TINYINT(1) NOT NULL DEFAULT 1,
    created_at DATETIME NOT NULL DEFAULT NOW(),
    PRIMARY KEY (user_id),
    UNIQUE KEY uq_login (login),
    UNIQUE KEY uq_email (email),
    CONSTRAINT fk_users_role FOREIGN KEY (role_id) REFERENCES roles(role_id) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_users_dept FOREIGN KEY (department_id) REFERENCES departments(department_id) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS clients (
    client_id INT NOT NULL AUTO_INCREMENT,
    full_name VARCHAR(150) NOT NULL,
    company VARCHAR(200),
    phone VARCHAR(20) NOT NULL,
    email VARCHAR(150),
    client_type VARCHAR(20) NOT NULL DEFAULT 'retail',
    registered_at DATETIME NOT NULL DEFAULT NOW(),
    PRIMARY KEY (client_id),
    UNIQUE KEY uq_client_email (email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS products (
    product_id INT NOT NULL AUTO_INCREMENT,
    name VARCHAR(200) NOT NULL,
    sku VARCHAR(50),
    category VARCHAR(100),
    price DECIMAL(12,2) NOT NULL,
    cost_price DECIMAL(12,2),
    stock_qty INT NOT NULL DEFAULT 0,
    is_active TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (product_id),
    UNIQUE KEY uq_sku (sku)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS orders (
    order_id INT NOT NULL AUTO_INCREMENT,
    client_id INT NOT NULL,
    manager_id INT NOT NULL,
    order_date DATETIME NOT NULL DEFAULT NOW(),
    status VARCHAR(30) NOT NULL DEFAULT 'new',
    total_amount DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    payment_method VARCHAR(30),
    delivery_address VARCHAR(255),
    notes TEXT,
    PRIMARY KEY (order_id),
    CONSTRAINT fk_orders_client FOREIGN KEY (client_id) REFERENCES clients(client_id) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_orders_manager FOREIGN KEY (manager_id) REFERENCES users(user_id) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS order_items (
    item_id INT NOT NULL AUTO_INCREMENT,
    order_id INT NOT NULL,
    product_id INT NOT NULL,
    quantity INT NOT NULL DEFAULT 1,
    unit_price DECIMAL(12,2) NOT NULL,
    discount_pct DECIMAL(5,2) NOT NULL DEFAULT 0.00,
    PRIMARY KEY (item_id),
    CONSTRAINT fk_items_order FOREIGN KEY (order_id) REFERENCES orders(order_id) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_items_product FOREIGN KEY (product_id) REFERENCES products(product_id) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE INDEX idx_orders_status ON orders(status);
CREATE INDEX idx_orders_date ON orders(order_date);
CREATE INDEX idx_orders_manager ON orders(manager_id);
CREATE INDEX idx_orders_client ON orders(client_id);
CREATE INDEX idx_items_order ON order_items(order_id);
CREATE INDEX idx_items_product ON order_items(product_id);
CREATE INDEX idx_products_cat ON products(category);

CREATE OR REPLACE VIEW v_orders_full AS
SELECT o.order_id, o.order_date, o.status, o.total_amount, o.payment_method, o.delivery_address,
       c.full_name AS client_name, c.client_type, c.phone AS client_phone,
       u.full_name AS manager_name, d.name AS department_name
FROM orders o
JOIN clients c ON o.client_id = c.client_id
JOIN users u ON o.manager_id = u.user_id
LEFT JOIN departments d ON u.department_id = d.department_id;

CREATE OR REPLACE VIEW v_manager_stats AS
SELECT u.user_id,
       u.full_name AS manager_name,
       d.name AS department,
       COUNT(DISTINCT o.order_id) AS total_orders,
       COALESCE(SUM(o.total_amount), 0) AS total_revenue,
       COALESCE(AVG(o.total_amount), 0) AS avg_order_value,
       COUNT(DISTINCT o.client_id) AS unique_clients
FROM users u
LEFT JOIN departments d ON u.department_id = d.department_id
LEFT JOIN orders o ON u.user_id = o.manager_id AND o.status NOT IN ('cancelled')
WHERE u.role_id = (SELECT role_id FROM roles WHERE role_name = 'manager')
GROUP BY u.user_id, u.full_name, d.name;

DELIMITER $$
CREATE PROCEDURE sp_create_order(
    IN p_client_id INT,
    IN p_manager_id INT,
    IN p_payment_method VARCHAR(30),
    IN p_delivery_addr VARCHAR(255),
    IN p_notes TEXT,
    OUT p_order_id INT
)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM clients WHERE client_id = p_client_id) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Клиент не найден';
    END IF;

    INSERT INTO orders(client_id, manager_id, order_date, status, total_amount, payment_method, delivery_address, notes)
    VALUES(p_client_id, p_manager_id, NOW(), 'new', 0.00, p_payment_method, p_delivery_addr, p_notes);

    SET p_order_id = LAST_INSERT_ID();
END$$

CREATE PROCEDURE sp_add_order_item(
    IN p_order_id INT,
    IN p_product_id INT,
    IN p_quantity INT,
    IN p_discount_pct DECIMAL(5,2)
)
BEGIN
    DECLARE v_price DECIMAL(12,2);
    DECLARE v_stock INT;

    SELECT price, stock_qty INTO v_price, v_stock FROM products WHERE product_id = p_product_id;

    IF v_stock < p_quantity THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Недостаточно товара на складе';
    END IF;

    INSERT INTO order_items(order_id, product_id, quantity, unit_price, discount_pct)
    VALUES(p_order_id, p_product_id, p_quantity, v_price, p_discount_pct);

    UPDATE orders
    SET total_amount = (
        SELECT SUM(quantity * unit_price * (1 - discount_pct / 100)) FROM order_items WHERE order_id = p_order_id
    )
    WHERE order_id = p_order_id;
END$$

CREATE PROCEDURE sp_register_user(
    IN p_login VARCHAR(80),
    IN p_salt VARCHAR(32),
    IN p_hash VARCHAR(64),
    IN p_fullname VARCHAR(150),
    IN p_email VARCHAR(150),
    IN p_role_id INT,
    IN p_dept_id INT
)
BEGIN
    IF EXISTS (SELECT 1 FROM users WHERE login = p_login) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Логин уже занят';
    END IF;

    IF p_email IS NOT NULL AND EXISTS (SELECT 1 FROM users WHERE email = p_email) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Email уже зарегистрирован';
    END IF;

    INSERT INTO users(login, password_salt, password_hash, full_name, email, role_id, department_id, is_active, created_at)
    VALUES(p_login, p_salt, p_hash, p_fullname, p_email, p_role_id, p_dept_id, 1, NOW());
END$$
DELIMITER ;

CREATE TABLE IF NOT EXISTS orders_log (
    log_id INT NOT NULL AUTO_INCREMENT,
    order_id INT NOT NULL,
    old_status VARCHAR(30),
    new_status VARCHAR(30) NOT NULL,
    changed_at DATETIME NOT NULL DEFAULT NOW(),
    PRIMARY KEY (log_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

DELIMITER $$
CREATE TRIGGER trg_orders_status_log
AFTER UPDATE ON orders
FOR EACH ROW
BEGIN
    IF OLD.status <> NEW.status THEN
        INSERT INTO orders_log(order_id, old_status, new_status, changed_at)
        VALUES(OLD.order_id, OLD.status, NEW.status, NOW());
    END IF;
END$$

CREATE TRIGGER trg_orders_updated_at
BEFORE UPDATE ON orders
FOR EACH ROW
BEGIN
    SET NEW.updated_at = NOW();
END$$
DELIMITER ;

ALTER TABLE orders ADD COLUMN IF NOT EXISTS updated_at DATETIME;

CREATE ROLE IF NOT EXISTS 'order_readonly';
CREATE ROLE IF NOT EXISTS 'order_manager';
CREATE ROLE IF NOT EXISTS 'order_admin';

GRANT SELECT ON ordertrack.* TO 'order_readonly';

GRANT SELECT, INSERT, UPDATE ON ordertrack.orders TO 'order_manager';
GRANT SELECT, INSERT, UPDATE ON ordertrack.order_items TO 'order_manager';
GRANT SELECT ON ordertrack.clients TO 'order_manager';
GRANT SELECT ON ordertrack.products TO 'order_manager';
GRANT SELECT ON ordertrack.users TO 'order_manager';
GRANT SELECT ON ordertrack.departments TO 'order_manager';
GRANT EXECUTE ON PROCEDURE ordertrack.sp_create_order TO 'order_manager';
GRANT EXECUTE ON PROCEDURE ordertrack.sp_add_order_item TO 'order_manager';

GRANT ALL PRIVILEGES ON ordertrack.* TO 'order_admin';

CREATE USER IF NOT EXISTS 'app_readonly'@'localhost' IDENTIFIED BY 'ReadOnly!Order23';
GRANT 'order_readonly' TO 'app_readonly'@'localhost';
SET DEFAULT ROLE ALL TO 'app_readonly'@'localhost';

CREATE USER IF NOT EXISTS 'app_manager'@'localhost' IDENTIFIED BY 'Manager!Order23';
GRANT 'order_manager' TO 'app_manager'@'localhost';
SET DEFAULT ROLE ALL TO 'app_manager'@'localhost';

CREATE USER IF NOT EXISTS 'app_admin'@'localhost' IDENTIFIED BY 'Admin!Order23';
GRANT 'order_admin' TO 'app_admin'@'localhost';
SET DEFAULT ROLE ALL TO 'app_admin'@'localhost';

FLUSH PRIVILEGES;

-- Тестовые данные (из документа)
INSERT INTO roles (role_name, description) VALUES
('admin', 'Администратор — полный доступ'),
('analyst', 'Аналитик — просмотр отчетов'),
('manager', 'Менеджер — ведение заказов')
ON DUPLICATE KEY UPDATE description = VALUES(description);

INSERT INTO departments (name, location, head_email) VALUES
('Отдел продаж Москва', 'г. Москва, ул. Тверская, 10', 'moscow@ordertrack.ru'),
('Отдел продаж СПб', 'г. Санкт-Петербург, Невский пр., 5', 'spb@ordertrack.ru'),
('Аналитический отдел', 'г. Москва, ул. Арбат, 20', 'analytics@ordertrack.ru');

INSERT INTO users(login, password_salt, password_hash, full_name, email, role_id, department_id) VALUES
('admin', 'a1b2c3d4e5f6a7b8c9d0e1f2a3b4c5d6', SHA2(CONCAT('a1b2c3d4e5f6a7b8c9d0e1f2a3b4c5d6','Admin123!'), 256), 'Громов Алексей Петрович', 'gromov@ordertrack.ru', 1, 1),
('analyst1', 'b2c3d4e5f6a7b8c9d0e1f2a3b4c5d6e7', SHA2(CONCAT('b2c3d4e5f6a7b8c9d0e1f2a3b4c5d6e7','Analyst1!'), 256), 'Лебедева Марина Ивановна', 'lebedeva@ordertrack.ru', 2, 3),
('manager1', 'c3d4e5f6a7b8c9d0e1f2a3b4c5d6e7f8', SHA2(CONCAT('c3d4e5f6a7b8c9d0e1f2a3b4c5d6e7f8','Manager1!'), 256), 'Козлов Дмитрий Сергеевич', 'kozlov@ordertrack.ru', 3, 1),
('manager2', 'd4e5f6a7b8c9d0e1f2a3b4c5d6e7f8a9', SHA2(CONCAT('d4e5f6a7b8c9d0e1f2a3b4c5d6e7f8a9','Manager2!'), 256), 'Фролова Наталья Юрьевна', 'frolova@ordertrack.ru', 3, 2)
ON DUPLICATE KEY UPDATE full_name = VALUES(full_name), role_id = VALUES(role_id), department_id = VALUES(department_id);

INSERT INTO clients(full_name, company, phone, email, client_type) VALUES
('Иванов Пётр Иванович', NULL, '+7-900-111-22-33', 'ivanov@mail.ru', 'retail'),
('ООО ТехноСтарт', 'ООО ТехноСтарт', '+7-495-555-10-20', 'info@techstart.ru', 'wholesale'),
('Сидорова Анна Михайловна', NULL, '+7-912-333-44-55', 'sidorova@bk.ru', 'retail'),
('ИП Краснов В.А.', 'ИП Краснов В.А.', '+7-903-777-88-99', 'krasnov@inbox.ru', 'vip')
ON DUPLICATE KEY UPDATE phone = VALUES(phone), client_type = VALUES(client_type);

INSERT INTO products(name, sku, category, price, cost_price, stock_qty) VALUES
('Ноутбук Lenovo IdeaPad 3', 'LEN-IP3-512', 'Электроника', 59990.00, 44000.00, 20),
('Смартфон Samsung Galaxy A54', 'SAM-A54-256', 'Электроника', 34990.00, 26200.00, 50),
('Офисное кресло Expert', 'CHAIR-EXP-BLK', 'Мебель', 12500.00, 8000.00, 30),
('Принтер Canon PIXMA', 'CAN-PIXMA-G2', 'Оргтехника', 8990.00, 5500.00, 15),
('Мышь беспроводная Logitech', 'LOG-MX-ANYWR', 'Аксессуары', 3490.00, 1800.00, 100)
ON DUPLICATE KEY UPDATE price = VALUES(price), stock_qty = VALUES(stock_qty);
