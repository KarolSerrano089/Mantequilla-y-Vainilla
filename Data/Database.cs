using Microsoft.Data.Sqlite;
using Proyecto_Final_UD2_KarolSerranoMartín.Models;
using System.IO;

namespace Proyecto_Final_UD2_KarolSerranoMartín.Data;

public static class Database
{
    // La BD (tienda.db) se copia junto al .exe 
    private static readonly string DbPath =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tienda.db");

    private static string ConnectionString => $"Data Source={DbPath};Foreign Keys=True";

    // Crea las tablas si no existen e inserta datos de ejemplo la primera vez
    public static void Initialize()
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using (var command = connection.CreateCommand())
        {
            command.CommandText = """
                PRAGMA foreign_keys = ON;

                CREATE TABLE IF NOT EXISTS Categorias (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre TEXT NOT NULL UNIQUE,
                    Descripcion TEXT
                );

                CREATE TABLE IF NOT EXISTS Productos (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre TEXT NOT NULL,
                    Descripcion TEXT,
                    Precio REAL NOT NULL CHECK (Precio >= 0),
                    Stock INTEGER NOT NULL CHECK (Stock >= 0),
                    Disponible INTEGER NOT NULL DEFAULT 1,
                    CategoriaId INTEGER NOT NULL,
                    FOREIGN KEY (CategoriaId) REFERENCES Categorias(Id)
                        ON UPDATE CASCADE ON DELETE RESTRICT
                );
                """;
            command.ExecuteNonQuery();
        }

        // Solo se insertan datos de ejemplo si la tabla de categorías está vacía
        using var count = connection.CreateCommand();
        count.CommandText = "SELECT COUNT(*) FROM Categorias;";
        var categoryCount = Convert.ToInt32(count.ExecuteScalar());

        if (categoryCount == 0)
        {
            using var seed = connection.CreateCommand();
            seed.CommandText = """
                INSERT INTO Categorias (Nombre, Descripcion) VALUES
                ('Tartas', 'Tartas caseras y por encargo'),
                ('Galletas', 'Galletas artesanales'),
                ('Bollería', 'Bollería recién horneada'),
                ('Chocolates', 'Dulces y elaboraciones de chocolate');

                INSERT INTO Productos (Nombre, Descripcion, Precio, Stock, Disponible, CategoriaId)
                SELECT 'Tarta de queso', 'Tarta cremosa casera', 18.00, 5, 1, Id
                FROM Categorias WHERE Nombre = 'Tartas';

                INSERT INTO Productos (Nombre, Descripcion, Precio, Stock, Disponible, CategoriaId)
                SELECT 'Cookies', 'Galletas con chips de chocolate', 2.50, 20, 1, Id
                FROM Categorias WHERE Nombre = 'Galletas';

                INSERT INTO Productos (Nombre, Descripcion, Precio, Stock, Disponible, CategoriaId)
                SELECT 'Croissant', 'Croissant de mantequilla', 1.80, 12, 1, Id
                FROM Categorias WHERE Nombre = 'Bollería';
                """;
            seed.ExecuteNonQuery();
        }
    }

    // Obtener categorías filtradas por nombre
    public static List<Category> GetCategories(string search = "")
    {
        var result = new List<Category>();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Nombre, COALESCE(Descripcion, '')
            FROM Categorias
            WHERE Nombre LIKE $search
            ORDER BY Nombre;
            """;
        command.Parameters.AddWithValue("$search", $"%{search}%");

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Category
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.GetString(2)
            });
        }
        return result;
    }

    // Obtener productos filtrados por nombre y, opcionalmente, por categoría seleccionada
    public static List<Product> GetProducts(string search = "", int? categoryId = null)
    {
        var result = new List<Product>();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT p.Id, p.Nombre, COALESCE(p.Descripcion, ''), p.Precio,
                   p.Stock, p.Disponible, p.CategoriaId, c.Nombre
            FROM Productos p
            INNER JOIN Categorias c ON c.Id = p.CategoriaId
            WHERE p.Nombre LIKE $search
              AND ($categoryId IS NULL OR p.CategoriaId = $categoryId)
            ORDER BY p.Nombre;
            """;
        command.Parameters.AddWithValue("$search", $"%{search}%");
        command.Parameters.AddWithValue("$categoryId", categoryId is null ? DBNull.Value : categoryId.Value);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Product
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.GetString(2),
                Price = Convert.ToDecimal(reader.GetDouble(3)),
                Stock = reader.GetInt32(4),
                Available = reader.GetInt32(5) == 1,
                CategoryId = reader.GetInt32(6),
                CategoryName = reader.GetString(7)
            });
        }
        return result;
    }

    // Insertar nueva categoría (Id = 0) o actualizar una existente
    public static void SaveCategory(Category category)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();

        if (category.Id == 0)
        {
            command.CommandText = """
                INSERT INTO Categorias (Nombre, Descripcion)
                VALUES ($name, $description);
                """;
        }
        else
        {
            command.CommandText = """
                UPDATE Categorias
                SET Nombre = $name, Descripcion = $description
                WHERE Id = $id;
                """;
            command.Parameters.AddWithValue("$id", category.Id);
        }

        command.Parameters.AddWithValue("$name", category.Name);
        command.Parameters.AddWithValue("$description", category.Description);
        command.ExecuteNonQuery();
    }

    // Eliminar categoría (falla si tiene productos asociados por ON DELETE RESTRICT)
    public static void DeleteCategory(int id)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Categorias WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

    // Insertar nuevo producto (Id = 0) o actualizar uno existente
    public static void SaveProduct(Product product)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();

        if (product.Id == 0)
        {
            command.CommandText = """
                INSERT INTO Productos
                    (Nombre, Descripcion, Precio, Stock, Disponible, CategoriaId)
                VALUES
                    ($name, $description, $price, $stock, $available, $categoryId);
                """;
        }
        else
        {
            command.CommandText = """
                UPDATE Productos
                SET Nombre = $name, Descripcion = $description, Precio = $price,
                    Stock = $stock, Disponible = $available, CategoriaId = $categoryId
                WHERE Id = $id;
                """;
            command.Parameters.AddWithValue("$id", product.Id);
        }

        command.Parameters.AddWithValue("$name", product.Name);
        command.Parameters.AddWithValue("$description", product.Description);
        command.Parameters.AddWithValue("$price", (double)product.Price);
        command.Parameters.AddWithValue("$stock", product.Stock);
        command.Parameters.AddWithValue("$available", product.Available ? 1 : 0);
        command.Parameters.AddWithValue("$categoryId", product.CategoryId);
        command.ExecuteNonQuery();
    }

    // Eliminar producto por Id
    public static void DeleteProduct(int id)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Productos WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
}