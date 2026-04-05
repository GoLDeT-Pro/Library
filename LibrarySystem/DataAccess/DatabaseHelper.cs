using System;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace LibrarySystem.DataAccess
{
    internal class DatabaseHelper
    {
        private static string databasePath = Path.Combine(Application.StartupPath, "Database", "library.db");
        private static string connString = $"Data Source={databasePath};Version=3;";

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connString);
        }

        public static void InitializeDatabase()
        {
            try
            {
                string databaseFolder = Path.Combine(Application.StartupPath, "Database");
                if (!Directory.Exists(databaseFolder))
                {
                    Directory.CreateDirectory(databaseFolder);
                }

                bool isNewDatabase = !File.Exists(databasePath);

                using (var connection = GetConnection())
                {
                    connection.Open();

                    if (isNewDatabase)
                    {
                        CreateTables(connection);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации базы данных: {ex.Message}", "Ошибка");
            }
        }
         
        private static void CreateTables(SQLiteConnection connection)
        {
            string createBooksTable = @"
                create table if not exists Books (
                    Id integer primary key autoincrement,
                    Title text not null,
                    Author text not null,
                    ISBN text unique,
                    Year integer,
                    TotalCopies integer not null default 1,
                    AvailableCopies integer not null default 1
                );";

            string createReadersTable = @"
                create table if not exists Readers (
                    Id integer primary key autoincrement,
                    FullName text not null,
                    StudentId text unique,
                    Phone text,
                    Email text,
                    RegistrationDate text default CURRENT_DATE
                );";

            string createLoansTable = @"
               create table if not exists Loans (
                    Id integer primary key autoincrement,
                    BookId integer not null,
                    ReaderId integer not null,
                    LoanDate text not null,
                    DueDate text not null,
                    ReturnDate text,
                    foreign key (BookId) references Books(Id),
                    foreign key (ReaderId) references Readers(Id)
                );";

            string createFinesTable = @"
                create table if not exists Fines (
                    Id integer primary key autoincrement,
                    LoanId integer not null,
                    Amount real not null,
                    Paid integer not null default 0,
                    DateIssued text not null,
                    foreign key (LoanId) references Loans(Id)
                );";

            using (var command = new SQLiteCommand(createBooksTable, connection))
            {
                command.ExecuteNonQuery();
            }

            using (var command = new SQLiteCommand(createReadersTable, connection))
            {
                command.ExecuteNonQuery();
            }

            using (var command = new SQLiteCommand(createLoansTable, connection))
            {
                command.ExecuteNonQuery();
            }

            using (var command = new SQLiteCommand(createFinesTable, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }
}
