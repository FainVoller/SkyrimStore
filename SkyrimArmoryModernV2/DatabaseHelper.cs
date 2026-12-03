using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;

namespace SkyrimArmoryNew
{
    public class Weapon
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public int Damage { get; set; }
        public double Weight { get; set; }
        public int Value { get; set; }
        public string Description { get; set; }
    }

    public class DatabaseHelper
    {
        // Папка для БД и полный путь к файлу
        private static readonly string DatabaseFolder = @"D:\DataBase";
        private static readonly string DatabasePath = Path.Combine(DatabaseFolder, "WeaponStore.db");
        private static readonly string ConnectionString = $"Data Source={DatabasePath}";

        public DatabaseHelper()
        {
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                // Создаём папку D:\DataBase, если её нет
                if (!Directory.Exists(DatabaseFolder))
                {
                    Directory.CreateDirectory(DatabaseFolder);
                }
            }
            catch (Exception ex)
            {
                throw new IOException(
                    $"Не удалось создать папку для базы данных: {DatabaseFolder}. " +
                    $"Проверьте права доступа. {ex.Message}", ex);
            }

            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();

                var createTableCmd = connection.CreateCommand();
                createTableCmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Weapons (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Type TEXT NOT NULL,
                        Damage INTEGER NOT NULL,
                        Weight REAL NOT NULL,
                        Value INTEGER NOT NULL,
                        Description TEXT
                    )";
                createTableCmd.ExecuteNonQuery();
            }
        }

        public List<Weapon> GetAllWeapons()
        {
            var weapons = new List<Weapon>();

            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT * FROM Weapons ORDER BY Name";

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        weapons.Add(new Weapon
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Type = reader.GetString(2),
                            Damage = reader.GetInt32(3),
                            Weight = reader.GetDouble(4),
                            Value = reader.GetInt32(5),
                            Description = reader.IsDBNull(6) ? "" : reader.GetString(6)
                        });
                    }
                }
            }

            return weapons;
        }

        public void AddWeapon(Weapon weapon)
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    INSERT INTO Weapons (Name, Type, Damage, Weight, Value, Description) 
                    VALUES ($name, $type, $damage, $weight, $value, $desc)";
                command.Parameters.AddWithValue("$name", weapon.Name);
                command.Parameters.AddWithValue("$type", weapon.Type);
                command.Parameters.AddWithValue("$damage", weapon.Damage);
                command.Parameters.AddWithValue("$weight", weapon.Weight);
                command.Parameters.AddWithValue("$value", weapon.Value);
                command.Parameters.AddWithValue("$desc", weapon.Description ?? "");
                command.ExecuteNonQuery();
            }
        }

        public void UpdateWeapon(Weapon weapon)
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    UPDATE Weapons 
                    SET Name = $name, Type = $type, Damage = $damage, 
                        Weight = $weight, Value = $value, Description = $desc 
                    WHERE Id = $id";
                command.Parameters.AddWithValue("$name", weapon.Name);
                command.Parameters.AddWithValue("$type", weapon.Type);
                command.Parameters.AddWithValue("$damage", weapon.Damage);
                command.Parameters.AddWithValue("$weight", weapon.Weight);
                command.Parameters.AddWithValue("$value", weapon.Value);
                command.Parameters.AddWithValue("$desc", weapon.Description ?? "");
                command.Parameters.AddWithValue("$id", weapon.Id);
                command.ExecuteNonQuery();
            }
        }

        public void DeleteWeapon(int id)
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Weapons WHERE Id = $id";
                command.Parameters.AddWithValue("$id", id);
                command.ExecuteNonQuery();
            }
        }
    }
}