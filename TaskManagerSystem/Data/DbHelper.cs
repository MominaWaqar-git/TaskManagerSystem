using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using TaskManagerSystem.Models;

namespace TaskManagerSystem.Data
{
    public class DbHelper
    {
        private string connectionString = "server=localhost;database=taskdb;user=root;password=;";

        public List<TaskItem> GetTasks()
        {
            var list = new List<TaskItem>();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new MySqlCommand("SELECT * FROM tasks", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new TaskItem
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Title = reader["Title"].ToString(),
                        IsCompleted = Convert.ToBoolean(reader["IsCompleted"]),
                        DueDate = Convert.ToDateTime(reader["DueDate"])
                    });
                }
            }
            return list;
        }

        public void AddTask(TaskItem task)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new MySqlCommand("INSERT INTO tasks (Title, IsCompleted, DueDate) VALUES (@title, @status, @date)", conn);
                cmd.Parameters.AddWithValue("@title", task.Title);
                cmd.Parameters.AddWithValue("@status", task.IsCompleted);
                cmd.Parameters.AddWithValue("@date", task.DueDate);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateTask(TaskItem task)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new MySqlCommand("UPDATE tasks SET Title=@title, IsCompleted=@status, DueDate=@date WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@title", task.Title);
                cmd.Parameters.AddWithValue("@status", task.IsCompleted);
                cmd.Parameters.AddWithValue("@date", task.DueDate);
                cmd.Parameters.AddWithValue("@id", task.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteTask(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new MySqlCommand("DELETE FROM tasks WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}