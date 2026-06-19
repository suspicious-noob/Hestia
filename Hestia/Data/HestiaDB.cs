using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace Hestia.Data
{
    public static class HestiaDb
    {
        private static readonly string DbPath =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Hestia",
                "hestia.db"
            );

        private static readonly string ConnectionString =
            $"Data Source={DbPath}";
        

        // 🔌 Open connection (reuse this everywhere)
        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(ConnectionString);
        }

        // 🏗️ Initialize database (call once at startup)
        public static void Initialize()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DbPath)!);
            using var connection = GetConnection();
            connection.Open();

            using var cmd = connection.CreateCommand();

            // Games table
            cmd.CommandText =
            @"
            CREATE TABLE IF NOT EXISTS Games (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL
            );
            ";
            cmd.ExecuteNonQuery();

            // Tasks table
            cmd.CommandText =
            @"
            CREATE TABLE IF NOT EXISTS Tasks (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                GameId INTEGER NOT NULL,
                Name TEXT NOT NULL,
                IsDaily INTEGER NOT NULL DEFAULT 1,
                FOREIGN KEY(GameId) REFERENCES Games(Id)
            );
            ";
            cmd.ExecuteNonQuery();

            // Task completion history
            cmd.CommandText =
            @"
            CREATE TABLE IF NOT EXISTS TaskCompletion (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                TaskId INTEGER NOT NULL,
                CompletedDate TEXT NOT NULL,
                IsCompleted INTEGER NOT NULL,
                FOREIGN KEY(TaskId) REFERENCES Tasks(Id)
            );
            ";
            cmd.ExecuteNonQuery();
        }
    }
}