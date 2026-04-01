using System;
using System.Data.SqlClient;
using bookManagementSystem.members;
using bookManagementSystem.book;
using bookManagementSystem.config;
using viewHistory;
class Program
{
    static void Main(string[] args)
    {   
        try
        {
            string connectionString = db.ConnectionString;
            memberService memberService = new memberService();
            BookService bookService = new BookService();
            viewBookingHistory viewBookingHistory = new viewBookingHistory();
            
            while (true)
            {
                SafeClearConsole();
                WriteCentered("\n\n\n\n\n\n\n\n\n");
                Console.ForegroundColor = ConsoleColor.Cyan;
              WriteCentered("========== Book Management System ==========\n\n");
                Console.ResetColor();

              WriteCentered("1. Manage Members\n");
              WriteCentered("2. Manage Books\n");
              WriteCentered("3. View Booking History\n");
              WriteCentered("0. Exit\n");
              WriteCentered("Enter your choice: ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                WriteCentered("\n");
                WriteCentered("============================================\n\n");
                
                Console.ResetColor();
                string? input = Console.ReadLine();
                if (!int.TryParse(input, out int mainOption))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                  WriteCentered("Invalid input! Please enter to choose again.");
                    Console.ResetColor();
                    Console.ReadKey();
                    continue;
                }

                switch (mainOption)
                {
                    case 0:
                      WriteCentered("Exiting...");
                        return;
                    case 1:
                        SafeClearConsole();
                        memberService.ManageMembers();
                        break;
                    case 2:
                        bookService.ManageBooks();
                        break;
                    case 3:
                        SafeClearConsole();
                        viewBookingHistory.DisplayBookingHistory();
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        WriteCentered("Invalid option. press enter and try again!");
                        Console.ResetColor();
                        Console.ReadKey();
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Fatal error:");
            Console.WriteLine(ex);
            WaitBeforeExit();
        }
    }

    static void SafeClearConsole()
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

    static void WaitBeforeExit()
    {
        Console.WriteLine("Press Enter to exit...");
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
                if (DateTime.TryParse(input, out DateTime value))
                {
                    return value;
                }

                WriteCentered("Invalid date format! Use yyyy-MM-dd.");
            }
        }

        private static int ReadCenteredInt(string prompt, string validationMessage)
        {
            while (true)
            {
                string? input = ReadCenteredInput(prompt);
                if (int.TryParse(input, out int value))
                {
                    return value;
                }
                WriteCentered(validationMessage);
            }
        }
}

