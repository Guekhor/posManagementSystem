CREATE TABLE categories(
	id INT PRIMARY KEY IDENTITY(1,1),
	category VARCHAR(MAX) NULL,
	date DATE NULL

)
INSERT INTO categories(category) VALUES('Drink');
INSERT INTO categories (category) VALUES ('Food');
INSERT INTO categories (category) VALUES ('Dessert');
INSERT INTO categories (category) VALUES ('Snack');
SELECT * FROM Categories;
CREATE TABLE products(
	id INT PRIMARY KEY IDENTITY(1,1),
	prod_id VARCHAR(MAX) NULL,
	pro_name VARCHAR(MAX) NULL,
	category VARCHAR(MAX) NULL,
	price FLOAT NULL,
	stock INT NULL,
	image_path VARCHAR(MAX) NULL,
	status VARCHAR(MAX) NULL,
	date_insert DATE NULL,
)
SELECT*FROM products;