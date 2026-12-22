using Microsoft.Data.Sqlite;

namespace SecondHandStore.Data;

public static class Database
{
    private static readonly string DbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "secondhand.db");
    public static SqliteConnection Open()
    {
        var connection = new SqliteConnection($"Data Source={DbPath}");
        connection.Open();
        return connection;
    }

    public static void Initialize()
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
        PRAGMA foreign_keys = ON;
        CREATE TABLE IF NOT EXISTS Products(
          Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Category TEXT NOT NULL,
          Size TEXT, Color TEXT, Condition TEXT, Price REAL NOT NULL, Quantity INTEGER NOT NULL,
          Material TEXT, Season TEXT, ProductType TEXT NOT NULL DEFAULT 'Одяг');
        CREATE TABLE IF NOT EXISTS Suppliers(
          Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Contact TEXT);
        CREATE TABLE IF NOT EXISTS Deliveries(
          Id INTEGER PRIMARY KEY AUTOINCREMENT, SupplierId INTEGER, DeliveryDate TEXT NOT NULL, Notes TEXT,
          FOREIGN KEY(SupplierId) REFERENCES Suppliers(Id));
        CREATE TABLE IF NOT EXISTS Customers(
          Id INTEGER PRIMARY KEY AUTOINCREMENT, FullName TEXT NOT NULL, Phone TEXT);
        CREATE TABLE IF NOT EXISTS Sales(
          Id INTEGER PRIMARY KEY AUTOINCREMENT, SaleDate TEXT NOT NULL, Total REAL NOT NULL, CustomerName TEXT);
        CREATE TABLE IF NOT EXISTS SaleItems(
          Id INTEGER PRIMARY KEY AUTOINCREMENT, SaleId INTEGER NOT NULL, ProductId INTEGER NOT NULL,
          Quantity INTEGER NOT NULL, UnitPrice REAL NOT NULL,
          FOREIGN KEY(SaleId) REFERENCES Sales(Id), FOREIGN KEY(ProductId) REFERENCES Products(Id));
        CREATE TABLE IF NOT EXISTS Discounts(
          Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Percentage REAL NOT NULL);
        """;
        cmd.ExecuteNonQuery();
    }
}
