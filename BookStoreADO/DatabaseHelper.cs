using Microsoft.Data.SqlClient;
using System;
using System.Data;

public class DatabaseHelper
{
    string connectionString =
        "Server=localhost\\SQLEXPRESS;Database=BookStoreDB;Trusted_Connection=True;TrustServerCertificate=True";

    // Add Book
    public void AddBook(Book book)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            SqlCommand cmd = new SqlCommand("AddBook", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Title", book.Title);
            cmd.Parameters.AddWithValue("@Author", book.Author);
            cmd.Parameters.AddWithValue("@Price", book.Price);
            cmd.Parameters.AddWithValue("@Quantity", book.Quantity);

            conn.Open();

            cmd.ExecuteNonQuery();

            Console.WriteLine("Book Added Successfully");
        }
    }

    // Display Books
    public void DisplayBooks()
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT * FROM Books";

            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Console.WriteLine(
                    reader["BookId"] + " | " +
                    reader["Title"] + " | " +
                    reader["Author"] + " | " +
                    reader["Price"] + " | " +
                    reader["Quantity"]);
            }
        }
    }

    // Update Book
    public void UpdateBook(Book book)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            SqlCommand cmd = new SqlCommand("UpdateBook", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@BookId", book.BookId);
            cmd.Parameters.AddWithValue("@Title", book.Title);
            cmd.Parameters.AddWithValue("@Author", book.Author);
            cmd.Parameters.AddWithValue("@Price", book.Price);
            cmd.Parameters.AddWithValue("@Quantity", book.Quantity);

            conn.Open();

            cmd.ExecuteNonQuery();

            Console.WriteLine("\nBook Updated Successfully");
        }
    }

    // Delete Book
    public void DeleteBook(int id)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            SqlCommand cmd = new SqlCommand("DeleteBook", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@BookId", id);

            conn.Open();

            cmd.ExecuteNonQuery();

            Console.WriteLine("\nBook Deleted Successfully");
        }
    }

    // DataSet Example
    public void DataSetExample()
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            SqlDataAdapter adapter =
                new SqlDataAdapter("SELECT * FROM Books", conn);

            DataSet ds = new DataSet();

            adapter.Fill(ds, "Books");

            DataTable dt = ds.Tables["Books"];

            Console.WriteLine("\nBooks Using DataSet:\n");

            foreach (DataRow row in dt.Rows)
            {
                Console.WriteLine(
                    row["BookId"] + " | " +
                    row["Title"] + " | " +
                    row["Author"]);
            }
        }
    }
}