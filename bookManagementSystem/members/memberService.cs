using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Linq;
using System.Data.SqlClient;
using bookManagementSystem.config;
using System.Data;

namespace bookManagementSystem.members
{
    public class memberService
    {    
        string connectionString = db.ConnectionString;
        List<member> members = new List<member>();

        //add member
        public void AddMember()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            WriteCentered("===================================");
            WriteCentered("Type number 0 to return to menu.");
            WriteCentered("===================================");
            Console.ResetColor();
            
            string name;
            while (true)
            {
                name = ReadRequiredCenteredInput("Enter member name:", "Name is required.");
                if (name == "0") { WriteCentered("Operation cancelled."); Pause(); return; }

                if (name.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
                {
                    break;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    WriteCentered("Name must contain letters only (no numbers or symbols).");
                    Console.ResetColor();
                }
            };
            if (name == "0") { WriteCentered("Operation cancelled."); Pause(); return; }
            
            // string phonenumber = ReadRequiredCenteredInput("Enter member phone number:", "Phone number is required.");
            string phonenumber;
            while (true)
            {
                phonenumber = ReadRequiredCenteredInput("Enter member phone number:", "Phone number is required.");
                if (phonenumber == "0") { WriteCentered("Operation cancelled."); Pause(); return; }

                string digitsOnly = new string(phonenumber.Where(char.IsDigit).ToArray());

                if (digitsOnly.Length <= 8)
                {
                    break; 
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    WriteCentered("Phone number must be less than 8 digits.");
                    Console.ResetColor();
                }
            }
            DateTime borrowdate = ReadCenteredDate("Enter borrow date (yyyy-MM-dd):");
            if (borrowdate == DateTime.MinValue) { WriteCentered("Operation cancelled."); Pause(); return; }
            
            int bookid = ReadCenteredInt("Enter book ID:", "Invalid book ID!");
            if (bookid == 0) { WriteCentered("Operation cancelled."); Pause(); return; }
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    if (!BookExists(connection, bookid))
                    {
                        WriteCentered($"Book with ID {bookid} does not exist.");
                        Pause();
                        return;
                    }

                    using (SqlCommand command = new SqlCommand("addmembers", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@Name", SqlDbType.NVarChar).Value = name;
                        command.Parameters.Add("@PhoneNumber", SqlDbType.NVarChar).Value = phonenumber;
                        command.Parameters.Add("@BorrowBookDate", SqlDbType.Date).Value = borrowdate.Date;
                        command.Parameters.Add("@bookid", SqlDbType.Int).Value = bookid;

                        int result = command.ExecuteNonQuery();

                        Console.ForegroundColor = result > 0 ? ConsoleColor.Green : ConsoleColor.Red;
                        WriteCentered(result > 0
                            ? "Member updated successfully."
                            : "Failed to update member. Member may not exist.");
                        Console.ResetColor();
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database error while adding member:");
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error while adding member:");
                Console.WriteLine(ex.Message);
            }
            Pause();
        }
        //update member
        public void UpdateMember()
        {
             
          
            ViewMembers();
            WriteCentered("Update Member Information:\n");
            WriteCentered("Press Enter to keep the current value and move to the next field.....");
            Console.WriteLine("Enter member ID to update (or 0 to cancel):");
            if (!int.TryParse(Console.ReadLine(), out int memberId))
            {
                Console.WriteLine("Invalid member ID.");
                Pause();
                return;
            }
            if (memberId == 0) return;

            try
            {
                using(SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string currentName;
                    string currentPhoneNumber;
                    DateTime currentBorrowDate;
                    DateTime? currentReturnDate;
                    int currentBookId;

                    using (SqlCommand readCommand = new SqlCommand(
                        "SELECT [name], [phoneNumber], [BorrowBookDate], [ReturnBookDate], [bookid] FROM members WHERE memberid = @memberid",
                        connection))
                    {
                        readCommand.Parameters.Add("@memberid", SqlDbType.Int).Value = memberId;

                        using (SqlDataReader reader = readCommand.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                Console.WriteLine($"Member with ID {memberId} does not exist.");
                                Pause();
                                return;
                            }

                            currentName = Convert.ToString(reader["name"]) ?? string.Empty;
                            currentPhoneNumber = Convert.ToString(reader["phoneNumber"]) ?? string.Empty;
                            currentBorrowDate = Convert.ToDateTime(reader["BorrowBookDate"]);
                            currentReturnDate = reader["ReturnBookDate"] == DBNull.Value
                                ? null
                                : Convert.ToDateTime(reader["ReturnBookDate"]);
                            currentBookId = Convert.ToInt32(reader["bookid"]);
                        }
                    }

                    string updatedName = currentName;
                    string updatedPhoneNumber = currentPhoneNumber;
                    DateTime updatedBorrowDate = currentBorrowDate;
                    DateTime? updatedReturnDate = currentReturnDate;
                    int updatedBookId = currentBookId;

                    while (true)
                    {
                        Console.WriteLine($"Current name: {currentName}");
                        Console.Write("Enter new member name (press Enter to keep current): ");
                        string? nameInput = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(nameInput))
                        {
                            break;
                        }

                        updatedName = nameInput.Trim();
                        break;
                    }

                    while (true)
                    {
                        Console.WriteLine($"Current phone number: {currentPhoneNumber}");
                        Console.Write("Enter new member phone number (press Enter to keep current): ");
                        string? phoneNumberInput = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(phoneNumberInput))
                        {
                            break;
                        }

                        updatedPhoneNumber = phoneNumberInput.Trim();
                        break;
                    }

                    while (true)
                    {
                        Console.WriteLine($"Current borrow date: {currentBorrowDate:yyyy-MM-dd}");
                        Console.Write("Enter new borrow book date (yyyy-MM-dd, press Enter to keep current): ");
                        string? borrowDateInput = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(borrowDateInput))
                        {
                            break;
                        }

                        if (DateTime.TryParse(borrowDateInput, out DateTime parsedBorrowDate))
                        {
                            updatedBorrowDate = parsedBorrowDate;
                            break;
                        }

                        Console.WriteLine("Invalid date format! Use yyyy-MM-dd.");
                    }

                    while (true)
                    {
                        string currentReturnDateText = currentReturnDate?.ToString("yyyy-MM-dd") ?? "none";
                        Console.WriteLine($"Current return date: {currentReturnDateText}");
                        Console.Write("Enter new return book date (yyyy-MM-dd), type clear, or press Enter to keep current: ");
                        string? returnDateInput = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(returnDateInput))
                        {
                            break;
                        }

                        if (returnDateInput.Trim().Equals("clear", StringComparison.OrdinalIgnoreCase))
                        {
                            updatedReturnDate = null;
                            break;
                        }
                        else if (DateTime.TryParse(returnDateInput, out DateTime parsedReturnDate))
                        {
                            updatedReturnDate = parsedReturnDate;
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid date format! Use yyyy-MM-dd.");
                        }
                    }

                    while (true)
                    {
                        Console.WriteLine($"Current book ID: {currentBookId}");
                        Console.Write("Enter new book ID (press Enter to keep current): ");
                        string? bookIdInput = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(bookIdInput))
                        {
                            break;
                        }

                        if (!int.TryParse(bookIdInput, out int parsedBookId))
                        {
                            Console.WriteLine("Invalid book ID!");
                            continue;
                        }

                        if (!BookExists(connection, parsedBookId))
                        {
                            Console.WriteLine($"Book with ID {parsedBookId} does not exist.");
                            continue;
                        }

                        updatedBookId = parsedBookId;
                        break;
                    }

                    using(SqlCommand command = new SqlCommand(
                        @"UPDATE members
                          SET name = @Name,
                              phoneNumber = @PhoneNumber,
                              BorrowBookDate = @BorrowBookDate,
                              ReturnBookDate = @ReturnBookDate,
                              bookid = @bookid
                          WHERE memberid = @MemberId",
                        connection))
                    {
                        command.Parameters.Add("@MemberId", SqlDbType.Int).Value = memberId;
                        command.Parameters.Add("@Name", SqlDbType.NVarChar).Value = updatedName;
                        command.Parameters.Add("@PhoneNumber", SqlDbType.NVarChar).Value = updatedPhoneNumber;
                        command.Parameters.Add("@BorrowBookDate", SqlDbType.Date).Value = updatedBorrowDate.Date;
                        command.Parameters.Add("@ReturnBookDate", SqlDbType.Date).Value =
                            updatedReturnDate.HasValue ? updatedReturnDate.Value.Date : DBNull.Value;
                        command.Parameters.Add("@bookid", SqlDbType.Int).Value = updatedBookId;

                       int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            WriteCentered("Member updated successfully.");
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            WriteCentered("Failed to update member. Member may not exist.");
                        }

                        Console.ResetColor();
                    }
                }
            }
            catch(SqlException ex)
            {
                Console.WriteLine("Database error while updating member:");
                Console.WriteLine(ex.Message);
            }
            catch(Exception ex)
            {
                Console.WriteLine("Unexpected error while updating member:");
                Console.WriteLine(ex.Message);
            }

            Pause();
        }
        // delete member
        public void RemoveMember()
        {
            
            ViewMembers();
            int memberid;
            Console.WriteLine("Enter member ID to remove (or 0 to cancel):");
            while (!int.TryParse(Console.ReadLine(), out memberid))
            {
                Console.WriteLine("Invalid input. Please enter a valid member ID (or 0 to cancel):");
            }
            if (memberid == 0) return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Check if member has unreturned books
                    using (SqlCommand checkCommand = new SqlCommand("SELECT ReturnBookDate, BorrowBookDate FROM members WHERE memberid = @MemberId", connection))
                    {
                        checkCommand.Parameters.Add("@MemberId", SqlDbType.Int).Value = memberid;
                        using (SqlDataReader reader = checkCommand.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                if (reader["BorrowBookDate"] != DBNull.Value && reader["ReturnBookDate"] == DBNull.Value)
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Cannot remove member: They have an unreturned book.");
                                    Console.ResetColor();
                                    Pause();
                                    return;
                                }
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Failed to remove member. Member does not exist.");
                                Console.ResetColor();
                                Pause();
                                return;
                            }
                        }
                    }

                    using(SqlCommand command = new SqlCommand("deletemember", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@MemberId", SqlDbType.Int).Value = memberid;

                        int result = command.ExecuteNonQuery();
                        Console.WriteLine(result > 0
                            ? "Member removed successfully."
                            : "Failed to remove member.");
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database error while removing member:");
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error while removing member:");
                Console.WriteLine(ex.Message);
            }

            Pause();
        }

        public void ViewMembers()
        {
            try
            {
                List<string[]> rows = new List<string[]>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("SELECT * FROM members", connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string borrowDateText = "none";
                                DateTime borrowDate = DateTime.MinValue;
                                if (reader["BorrowBookDate"] != DBNull.Value)
                                {
                                    borrowDate = Convert.ToDateTime(reader["BorrowBookDate"]);
                                    borrowDateText = borrowDate.ToString("yyyy-MM-dd");
                                }

                                string returnDateText = "none";
                                string status = "";

                                if (reader["ReturnBookDate"] != DBNull.Value)
                                {
                                    DateTime returnDate = Convert.ToDateTime(reader["ReturnBookDate"]);
                                    returnDateText = returnDate.ToString("yyyy-MM-dd");

                                    // borrowing maximun 30 days, after that it's late return
                                    if (borrowDate != DateTime.MinValue && (returnDate - borrowDate).TotalDays >= 30)
                                    {
                                        status = "Return Late";
                                    }
                                    else
                                    {
                                        status = "Returned";
                                    }
                                }
                                else
                                {
                                    if (borrowDate != DateTime.MinValue)
                                    {
                                        if ((DateTime.Now - borrowDate).TotalDays > 30)
                                        {
                                            status = "Overdue";
                                        }
                                        else
                                        {
                                            status = "Borrowing";
                                        }
                                    }
                                    else
                                    {
                                        status = "Unknown";
                                    }
                                }

                                rows.Add(new[]
                                {
                                    Convert.ToString(reader["memberid"]) ?? "N/A",
                                    Convert.ToString(reader["name"]) ?? string.Empty,
                                    Convert.ToString(reader["phoneNumber"]) ?? string.Empty,
                                    borrowDateText,
                                    returnDateText,
                                    Convert.ToString(reader["bookid"]) ?? "none",
                                    status
                                });
                            }
                        }
                    }
                }

                if (rows.Count == 0)
                {
                    WriteCentered("No members found.");
                    Pause();
                    return;
                }

                string[] headers = { "ID", "Name", "Phone Number", "Borrow Date", "Return Date", "Book ID", "Status" };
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

                string border = "+" + string.Join("+", widths.Select(width => new string('-', width + 2))) + "+";

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine();
                WriteCentered("MEMBER DIRECTORY");
                Console.ResetColor();
                WriteCentered(border);
                Console.ForegroundColor = ConsoleColor.Yellow;
                WriteCentered("| " + string.Join(" | ", headers.Select((header, index) => header.PadRight(widths[index]))) + " |");
                Console.ResetColor();
                WriteCentered(border);

                foreach (string[] row in rows)
                {
                    WriteCentered("| " + string.Join(" | ", row.Select((cell, index) => cell.PadRight(widths[index]))) + " |");
                }
                WriteCentered(border);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database error while retrieving members:");
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error while retrieving members:");
                Console.WriteLine(ex.Message);
            }

            Pause();
        }
        public void ManageMembers()
        {

            while (true)
            {
                SafeClearConsole();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n\n");
                WriteCentered(" |=============Member Management===============|\n\n");
                Console.ResetColor();
                WriteCentered("|          1. Add Member                      |\n");
                WriteCentered("|          2. Update Member                   |\n");
                WriteCentered("|          3. Remove Member                   |\n");
                WriteCentered("|          4. View Members                    |\n");
                WriteCentered("|          0. Back to Main Menu               |\n");
                WriteCentered("|          Enter your choice:                 |\n");
                Console.ForegroundColor = ConsoleColor.Cyan;
                WriteCentered(" |=============================================|\n\n");
                Console.ResetColor();

                if (!int.TryParse(Console.ReadLine(), out int memberOption))
                {
                    WriteCentered("Invalid input. Please enter a number.");
                    Pause();
                    continue;
                }
                switch (memberOption)
                {
                    case 1:
                        SafeClearConsole();
                        AddMember();
                        break;
                    case 2:
                        SafeClearConsole();
                        UpdateMember();
                        break;
                    case 3:
                        SafeClearConsole();
                        RemoveMember();
                        break;
                    case 4:
                        SafeClearConsole();
                        ViewMembers();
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
        private static bool BookExists(SqlConnection connection, int bookId)
        {
            using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM book WHERE bookid = @bookid", connection))
            {
                command.Parameters.Add("@bookid", SqlDbType.Int).Value = bookId;
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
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
                // Ignore console-clear failures in redirected or unsupported terminals.
            }
        }
        private static void Pause()
        {
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }
        public static void WriteCentered(string text)
        {
            int windowWidth = Console.WindowWidth;
            int textLength = text.Length;
            int spaces = Math.Max(0, (windowWidth - textLength) / 2);
            Console.WriteLine(new string(' ', spaces) + text);
        }
        private static string? ReadCenteredInput(string prompt)
        {
            WriteCentered(prompt);

            int windowWidth = Console.WindowWidth;
            int inputWidth = Math.Max(prompt.Length, 20);
            int left = Math.Max(0, (windowWidth - inputWidth) / 2);

            Console.SetCursorPosition(left, Console.CursorTop);
            return Console.ReadLine();
        }
        private static string ReadRequiredCenteredInput(string prompt, string validationMessage)
        {
            while (true)
            {
                string? input = ReadCenteredInput(prompt);
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                WriteCentered(validationMessage);
            }
        }
        private static DateTime ReadCenteredDate(string prompt)
        {
            while (true)
            {
                string? input = ReadCenteredInput(prompt);
                if (input == "0") return DateTime.MinValue;
                if (DateTime.TryParse(input, out DateTime value))
                {
                    return value;
                }

                WriteCentered("Invalid date format! Use yyyy-MM-dd (or '0' to cancel).");
            }
        }
        private static int ReadCenteredInt(string prompt, string validationMessage)
        {
            while (true)
            {
                string? input = ReadCenteredInput(prompt);
                if (input == "0") return 0;
                if (int.TryParse(input, out int value))
                {
                    return value;
                }

                WriteCentered(validationMessage);
            }
        }
    }
}
