CREATE OR ALTER PROCEDURE AddBook
    @Title NVARCHAR(70),
    @Author NVARCHAR(30),
    @Total INT
AS
BEGIN
    INSERT INTO book (title, author, total)
    VALUES (@Title, @Author, @Total);
END;
GO
