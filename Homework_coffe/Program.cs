using System;
using System.Data;
using Microsoft.Data.SqlClient;

class CoffeeShopApp
{
    static string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CoffeeShop;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
    static SqlConnection connection = null;

    static void Main()
    {
        // Заполняем таблицу данными при первом запуске
        FillCoffeeTable();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== МАГАЗИН КОФЕ ===");
            Console.WriteLine("1. Подключиться к базе данных");
            Console.WriteLine("2. Отключиться от базы данных");
            Console.WriteLine("3. Просмотр информации о кофе");
            Console.WriteLine("4. Статистика и аналитика");
            Console.WriteLine("5. Выход");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ConnectToDatabase();
                    break;
                case "2":
                    DisconnectFromDatabase();
                    break;
                case "3":
                    if (CheckConnection()) ViewCoffeeInfoMenu();
                    break;
                case "4":
                    if (CheckConnection()) StatisticsMenu();
                    break;
                case "5":
                    DisconnectFromDatabase();
                    return;
                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }

    // ЗАДАНИЕ 2: Подключение/отключение от БД
    static void ConnectToDatabase()
    {
        try
        {
            if (connection != null && connection.State == ConnectionState.Open)
            {
                Console.WriteLine("Уже подключено к базе данных!");
                return;
            }

            connection = new SqlConnection(connectionString);
            connection.Open();
            Console.WriteLine("Успешное подключение к базе данных 'Магазин Кофе'!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка подключения: {ex.Message}");
            connection = null;
        }
    }

    static void DisconnectFromDatabase()
    {
        if (connection != null && connection.State == ConnectionState.Open)
        {
            connection.Close();
            Console.WriteLine("Отключение от базы данных выполнено успешно!");
        }
        else
        {
            Console.WriteLine("Нет активного подключения к базе данных.");
        }
        connection = null;
    }

    static bool CheckConnection()
    {
        if (connection == null || connection.State != ConnectionState.Open)
        {
            Console.WriteLine("Сначала подключитесь к базе данных!");
            return false;
        }
        return true;
    }

    // Заполнение таблицы данными 
    static void FillCoffeeTable()
    {
        try
        {
            using (var tempConnection = new SqlConnection(connectionString))
            {
                tempConnection.Open();

                // Очищаем таблицу перед заполнением
                string clearTable = "DELETE FROM Coffee";
                new SqlCommand(clearTable, tempConnection).ExecuteNonQuery();

                
                string[] insertCommands = {
                    "INSERT INTO Coffee (Name, Country, Type, Description, WeightInGrams, CostPrice) VALUES ('Colombian Supremo', 'Colombia', 'Arabica', 'Rich and well-balanced with notes of caramel and nuts', 250, 12.50)",
                    "INSERT INTO Coffee (Name, Country, Type, Description, WeightInGrams, CostPrice) VALUES ('Ethiopian Yirgacheffe', 'Ethiopia', 'Arabica', 'Floral and tea-like with citrus notes', 200, 15.75)",
                    "INSERT INTO Coffee (Name, Country, Type, Description, WeightInGrams, CostPrice) VALUES ('Vietnamese Robusta', 'Vietnam', 'Robusta', 'Strong and bold with chocolate notes', 500, 8.25)",
                    "INSERT INTO Coffee (Name, Country, Type, Description, WeightInGrams, CostPrice) VALUES ('Italian Espresso Blend', 'Italy', 'Blend', 'Dark roast blend perfect for espresso', 1000, 22.00)",
                    "INSERT INTO Coffee (Name, Country, Type, Description, WeightInGrams, CostPrice) VALUES ('Brazilian Santos', 'Brazil', 'Arabica', 'Smooth and nutty with low acidity', 300, 10.50)",
                    "INSERT INTO Coffee (Name, Country, Type, Description, WeightInGrams, CostPrice) VALUES ('Ugandan Robusta', 'Uganda', 'Robusta', 'Earth flavor with hints of dark chocolate', 150, 9.80)",
                    "INSERT INTO Coffee (Name, Country, Type, Description, WeightInGrams, CostPrice) VALUES ('Breakfast Blend', 'Multiple', 'Blend', 'Light roast blend for morning coffee', 450, 18.50)",
                    "INSERT INTO Coffee (Name, Country, Type, Description, WeightInGrams, CostPrice) VALUES ('Kenya AA', 'Kenya', 'Arabica', 'Bright acidity with berry and wine notes', 180, 16.25)",
                    "INSERT INTO Coffee (Name, Country, Type, Description, WeightInGrams, CostPrice) VALUES ('Indian Monsooned Malabar', 'India', 'Arabica', 'Low acidity with spicy and earthy notes', 220, 13.40)",
                    "INSERT INTO Coffee (Name, Country, Type, Description, WeightInGrams, CostPrice) VALUES ('French Roast Blend', 'France', 'Blend', 'Very dark roast with smoky flavor', 350, 20.75)"
                };

                foreach (string commandText in insertCommands)
                {
                    new SqlCommand(commandText, tempConnection).ExecuteNonQuery();
                }

                Console.WriteLine("Таблица с кофе успешно заполнена данными!");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при заполнении таблицы: {ex.Message}");
        }
    }

    // ЗАДАНИЕ 3: Просмотр информации о кофе
    static void ViewCoffeeInfoMenu()
    {
        Console.Clear();
        Console.WriteLine("=== ПРОСМОТР ИНФОРМАЦИИ О КОФЕ ===");
        Console.WriteLine("1. Вся информация о кофе");
        Console.WriteLine("2. Названия всех сортов кофе");
        Console.WriteLine("3. Все кофе вида Арабика");
        Console.WriteLine("4. Все кофе вида Робуста");
        Console.WriteLine("5. Все купажи/бленды");
        Console.WriteLine("6. Сорта с количеством ≤ 200 грамм");
        Console.Write("Выберите: ");

        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                DisplayAllCoffee();
                break;
            case "2":
                DisplayAllCoffeeNames();
                break;
            case "3":
                DisplayCoffeeByType("Arabica");
                break;
            case "4":
                DisplayCoffeeByType("Robusta");
                break;
            case "5":
                DisplayCoffeeByType("Blend");
                break;
            case "6":
                DisplayLowStockCoffee();
                break;
            default:
                Console.WriteLine("Неверный выбор!");
                break;
        }
    }

    static void DisplayAllCoffee()
    {
        string query = "SELECT * FROM Coffee";
        SqlCommand command = new SqlCommand(query, connection);

        using (SqlDataReader reader = command.ExecuteReader())
        {
            Console.WriteLine("\n=== ВСЯ ИНФОРМАЦИЯ О КОФЕ ===");
            while (reader.Read())
            {
                Console.WriteLine($"ID: {reader["Id"]}");
                Console.WriteLine($"Название: {reader["Name"]}");
                Console.WriteLine($"Страна: {reader["Country"]}");
                Console.WriteLine($"Тип: {reader["Type"]}");
                Console.WriteLine($"Описание: {reader["Description"]}");
                Console.WriteLine($"Вес: {reader["WeightInGrams"]}г");
                Console.WriteLine($"Себестоимость: ${reader["CostPrice"]}");
                Console.WriteLine("---");
            }
        }
    }

    static void DisplayAllCoffeeNames()
    {
        string query = "SELECT Name FROM Coffee";
        SqlCommand command = new SqlCommand(query, connection);

        using (SqlDataReader reader = command.ExecuteReader())
        {
            Console.WriteLine("\n=== НАЗВАНИЯ ВСЕХ СОРТОВ КОФЕ ===");
            while (reader.Read())
            {
                Console.WriteLine(reader["Name"]);
            }
        }
    }

    static void DisplayCoffeeByType(string type)
    {
        string query = "SELECT Name, Country, WeightInGrams, CostPrice FROM Coffee WHERE Type = @Type";
        SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Type", type);

        string typeName = type switch
        {
            "Arabica" => "Арабика",
            "Robusta" => "Робуста",
            "Blend" => "Купажи/Бленды",
            _ => type
        };

        using (SqlDataReader reader = command.ExecuteReader())
        {
            Console.WriteLine($"\n=== ВСЕ КОФЕ ВИДА {typeName.ToUpper()} ===");
            while (reader.Read())
            {
                Console.WriteLine($"Название: {reader["Name"]}, Страна: {reader["Country"]}, Вес: {reader["WeightInGrams"]}г, Себестоимость: ${reader["CostPrice"]}");
            }
        }
    }

    static void DisplayLowStockCoffee()
    {
        string query = "SELECT Name, WeightInGrams FROM Coffee WHERE WeightInGrams <= 200 ORDER BY WeightInGrams";
        SqlCommand command = new SqlCommand(query, connection);

        using (SqlDataReader reader = command.ExecuteReader())
        {
            Console.WriteLine("\n=== СОРТА С КОЛИЧЕСТВОМ ≤ 200 ГРАММ ===");
            while (reader.Read())
            {
                Console.WriteLine($"Название: {reader["Name"]}, Количество: {reader["WeightInGrams"]}г");
            }
        }
    }

    // ЗАДАНИЕ 4: Статистика и аналитика
    static void StatisticsMenu()
    {
        Console.Clear();
        Console.WriteLine("=== СТАТИСТИКА И АНАЛИТИКА ===");
        Console.WriteLine("1. Минимальная себестоимость");
        Console.WriteLine("2. Максимальная себестоимость");
        Console.WriteLine("3. Средняя себестоимость");
        Console.WriteLine("4. Количество сортов с минимальной себестоимостью");
        Console.WriteLine("5. Количество сортов с максимальной себестоимостью");
        Console.WriteLine("6. Количество по типам кофе");
        Console.Write("Выберите: ");

        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                ShowMinCost();
                break;
            case "2":
                ShowMaxCost();
                break;
            case "3":
                ShowAvgCost();
                break;
            case "4":
                ShowCountWithMinCost();
                break;
            case "5":
                ShowCountWithMaxCost();
                break;
            case "6":
                ShowCountByType();
                break;
            default:
                Console.WriteLine("Неверный выбор!");
                break;
        }
    }

    static void ShowMinCost()
    {
        string query = "SELECT MIN(CostPrice) as MinCost FROM Coffee";
        SqlCommand command = new SqlCommand(query, connection);
        decimal minCost = Convert.ToDecimal(command.ExecuteScalar());
        Console.WriteLine($"Минимальная себестоимость: ${minCost:F2}");
    }

    static void ShowMaxCost()
    {
        string query = "SELECT MAX(CostPrice) as MaxCost FROM Coffee";
        SqlCommand command = new SqlCommand(query, connection);
        decimal maxCost = Convert.ToDecimal(command.ExecuteScalar());
        Console.WriteLine($"Максимальная себестоимость: ${maxCost:F2}");
    }

    static void ShowAvgCost()
    {
        string query = "SELECT AVG(CostPrice) as AvgCost FROM Coffee";
        SqlCommand command = new SqlCommand(query, connection);
        decimal avgCost = Convert.ToDecimal(command.ExecuteScalar());
        Console.WriteLine($"Средняя себестоимость: ${avgCost:F2}");
    }

    static void ShowCountWithMinCost()
    {
        string query = @"
            SELECT COUNT(*) as Count 
            FROM Coffee 
            WHERE CostPrice = (SELECT MIN(CostPrice) FROM Coffee)";

        SqlCommand command = new SqlCommand(query, connection);
        int count = (int)command.ExecuteScalar();
        Console.WriteLine($"Количество сортов с минимальной себестоимостью: {count}");
    }

    static void ShowCountWithMaxCost()
    {
        string query = @"
            SELECT COUNT(*) as Count 
            FROM Coffee 
            WHERE CostPrice = (SELECT MAX(CostPrice) FROM Coffee)";

        SqlCommand command = new SqlCommand(query, connection);
        int count = (int)command.ExecuteScalar();
        Console.WriteLine($"Количество сортов с максимальной себестоимостью: {count}");
    }

    static void ShowCountByType()
    {
        string query = @"
            SELECT Type, COUNT(*) as Count 
            FROM Coffee 
            GROUP BY Type";

        SqlCommand command = new SqlCommand(query, connection);

        using (SqlDataReader reader = command.ExecuteReader())
        {
            Console.WriteLine("\n=== КОЛИЧЕСТВО ПО ТИПАМ КОФЕ ===");
            while (reader.Read())
            {
                string typeName = reader["Type"].ToString() switch
                {
                    "Arabica" => "Арабика",
                    "Robusta" => "Робуста",
                    "Blend" => "Купажи/Бленды",
                    _ => reader["Type"].ToString()
                };

                Console.WriteLine($"{typeName}: {reader["Count"]} сортов");
            }
        }
    }
}