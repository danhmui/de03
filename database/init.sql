USE userdb;

CREATE TABLE IF NOT EXISTS users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(100) NOT NULL
);

INSERT INTO users (name) VALUES
('Nguyen Van An'),
('Tran Thi Binh'),
('Le Van Cuong'),
('Danh Mui');