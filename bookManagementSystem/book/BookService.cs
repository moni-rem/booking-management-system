using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using bookManagementSystem.config;
using viewHistory;
namespace bookManagementSystem.book
{
    public class BookService
    {
        private readonly string connectionString = db.ConnectionString;
        public void AddBook()
        {
            Console.WriteLine("Enter book title:");
            string? titleInput = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(titleInput))
            {
                Console.WriteLine("Title is required.");
                Pause();
                return;
            }

            Console.WriteLine("Enter book author:");
            string? authorInput = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(authorInput))
            {
                Console.WriteLine("Author is required.");
                Pause();
                return;
            }

            Console.WriteLine("Enter book total:");
            string? totalInput = Console.ReadLine();
            if (!int.TryParse(totalInput, out int total) || total < 0)
            {
                Console.WriteLine("Invalid book total.");
                Pause();
                return;
            }

            /*try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(
                    "INSERT INTO book (title, author, total) VALUES (@title, @author, @total); SELECT CAST(SCOPE_IDENTITY() AS int);",
                    connection))
                {
                    command.Parameters.Add("@title", SqlDbType.NVarChar, 70).Value = titleInput.Trim();
                    command.Parameters.Add("@author", SqlDbType.NVarChar, 30).Value = authorInput.Trim();
                    command.Parameters.Add("@total", SqlDbType.Int).Value = total;

                    connection.Open();
                    object? result = command.ExecuteScalar();

                    Console.WriteLine(result is int newBookId
                        ? $"Book added successfully. New book ID: {newBookId}"
                        : "Book added successfully.");
                }               
            } */

           try
            {
               using (SqlConnection connection = new SqlConnection(connectionString))
                    using (SqlCommand command = new SqlCommand("AddBook", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.Add("@Title", SqlDbType.NVarChar, 70).Value = titleInput.Trim();
                        command.Parameters.Add("@Author", SqlDbType.NVarChar, 30).Value = authorInput.Trim();
                        command.Parameters.Add("@Total", SqlDbType.Int).Value = total;

                        connection.Open();
                        command.ExecuteNonQuery();
                        Console.WriteLine("Book added successfully.");
                    }
            }
    
            catch (SqlException ex)
            {
                Console.WriteLine("Database error while adding book:");
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error while adding book:");
                Console.WriteLine(ex.Message);
            }

            Pause();
        }

        public void RemoveBook()
        {
            GetAllBooks();
            Console.WriteLine("Enter book ID to remove:");
            if (!int.TryParse(Console.ReadLine(), out int bookId))
            {
                Console.WriteLine("Invalid book ID.");
                Pause();
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand activeBorrowCommand = new SqlCommand(
                        "SELECT COUNT(*) FROM members WHERE bookid = @bookid AND ReturnBookDate IS NULL",
                        connection))
                    {
                        activeBorrowCommand.Parameters.Add("@bookid", SqlDbType.Int).Value = bookId;

                        int activeBorrowCount = Convert.ToInt32(activeBorrowCommand.ExecuteScalar());
                        if (activeBorrowCount > 0)
                        {
                            Console.WriteLine(
                                $"Cannot remove book with ID {bookId} because {activeBorrowCount} member(s) still have not returned it.");
                            Console.WriteLine("Mark the book as returned first, then try again.");
                            Pause();
                            return;
                        }
                    }

                    using (SqlCommand detachReturnedMembersCommand = new SqlCommand(
                        "UPDATE members SET bookid = NULL WHERE bookid = @bookid AND ReturnBookDate IS NOT NULL",
                        connection))
                    {
                        detachReturnedMembersCommand.Parameters.Add("@bookid", SqlDbType.Int).Value = bookId;
                        detachReturnedMembersCommand.ExecuteNonQuery();
                    }

                    using (SqlCommand command = new SqlCommand("DELETE FROM book WHERE bookid = @bookid", connection))
                    {
                        command.Parameters.Add("@bookid", SqlDbType.Int).Value = bookId;
                        int rowsAffected = command.ExecuteNonQuery();

                        Console.WriteLine(rowsAffected > 0
                            ? $"Book with ID {bookId} removed successfully."
                            : "Book not found.");
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database error while removing book:");
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error while removing book:");
                Console.WriteLine(ex.Message);
            }

          /*  try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("DELETE FROM book WHERE bookid = @bookid", connection))
                {
                    command.Parameters.Add("@bookid", SqlDbType.Int).Value = bookId;

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    Console.WriteLine(rowsAffected > 0
                        ? $"Book with ID {bookId} removed successfully."
                        : "Book not found.");
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database error while removing book:");
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error while removing book:");
                Console.WriteLine(ex.Message);
            } */

            Pause();
        }

        public void UpdateBook()
        {
            GetAllBooks();
            Console.WriteLine("Update Book Information:");
            Console.WriteLine("Press Enter to keep the current value and move to the next field.");
            Console.WriteLine("Enter book ID to update:");
            if (!int.TryParse(Console.ReadLine(), out int bookid))
            {
                Console.WriteLine("Invalid book ID.");
                Pause();
                return;
            }

            try
            {
                using(SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string currentTitle;
                    string currentAuthor;
                    int currentTotal;

                    using (SqlCommand readCommand = new SqlCommand(
                        "SELECT [title], [author], [total] FROM book WHERE bookid = @bookid",
                        connection))
                    {
                        readCommand.Parameters.Add("@bookid", SqlDbType.Int).Value = bookid;

                        using (SqlDataReader reader = readCommand.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                Console.WriteLine($"Book with ID {bookid} does not exist.");
                                Pause();
                                return;
                            }

                            currentTitle = Convert.ToString(reader["title"]) ?? string.Empty;
                            currentAuthor = Convert.ToString(reader["author"]) ?? string.Empty;
                            currentTotal = Convert.ToInt32(reader["total"]);
                        }
                    }

                    string updatedTitle = currentTitle;
                    string updatedAuthor = currentAuthor;
                    int updatedTotal = currentTotal;

                    while(true)
                    {
                        Console.WriteLine($"Current title: {currentTitle}");
                        Console.Write("Enter new book title (press Enter to keep current): ");
                        string? titleInput = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(titleInput))
                        {
                            break;
                        }
                        updatedTitle = titleInput.Trim();
                        break;
                    }

                    while(true)
                    {
                        Console.WriteLine($"Current author: {currentAuthor}");
                        Console.Write("Enter new book author (press Enter to keep current): ");
                        string? authorInput = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(authorInput))
                        {
                            break;
                        }
                        updatedAuthor = authorInput.Trim();
                        break;
                    }

                    while(true)
                    {
                        Console.WriteLine($"Current total: {currentTotal}");
                        Console.Write("Enter new book total (press Enter to keep current): ");
                        string? totalInput = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(totalInput))
                        {
                            break;
                        }
                        if (int.TryParse(totalInput, out int parsedTotal) && parsedTotal >= 0)
                        {
                            updatedTotal = parsedTotal;
                            break;
                        }
                        Console.WriteLine("Invalid book total. Must be >= 0.");
                    }

                    using(SqlCommand command = new SqlCommand("UPDATE book SET title = @title, author = @author, total = @total WHERE bookid = @bookid", connection))
                    {
                        command.Parameters.Add("@bookid", SqlDbType.Int).Value = bookid;
                        command.Parameters.Add("@title", SqlDbType.NVarChar, 70).Value = updatedTitle;
                        command.Parameters.Add("@author", SqlDbType.NVarChar, 30).Value = updatedAuthor;
                        command.Parameters.Add("@total", SqlDbType.Int).Value = updatedTotal;

                        int rowsAffected = command.ExecuteNonQuery();
                        
                        Console.WriteLine(rowsAffected > 0
                            ? $"Book with ID {bookid} updated successfully."
                            : "Book not found.");
                    }      
                }
            }catch (SqlException ex)
            {
                Console.WriteLine("Database error while updating book:");
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error while updating book:");
                Console.WriteLine(ex.Message);
            }
            Pause();
        }

        public void GetAllBooks()
        {
                List<string[]> rows = new List<string[]>();

                try
                {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand("SELECT * FROM book", connection))
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                rows.Add(new[]
                                {
                                    Convert.ToInt32(reader["bookid"]).ToString(),
                                    Convert.ToString(reader["title"]) ?? string.Empty,
                                    Convert.ToString(reader["author"]) ?? string.Empty,
                                    Convert.ToInt32(reader["total"]).ToString()
                                });
                            }
                        }
                    }
                }

                if (rows.Count == 0)
                {
                    WriteCentered("No books found.");
                    Pause();
                    return;
                }

                string[] headers = { "ID", "Title", "Author", "Total" };
                int[] widths = new int[headers.Length];

                for (int i = 0; i < headers.Length; i++)
                {
                    widths[i] = headers[i].Length;
                }

                foreach (string[] row in rows)
                {
                    for (int i = 0; i < row.Length; i++)
                    {
                        widths[i] = Math.Max(widths[i], row[i].Length);
                    }
                }

                string[] borderParts = new string[widths.Length];
                for (int i = 0; i < widths.Length; i++)
                {
                    borderParts[i] = new string('-', widths[i] + 2);
                }

                string border = "+" + string.Join("+", borderParts) + "+";

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine();
                WriteCentered("BOOK DIRECTORY");
                Console.ResetColor();

                WriteCentered(border);
                Console.ForegroundColor = ConsoleColor.Yellow;
                string[] headerCells = new string[headers.Length];
                for (int i = 0; i < headers.Length; i++)
                {
                    headerCells[i] = headers[i].PadRight(widths[i]);
                }

                WriteCentered("| " + string.Join(" | ", headerCells) + " |");
                Console.ResetColor();
                WriteCentered(border);

                foreach (string[] row in rows)
                {
                    string[] paddedRow = new string[row.Length];
                    for (int i = 0; i < row.Length; i++)
                    {
                        paddedRow[i] = row[i].PadRight(widths[i]);
                    }

                    WriteCentered("| " + string.Join(" | ", paddedRow) + " |");
                }

                WriteCentered(border);
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("Database error while retrieving books:");
                    Console.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Unexpected error while retrieving books:");
                    Console.WriteLine(ex.Message);
                }

                Pause();
        }
        public void ManageBooks()
        {
            while (true)
            {
              // Usage
               /* SafeClearConsole();

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                WriteCentered("=============== Book Management ===============");
                Console.ResetColor();

                Console.WriteLine(); // spacing

                WriteCentered("1. Add Book");
                WriteCentered("2. Update Book");
                WriteCentered("3. Remove Book");
                WriteCentered("4. View All Books");
                WriteCentered("0. Back to Main Menu");

                Console.WriteLine();
                WriteCentered("Enter your choice: "); */

                SafeClearConsole();
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.WriteLine("\n\n\n\n\n");
                WriteCentered("|=============Member Management===============|\n\n");
                Console.ResetColor();
                WriteCentered("|          1. Add Member                      |\n");
                WriteCentered("|          2. Update Member                   |\n");
                WriteCentered("|          3. Remove Member                   |\n");
                WriteCentered("|          4. View Members                    |\n");
                WriteCentered("|          0. Back to Main Menu               |\n");
                WriteCentered("|          Enter your choice:                 |\n");
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                WriteCentered(" |=============================================|\n\n");
                Console.ResetColor();
                
                if (!int.TryParse(Console.ReadLine(), out int bookOption))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    Pause();
                    continue;
                }

                switch (bookOption)
                {
                    case 1:
                        SafeClearConsole();
                        AddBook();
                        break;
                    case 2:
                        SafeClearConsole();
                        UpdateBook();
                        break;
                    case 3:
                        SafeClearConsole();
                        RemoveBook();
                        break;
                    case 4:
                        SafeClearConsole();
                        GetAllBooks();
                        break;
                    case 0:
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        Pause();
                        break;
                }
            }
        }
        private static void Pause()
        {
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }
    
        private static void SafeClearConsole()
        {
            try
            {
                if (!Console.IsOutputRedirected)
                {
                    Console.Clear();
                }
            }
            catch (IOException)
            {
            }
        }

        public static void WriteCentered(string text)
        {
            int windowWidth = Console.WindowWidth;
            int textLength = text.Length;
            int spaces = Math.Max(0, (windowWidth - textLength) / 2);
            Console.WriteLine(new string(' ', spaces) + text);
        }
    }
}
