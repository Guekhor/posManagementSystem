CREATE TABLE users(
	id int PRIMARY KEY IDENTITY(1,1),
	username VARCHAR(MAX) NULL,
	password VARCHAR(MAX) NULL,
	role VARCHAR(MAX) NULL,
	status VARCHAR(MAX) NULL,
	date DATE NULL
)
SELECT*FROM users;

/*
INSERT INTO users(username, password, role, status, date) 
VALUES('admin', 'admin123', 'Admin', 'Active', '30-12-25');
SELECT * FROM users;
USE inventory;
*/

INSERT INTO users(username, password, role, status, date) 
VALUES('admin', 'admin123', 'Admin', 'Active', '2025-12-30');
USE nventory;
CREATE TABLE categories(
	id INT PRIMARY KEY IDENTITY(1,1),
	category VARCHAR(MAX) NULL,
	date DATE NULL,
)