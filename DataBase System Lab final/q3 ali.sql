create database Alis;
use Alis;
create table Customers (
    CustomerID INT PRIMARY KEY,
    CustomerName VARCHAR(100)
);
create table Orders (
    OrderID INT PRIMARY KEY,
    CustomerID INT,
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID)
);
insert into Customers values(7,"Ali ");

insert into Orders (OrderID, CustomerID) VALUES
(2, 7);

select Orders.OrderID,Customers.CustomerName from Orders inner join Customers on Orders.CustomerID=Customers.CustomerID;