	CREATE DATABASE Store_Management_System

SELECT TOP 1 ID FROM Product WHERE ID NOT IN (SELECT ProductID FROM OrderItem) ORDER BY ID ASC;
	CREATE TABLE users(
		username varchar(100),
		password varchar(100),
		);
	CREATE TABLE Employee (
		ID INT IDENTITY(1,1) PRIMARY KEY,  -- Aut	o-incrementing ID
		Name VARCHAR(100),
		Email VARCHAR(100),
		Phone VARCHAR(15),
		Address TEXT,
		Salary INT,
		HireDate DATE
	);
	drop TABLE Employee

	CREATE TABLE Client (
		ID INT IDENTITY(1,1) PRIMARY KEY,            -- Auto-incrementing ID
		Name VARCHAR(100) ,       -- Client name
		Email VARCHAR(100) , -- Unique email for each client
		Phone VARCHAR(15) ,       -- Phone number
		Address TEXT                      -- Client address
	);
	drop table Client
	CREATE TABLE Product (
		ID INT IDENTITY(1,1) PRIMARY KEY,            -- Auto-incrementing ID
		Name VARCHAR(100) ,       -- Product name
		Description TEXT,                 -- Product description
		Price DECIMAL(10, 2) ,    -- Product price with 2 decimal places
		Quantity INT              -- Available quantity
	);
	drop table Product
	CREATE TABLE "Order" (
		ID INT IDENTITY(1,1) PRIMARY KEY,            -- Auto-incrementing ID
		ClientID INT ,            -- Foreign key reference to Client table
		EmployeeID INT ,          -- Foreign key reference to Employee table
		OrderDate DATE ,          -- Order date
		TotalPrice DECIMAL(10, 2) , -- Total price with 2 decimal places
		CONSTRAINT fk_client FOREIGN KEY (ClientID) REFERENCES Client(ID),
		CONSTRAINT fk_employee FOREIGN KEY (EmployeeID) REFERENCES Employee(ID)
	);

	drop table "Order"
	CREATE TABLE OrderItem (
		ID INT IDENTITY(1,1) PRIMARY KEY,            -- Auto-incrementing ID
		OrderID INT ,             -- Foreign key reference to Order table
		ProductID INT ,           -- Foreign key reference to Product table
		Quantity INT ,            -- Quantity of the product in the order
		CONSTRAINT fk_order FOREIGN KEY (OrderID) REFERENCES "Order"(ID) ,
		CONSTRAINT fk_product FOREIGN KEY (ProductID) REFERENCES Product(ID)
	);
	drop table OrderItem
	CREATE TABLE Bill (
		ID INT IDENTITY(1,1) PRIMARY KEY,            -- Auto-incrementing ID
		OrderID INT ,             -- Foreign key reference to Order table
		ClientID INT ,            -- Foreign key reference to Client table
		EmployeeID INT ,          -- Foreign key reference to Employee table
		BillDate DATE ,           -- Bill creation date
		TotalPrice DECIMAL(10, 2) , -- Total bill price with 2 decimal places
		CONSTRAINT fk_order_bill FOREIGN KEY (OrderID) REFERENCES "Order"(ID) ,
		CONSTRAINT fk_client_bill FOREIGN KEY (ClientID) REFERENCES Client(ID) ,
		CONSTRAINT fk_employee_bill FOREIGN KEY (EmployeeID) REFERENCES Employee(ID)
	);
	drop table Bill

	INSERT INTO Employee ( Name, Email, Phone, Address, Salary, HireDate)
	VALUES 
	( 'John Doe', 'john.doe@example.com', '555-1234', '123 Elm St, Cityville', 50000, '2020-01-15'),
	( 'Jane Smith', 'jane.smith@example.com', '555-5678', '456 Oak St, Townsville', 62000, '2019-05-22'),
	( 'Robert Johnson', 'robert.johnson@example.com', '555-8765', '789 Maple Ave, Villagetown', 55000, '2021-09-10'),
	( 'Emily Davis', 'emily.davis@example.com', '555-4321', '101 Pine Rd, Hamletville', 48000, '2022-03-01'),
	( 'Michael Wilson', 'michael.wilson@example.com', '555-3456', '202 Cedar St, Boroughplace', 53000, '2020-07-18');


	INSERT INTO users(username,password)
	VALUES 
	('admin','123456');
	SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'users';

	INSERT INTO Client( Name, Email, Phone, Address)
	VALUES 
	( 'John Smith', 'john.doe@example.com', '555-1234', '123 Elm St, Cityville'),
	( 'Done Smith', 'jane.smith@example.com', '555-5678', '456 Oak St, Townsville');
	select * from Client

INSERT INTO Product (Name, Description, Price, Quantity)
VALUES 
('Laptop', 'High-performance laptop with 16GB RAM and 512GB SSD', 1299, 25),
('Smartphone', 'Latest smartphone with 6.5-inch display and triple camera', 799.00, 50),
('Headphones', 'Wireless noise-canceling headphones with Bluetooth 5.0', 199.50, 30),
('Smartwatch', 'Fitness tracker smartwatch with heart rate monitor and GPS', 249.95, 15),
('External Hard Drive', '2TB portable external hard drive with USB 3.0', 99.90, 40);



------------------------------------------------------------------------------------------

INSERT INTO Employee (Name, Email, Phone, Address, Salary, HireDate)
VALUES
('Sarah Jones', 'sarah.jones@example.com', '555-9876', '789 Oak Ave, Anytown', 58000, '2023-06-12'),
('David Brown', 'david.brown@example.com', '555-5555', '456 Elm St, Somewhere', 52000, '2022-11-05');

-- Add more clients
INSERT INTO Client (Name, Email, Phone, Address)
VALUES
('Alice Johnson', 'alice.johnson@example.com', '555-1111', '101 Main St, Exampleville'),
('Bob Williams', 'bob.williams@example.com', '555-2222', '202 Oak Rd, Sampleton');

-- Add more products
INSERT INTO Product (Name, Description, Price, Quantity)
VALUES
('Keyboard', 'Wireless mechanical keyboard with RGB lighting', 129.99, 20),
('Mouse', 'Gaming mouse with adjustable DPI and programmable buttons', 79.50, 35),
('Monitor', '27-inch gaming monitor with 144Hz refresh rate', 349.00, 10),
('Webcam', '1080p webcam with built-in microphone', 59.95, 45);

-- Add some orders
INSERT INTO "Order" (ClientID, EmployeeID, OrderDate, TotalPrice)
VALUES
(1, 1, '2024-10-26', 1598.50),  -- John Smith bought a laptop and headphones
(2, 2, '2024-10-27', 249.95);  -- Done Smith bought a smartwatch

-- Add order items
INSERT INTO OrderItem (OrderID, ProductID, Quantity)
VALUES
(1, 1, 1),  -- Laptop for order 1
(1, 3, 1),  -- Headphones for order 1
(2, 4, 1);  -- Smartwatch for order 2

-- Add some bills
INSERT INTO Bill (OrderID, ClientID, EmployeeID, BillDate, TotalPrice)
VALUES
(1, 1, 1, '2024-10-26', 1598.50),
(2, 2, 2, '2024-10-27', 249.95);