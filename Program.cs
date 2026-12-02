using System;
using Microsoft.Data.Sqlite;

namespace LibraryApp
{
    class Program
    {
        private const string ConnectionString = "Data Source=library.db";

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            CreateTable();

            bool exit = false;
            while (!exit)
            {
                PrintMenu();
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": MenuAddBook();            break;
                    case "2": ShowAllBooks();           break;
                    case "3": MenuFindByAuthor();       break;
                    case "4": MenuUpdatePrice();        break;
                    case "5": MenuDeleteBook();         break;
                    case "6": MenuReportByPriceRange(); break;
                    case "7": ShowBooksSortedByYear();  break;
                    case "0": exit = true;              break;
                    default:  Console.WriteLine("Неизвестный пункт меню."); break;
                }
            }

            Console.WriteLine("Работа завершена.");
        }

        static void PrintMenu()
        {
            Console.WriteLine();
            Console.WriteLine("========== БИБЛИОТЕКА КНИГ ==========");
            Console.WriteLine("1. Добавить книгу");
            Console.WriteLine("2. Показать все книги");
            Console.WriteLine("3. Найти по автору");
            Console.WriteLine("4. Изменить цену книги");
            Console.WriteLine("5. Удалить книгу");
            Console.WriteLine("6. [Бонус] Отчёт по диапазону цен");
            Console.WriteLine("7. [Бонус] Сортировка по году");
            Console.WriteLine("0. Выход");
            Console.Write("Выбор: ");
        }

        static void CreateTable()
        {
            SqliteConnection? connection = null;
            try
            {
                connection = new SqliteConnection(ConnectionString);
                connection.Open();

                using var cmd = connection.CreateCommand();
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Books (
                        Id     INTEGER PRIMARY KEY AUTOINCREMENT,
                        Title  TEXT    NOT NULL,
                        Author TEXT,
                        Year   INTEGER,
                        Price  REAL
                    );";
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Ошибка CreateTable]: {ex.Message}");
            }
            finally
            {
                connection?.Close();
            }
        }

        static void AddBook(string title, string author, int year, double price)
        {
            SqliteConnection? connection = null;
            try
            {
                connection = new SqliteConnection(ConnectionString);
                connection.Open();

                using var cmd = connection.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO Books (Title, Author, Year, Price)
                    VALUES (@title, @author, @year, @price);";

                cmd.Parameters.AddWithValue("@title",  title);
                cmd.Parameters.AddWithValue("@author", author);
                cmd.Parameters.AddWithValue("@year",   year);
                cmd.Parameters.AddWithValue("@price",  price);

                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine($"Добавлено книг: {rows}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Ошибка AddBook]: {ex.Message}");
            }
            finally
            {
                connection?.Close();
            }
        }

        static void ShowAllBooks()
        {
            SqliteConnection? connection = null;
            try
            {
                connection = new SqliteConnection(ConnectionString);
                connection.Open();

                using var cmd = connection.CreateCommand();
                cmd.CommandText = @"
                    SELECT Id, Title, Author, Year, Price
                    FROM Books
                    ORDER BY Id;";

                using var reader = cmd.ExecuteReader();

                PrintTableHeader();
                int count = 0;
                while (reader.Read())
                {
                    PrintBookRow(reader);
                    count++;
                }
                Console.WriteLine(new string('-', 85));

                if (count == 0) Console.WriteLine("Книг пока нет.");
                else            Console.WriteLine($"Всего книг: {count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Ошибка ShowAllBooks]: {ex.Message}");
            }
            finally
            {
                connection?.Close();
            }
        }

        static void FindByAuthor(string author)
        {
            SqliteConnection? connection = null;
            try
            {
                connection = new SqliteConnection(ConnectionString);
                connection.Open();

                using var cmd = connection.CreateCommand();
                cmd.CommandText = @"
                    SELECT Id, Title, Author, Year, Price
                    FROM Books
                    WHERE Author LIKE @author
                    ORDER BY Title;";

                cmd.Parameters.AddWithValue("@author", $"%{author}%");

                using var reader = cmd.ExecuteReader();

                PrintTableHeader();
                int count = 0;
                while (reader.Read())
                {
                    PrintBookRow(reader);
                    count++;
                }
                Console.WriteLine(new string('-', 85));

                if (count == 0) Console.WriteLine("Ничего не найдено.");
                else            Console.WriteLine($"Найдено книг: {count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Ошибка FindByAuthor]: {ex.Message}");
            }
            finally
            {
                connection?.Close();
            }
        }

        static void UpdatePrice(int id, double newPrice)
        {
            SqliteConnection? connection = null;
            try
            {
                connection = new SqliteConnection(ConnectionString);
                connection.Open();

                using var cmd = connection.CreateCommand();
                cmd.CommandText = "UPDATE Books SET Price = @price WHERE Id = @id;";
                cmd.Parameters.AddWithValue("@price", newPrice);
                cmd.Parameters.AddWithValue("@id",    id);

                int rows = cmd.ExecuteNonQuery();
                if (rows > 0) Console.WriteLine($"Обновлено строк: {rows}");
                else          Console.WriteLine($"Книга с Id={id} не найдена.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Ошибка UpdatePrice]: {ex.Message}");
            }
            finally
            {
                connection?.Close();
            }
        }

        static void DeleteBook(int id)
        {
            SqliteConnection? connection = null;
            try
            {
                connection = new SqliteConnection(ConnectionString);
                connection.Open();

                using var cmd = connection.CreateCommand();
                cmd.CommandText = "DELETE FROM Books WHERE Id = @id;";
                cmd.Parameters.AddWithValue("@id", id);

                int rows = cmd.ExecuteNonQuery();
                if (rows > 0) Console.WriteLine($"Удалено строк: {rows}");
                else          Console.WriteLine($"Книга с Id={id} не найдена.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Ошибка DeleteBook]: {ex.Message}");
            }
            finally
            {
                connection?.Close();
            }
        }

        static void ReportByPriceRange(double minPrice, double maxPrice)
        {
            SqliteConnection? connection = null;
            try
            {
                connection = new SqliteConnection(ConnectionString);
                connection.Open();

                using var cmd = connection.CreateCommand();
                cmd.CommandText = @"
                    SELECT Id, Title, Author, Year, Price
                    FROM Books
                    WHERE Price BETWEEN @min AND @max
                    ORDER BY Price;";
                cmd.Parameters.AddWithValue("@min", minPrice);
                cmd.Parameters.AddWithValue("@max", maxPrice);

                using var reader = cmd.ExecuteReader();

                PrintTableHeader();
                int count = 0;
                while (reader.Read())
                {
                    PrintBookRow(reader);
                    count++;
                }
                Console.WriteLine(new string('-', 85));

                if (count == 0) Console.WriteLine("В данном диапазоне книг нет.");
                else            Console.WriteLine($"Найдено книг: {count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Ошибка ReportByPriceRange]: {ex.Message}");
            }
            finally
            {
                connection?.Close();
            }
        }

        static void ShowBooksSortedByYear()
        {
            SqliteConnection? connection = null;
            try
            {
                connection = new SqliteConnection(ConnectionString);
                connection.Open();

                using var cmd = connection.CreateCommand();
                cmd.CommandText = @"
                    SELECT Id, Title, Author, Year, Price
                    FROM Books
                    ORDER BY Year ASC;";

                using var reader = cmd.ExecuteReader();

                PrintTableHeader();
                int count = 0;
                while (reader.Read())
                {
                    PrintBookRow(reader);
                    count++;
                }
                Console.WriteLine(new string('-', 85));

                if (count == 0) Console.WriteLine("Книг пока нет.");
                else            Console.WriteLine($"Всего книг: {count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Ошибка ShowBooksSortedByYear]: {ex.Message}");
            }
            finally
            {
                connection?.Close();
            }
        }

        static void PrintTableHeader()
        {
            Console.WriteLine();
            Console.WriteLine(new string('-', 85));
            Console.WriteLine($"{"Id",-4} | {"Название",-35} | {"Автор",-20} | {"Год",-5} | {"Цена",8}");
            Console.WriteLine(new string('-', 85));
        }

        static void PrintBookRow(SqliteDataReader reader)
        {
            int    id     = reader.GetInt32(0);
            string title  = reader.GetString(1);
            string author = reader.IsDBNull(2) ? "-" : reader.GetString(2);
            string year   = reader.IsDBNull(3) ? "-" : reader.GetInt32(3).ToString();
            string price  = reader.IsDBNull(4) ? "-" : reader.GetDouble(4).ToString("F2");

            Console.WriteLine($"{id,-4} | {title,-35} | {author,-20} | {year,-5} | {price,8}");
        }

        static void MenuAddBook()
        {
            Console.Write("Название: ");
            string title = (Console.ReadLine() ?? "").Trim();
            if (title.Length == 0)
            {
                Console.WriteLine("Название не может быть пустым.");
                return;
            }

            Console.Write("Автор: ");
            string author = (Console.ReadLine() ?? "").Trim();

            Console.Write("Год: ");
            if (!int.TryParse(Console.ReadLine(), out int year))
            {
                Console.WriteLine("Неверный формат года.");
                return;
            }

            Console.Write("Цена: ");
            if (!double.TryParse(Console.ReadLine(), out double price))
            {
                Console.WriteLine("Неверный формат цены.");
                return;
            }

            AddBook(title, author, year, price);
        }

        static void MenuFindByAuthor()
        {
            Console.Write("Автор (фрагмент): ");
            string author = (Console.ReadLine() ?? "").Trim();
            if (author.Length == 0)
            {
                Console.WriteLine("Строка поиска пустая.");
                return;
            }
            FindByAuthor(author);
        }

        static void MenuUpdatePrice()
        {
            Console.Write("Id книги: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный Id.");
                return;
            }
            Console.Write("Новая цена: ");
            if (!double.TryParse(Console.ReadLine(), out double price))
            {
                Console.WriteLine("Неверная цена.");
                return;
            }
            UpdatePrice(id, price);
        }

        static void MenuDeleteBook()
        {
            Console.Write("Id книги для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный Id.");
                return;
            }
            DeleteBook(id);
        }

        static void MenuReportByPriceRange()
        {
            Console.Write("Мин. цена: ");
            if (!double.TryParse(Console.ReadLine(), out double min))
            {
                Console.WriteLine("Неверное значение.");
                return;
            }
            Console.Write("Макс. цена: ");
            if (!double.TryParse(Console.ReadLine(), out double max))
            {
                Console.WriteLine("Неверное значение.");
                return;
            }
            if (min > max) (min, max) = (max, min);
            ReportByPriceRange(min, max);
        }
    }
}