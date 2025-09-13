using System;
using System.Data.SqlClient;

namespace Entity1;

class Program
{
    static void Main(string[] args)
    {
        DataAccess db = new DataAccess();

        
        db.SelectCategories();
        Console.Write("Choose Category Id: ");
        int categoryId = int.Parse(Console.ReadLine());

        
        db.ShowAuthors(categoryId);
        Console.Write("Choose Author Id: ");
        int authorId = int.Parse(Console.ReadLine());

       
        db.ShowBooks(categoryId, authorId);
        Console.Write("Enter the book ID: ");
        int bookId = int.Parse(Console.ReadLine());

        Console.WriteLine("Choose (1 - Delete, 2 - Update): ");
        string choice = Console.ReadLine();

        if (choice == "1")
        {
            db.DeleteBook(bookId);
        }
        else if (choice == "2")
        {
            Console.Write("Enter new book name: ");
            string newName = Console.ReadLine();
            db.UpdateBook(bookId, newName);
        }
        Console.WriteLine("\n\n");
        Console.WriteLine("Done");
        Console.ReadKey();
    }
}

class DataAccess
{
    private readonly string connectionString = "Data Source=VUGAR\\SQLEXPRESS;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

    public void SelectCategories()
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand("SELECT Id, Name FROM CategoriesLibrary", conn))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                Console.WriteLine("Categories:");
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Id"]}  {reader["Name"]}");
                }
            }
        }
    }

    // 🔹 Müəlliflər
    public void ShowAuthors(int categoryId)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            string query = @"
                    SELECT DISTINCT a.Id, a.FirstName, a.LastName
                    FROM AuthorsLibrary a
                    JOIN BooksLibrary b ON a.Id = b.Id_Author
                    WHERE b.Id_Category = @p1";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@p1", categoryId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("Authors:");
                    Console.WriteLine("--------------------------------");
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["Id"]}  {reader["FirstName"]} {reader["LastName"]}");
                    }
                }
            }
        }
    }

    public void ShowBooks(int categoryId, int authorId)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            string query = @"
                    SELECT Id, Name 
                    FROM BooksLibrary
                    WHERE Id_Category = @p1 AND Id_Author = @p2";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@p1", categoryId);
                cmd.Parameters.AddWithValue("@p2", authorId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("Books:");
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["Id"]}  {reader["Name"]}");
                    }
                }
            }
        }
    }

    public void DeleteBook(int bookId)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand("DELETE FROM BooksLibrary WHERE Id = @p1", conn))
            {
                cmd.Parameters.AddWithValue("@p1", bookId);
                cmd.ExecuteNonQuery();
            }
        }
        Console.WriteLine("Book deleted successfully");
    }

    public void UpdateBook(int bookId, string newName)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand("UPDATE BooksLibrary SET Name = @p1 WHERE Id = @p2", conn))
            {
                cmd.Parameters.AddWithValue("@p1", newName);
                cmd.Parameters.AddWithValue("@p2", bookId);
                cmd.ExecuteNonQuery();
            }
        }
        Console.WriteLine("Book updated successfully");
    }
}
