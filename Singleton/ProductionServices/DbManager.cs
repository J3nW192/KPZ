using System.Globalization;
using Microsoft.Data.Sqlite;

namespace ProductionServices;

public sealed class DbManager
{
    private static readonly Lazy<DbManager> Singleton = new(() => new DbManager());
    public static DbManager Instance => Singleton.Value;

    private readonly string connectionString;

    private DbManager()
    {
        Directory.CreateDirectory(AppStorage.Root);
        connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(AppStorage.Root, "production.db")
        }.ToString();

        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS production (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                date TEXT NOT NULL,
                product TEXT NOT NULL CHECK (length(trim(product)) BETWEEN 1 AND 120),
                quantity INTEGER NOT NULL CHECK (quantity BETWEEN 1 AND 1000000000)
            );
            """;
        command.ExecuteNonQuery();
    }

    public IReadOnlyList<ProductionEntry> ReadAll()
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, date, product, quantity FROM production ORDER BY date DESC, id DESC";
        using var reader = command.ExecuteReader();

        var entries = new List<ProductionEntry>();
        while (reader.Read())
        {
            entries.Add(new ProductionEntry(
                reader.GetInt64(0),
                DateOnly.ParseExact(reader.GetString(1), "yyyy-MM-dd", CultureInfo.InvariantCulture),
                reader.GetString(2),
                reader.GetInt32(3)));
        }

        return entries;
    }

    public long Save(ProductionEntry entry)
    {
        string product = entry.Product.Trim();
        if (product.Length is 0 or > 120)
            throw new ArgumentException("Введіть назву продукції довжиною від 1 до 120 символів.", nameof(entry));
        if (entry.Quantity is < 1 or > 1_000_000_000)
            throw new ArgumentOutOfRangeException(nameof(entry), "Вкажіть кількість від 1 до 1 000 000 000.");

        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.Parameters.AddWithValue("$date", entry.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$product", product);
        command.Parameters.AddWithValue("$quantity", entry.Quantity);
        if (entry.Id == 0)
        {
            command.CommandText = """
                INSERT INTO production (date, product, quantity) VALUES ($date, $product, $quantity)
                RETURNING id
                """;
            return (long)command.ExecuteScalar()!;
        }

        command.CommandText = "UPDATE production SET date = $date, product = $product, quantity = $quantity WHERE id = $id";
        command.Parameters.AddWithValue("$id", entry.Id);
        if (command.ExecuteNonQuery() == 0)
            throw new InvalidOperationException($"Запис №{entry.Id} уже відсутній.");
        return entry.Id;
    }

    public bool Delete(long id)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM production WHERE id = $id";
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() == 1;
    }
}
