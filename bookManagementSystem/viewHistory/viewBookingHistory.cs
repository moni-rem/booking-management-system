using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using bookManagementSystem.config;

namespace viewHistory
{
    public class viewBookingHistory
    {
        private readonly string connectionString = db.ConnectionString;
        public void DisplayBookingHistory()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("================ View Booking History ================");
            Console.ResetColor();
            
            try
            {
                List<string[]> returnedRows = new List<string[]>();
                List<string[]> notReturnedRows = new List<string[]>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(
                    @"SELECT m.memberid,
                             m.name,
                             m.phoneNumber,
                             b.title,
                             m.BorrowBookDate,
                             m.ReturnBookDate
                      FROM members m
                      LEFT JOIN book b ON m.bookid = b.bookid
                      ORDER BY m.name", connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string[] row =
                            {
                                Convert.ToString(reader["memberid"]) ?? "N/A",
                                Convert.ToString(reader["name"]) ?? string.Empty,
                                Convert.ToString(reader["phoneNumber"]) ?? string.Empty,
                                Convert.ToString(reader["title"]) ?? "No book assigned",
                                reader["BorrowBookDate"] == DBNull.Value
                                    ? "none"
                                    : Convert.ToDateTime(reader["BorrowBookDate"]).ToString("yyyy-MM-dd"),
                                reader["ReturnBookDate"] == DBNull.Value
                                    ? "Not returned"
                                    : Convert.ToDateTime(reader["ReturnBookDate"]).ToString("yyyy-MM-dd")
                            };

                            if (reader["ReturnBookDate"] == DBNull.Value)
                            {
                                notReturnedRows.Add(row);
                            }
                            else
                            {
                                returnedRows.Add(row);
                            }
                        }
                    }
                }

                PrintSection("People Who Have Not Returned Books", notReturnedRows);
                Console.WriteLine();
                PrintSection("People Who Already Returned Books", returnedRows);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database error while fetching booking history:");
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while fetching booking history:");
                Console.WriteLine(ex.Message);
            }

            Pause();
        }

        private static void PrintSection(string title, List<string[]> rows)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(title);
            Console.ResetColor();

            if (rows.Count == 0)
            {
                Console.WriteLine("No records found.");
                return;
            }

            string[] headers = { "ID", "Name", "Phone Number", "Book Title", "Borrow Date", "Return Date" };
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

            Console.WriteLine(border);
            Console.WriteLine("| " + string.Join(" | ", headers.Select((header, index) => header.PadRight(widths[index]))) + " |");
            Console.WriteLine(border);

            foreach (string[] row in rows)
            {
                Console.WriteLine("| " + string.Join(" | ", row.Select((cell, index) => cell.PadRight(widths[index]))) + " |");
            }

            Console.WriteLine(border);
        }

        private static void Pause()
        {
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }
    }
}
