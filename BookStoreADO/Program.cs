using System;

class Program
{
    static void Main(string[] args)
    {
        DatabaseHelper db = new DatabaseHelper();

        // Add Book

        Book newBook = new Book()
        {
            Title = "Clean Code",
            Author = "Robert Martin",
            Price = 550,
            Quantity = 8
        };

        db.AddBook(newBook);

        Console.WriteLine("\nBooks List:\n");

        db.DisplayBooks();

        // Update Book

        Book updatedBook = new Book()
        {
            BookId = 1,
            Title = "Atomic Habits Updated",
            Author = "James Clear",
            Price = 500,
            Quantity = 12
        };

        db.UpdateBook(updatedBook);

        // Delete Book

        db.DeleteBook(2);

        // DataSet Example

        db.DataSetExample();

        Console.ReadLine();
    }
}