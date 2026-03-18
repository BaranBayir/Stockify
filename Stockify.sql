create database StockifyDB

create table Users (
	UserID uniqueidentifier primary key,
	Username nvarchar(50) unique not null,
	PasswordHash nvarchar(256) not null,
)

create table Categories (
	CategoryID uniqueidentifier primary key,
	CategoryName nvarchar(100) unique not null,
)

create table Suppliers (
	SupplierID uniqueidentifier primary key,
	SupplierName nvarchar(100) unique not null,
	PhoneNumber nvarchar(20) not null,
)

create table Products (
	ProductID uniqueidentifier primary key,
	ProductName nvarchar(100) not null,
	CategoryID uniqueidentifier not null,
	SupplierID uniqueidentifier not null,
	Price decimal(18, 2) not null,
	StockQuantity int not null,
	FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID),
	FOREIGN KEY (SupplierID) REFERENCES Suppliers(SupplierID)
)