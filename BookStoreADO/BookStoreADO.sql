IF DB_ID('BookStoreDB') IS NULL
BEGIN
    CREATE DATABASE BookStoreDB;
END
GO

USE BookStoreDB;
GO


IF OBJECT_ID('Books', 'U') IS NULL
BEGIN
    CREATE TABLE Books
    (
        BookId INT PRIMARY KEY IDENTITY(1,1),
        Title VARCHAR(100),
        Author VARCHAR(100),
        Price DECIMAL(10,2),
        Quantity INT
    );
END
GO


IF NOT EXISTS (SELECT * FROM Books)
BEGIN
    INSERT INTO Books (Title, Author, Price, Quantity)
    VALUES
    ('Atomic Habits', 'James Clear', 450.00, 10),
    ('Rich Dad Poor Dad', 'Robert Kiyosaki', 399.00, 15),
    ('The Alchemist', 'Paulo Coelho', 299.00, 20);
END
GO


DROP PROCEDURE IF EXISTS AddBook;
GO

CREATE PROCEDURE AddBook
(
    @Title VARCHAR(100),
    @Author VARCHAR(100),
    @Price DECIMAL(10,2),
    @Quantity INT
)
AS
BEGIN
    INSERT INTO Books (Title, Author, Price, Quantity)
    VALUES (@Title, @Author, @Price, @Quantity)
END
GO


DROP PROCEDURE IF EXISTS UpdateBook;
GO

CREATE PROCEDURE UpdateBook
(
    @BookId INT,
    @Title VARCHAR(100),
    @Author VARCHAR(100),
    @Price DECIMAL(10,2),
    @Quantity INT
)
AS
BEGIN
    UPDATE Books
    SET
        Title = @Title,
        Author = @Author,
        Price = @Price,
        Quantity = @Quantity
    WHERE BookId = @BookId
END
GO


DROP PROCEDURE IF EXISTS DeleteBook;
GO

CREATE PROCEDURE DeleteBook
(
    @BookId INT
)
AS
BEGIN
    DELETE FROM Books
    WHERE BookId = @BookId
END
GO


SELECT * FROM Books;
GO