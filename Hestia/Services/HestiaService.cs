using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Hestia.Data;

namespace Hestia.Services
{
    public class HestiaService
    {
        // =========================
        // 🎮 GAME OPERATIONS
        // =========================

        public void AddGame(string name)
        {
            using var conn = HestiaDb.GetConnection();
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Games (Name) VALUES (@name)";
            cmd.Parameters.AddWithValue("@name", name);

            cmd.ExecuteNonQuery();
        }

        public List<(int Id, string Name)> GetGames()
        {
            var games = new List<(int, string)>();

            using var conn = HestiaDb.GetConnection();
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Name FROM Games";

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                games.Add((
                    reader.GetInt32(0),
                    reader.GetString(1)
                ));
            }

            return games;
        }

        // =========================
        // 📝 TASK OPERATIONS
        // =========================

        public void AddTask(int gameId, string name, bool isDaily = true)
        {
            using var conn = HestiaDb.GetConnection();
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText =
            @"
                INSERT INTO Tasks (GameId, Name, IsDaily)
                VALUES (@gameId, @name, @isDaily)
            ";

            cmd.Parameters.AddWithValue("@gameId", gameId);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@isDaily", isDaily ? 1 : 0);

            cmd.ExecuteNonQuery();
        }

        public List<(int Id, string Name, bool IsDaily)> GetTasks(int gameId)
        {
            var tasks = new List<(int, string, bool)>();

            using var conn = HestiaDb.GetConnection();
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText =
            @"
                SELECT Id, Name, IsDaily
                FROM Tasks
                WHERE GameId = @gameId
            ";

            cmd.Parameters.AddWithValue("@gameId", gameId);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                tasks.Add((
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetInt32(2) == 1
                ));
            }

            return tasks;
        }

        // =========================
        // ✅ COMPLETION OPERATIONS
        // =========================

        public void MarkTaskCompleted(int taskId, bool completed)
        {
            using var conn = HestiaDb.GetConnection();
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText =
            @"
                INSERT INTO TaskCompletion (TaskId, CompletedDate, IsCompleted)
                VALUES (@taskId, @date, @done)
            ";

            cmd.Parameters.AddWithValue("@taskId", taskId);
            cmd.Parameters.AddWithValue("@date", DateTime.UtcNow.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@done", completed ? 1 : 0);

            cmd.ExecuteNonQuery();
        }
    }
}