using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace StudentDashboard.Classes
{
    public static class DatabaseHandler
    {
        private static string connectionString = "Data Source = Database/studentDashboard.db";

        public static SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection(connectionString);
            connection.Open();

            using (var pragma = connection.CreateCommand())
            {
                pragma.CommandText = "PRAGMA foreign_keys = ON;";
                pragma.ExecuteNonQuery();
            }

            return connection;
        }

        public static void AddUser(string username, string password)
        {
            using var connection = GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
            INSERT INTO Users(UserID, Username, Password)
            VALUES(null, @username, @password)";

            command.Parameters.AddWithValue("@username", username);
            command.Parameters.AddWithValue("@password", password);

            command.ExecuteNonQuery();
        }

        public static int ValidateUser(string username, string password)
        {
            using var connection = GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
            SELECT UserID
            FROM Users 
            WHERE Username = @username AND Password = @password";

            command.Parameters.AddWithValue("@username", username);
            command.Parameters.AddWithValue("@password", password);

            var result = command.ExecuteScalar();

            return result == null ? 0 : Convert.ToInt32(result);
        }

        public static List<Event> GetEventsInRange(int userId, DateTime start, DateTime end)
        {
            var events = new List<Event>();

            using var connection = GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
            SELECT * FROM Events
            WHERE UserID = @userId
            AND EventDate >= @start
            AND EventDate < @end
            ORDER BY EventDate";

            command.Parameters.AddWithValue("@userId", userId);
            // store dates in ISO format or pass DateTime directly depending on schema
            command.Parameters.AddWithValue("@start", start.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@end", end.ToString("yyyy-MM-dd"));

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                events.Add(new Event
                {
                    EventID = Convert.ToInt32(reader["EventID"]),
                    EventTitle = reader["Title"]?.ToString() ?? string.Empty,
                    EventDetails = reader["Details"]?.ToString() ?? string.Empty,
                    EventDate = DateTime.Parse(reader["EventDate"].ToString())
                });
            }

            return events;
        }

        public static void AddEvent(Event ev)
        {
            using var connection = GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"INSERT INTO Events(Title, Details, EventDate, UserID) 
            VALUES (@Title, @Details, @EventDate, @UserID)";

            command.Parameters.AddWithValue("@Title", ev.EventTitle);
            command.Parameters.AddWithValue("@Details", ev.EventDetails);
            command.Parameters.AddWithValue("@EventDate", ev.EventDate);
            command.Parameters.AddWithValue("@UserID", ev.UserID);

            command.ExecuteNonQuery();
        }

        public static List<Event> GetEvents(int userID, DateTime eventDate)
        {
            List<Event> events = new List<Event>();

            using var connection = GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = 
                "SELECT * FROM Events " +
                "WHERE UserID = @userID AND EventDate = @eventDate " +
                "ORDER BY EventDate";

            // add required parameters
            command.Parameters.AddWithValue("@userID", userID);
            command.Parameters.AddWithValue("@eventDate", eventDate.ToString("yyyy-MM-dd"));

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    events.Add(new Event
                    {
                        EventID = Convert.ToInt32(reader["EventID"]),
                        EventTitle = reader["Title"]?.ToString() ?? string.Empty,
                        EventDetails = reader["Details"]?.ToString() ?? string.Empty,
                        EventDate = DateTime.Parse(reader["EventDate"].ToString()),
                        UserID = reader["UserID"] != DBNull.Value ? Convert.ToInt32(reader["UserID"]) : 0
                    });
                }
            }
            return events;
        }

       /* public static List<Event> LoadEvents(int UserID)
        {
            List<Event> events = new List<Event>();

            using var connection = GetConnection();
            using var command = connection.CreateCommand();
            
            command.CommandText = "SELECT * FROM Events WHERE UserID = @userID ORDER BY EventDate";

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    events.Add(new Event
                    {
                        EventID = Convert.ToInt32(reader["EventID"]),
                        EventTitle = reader["Title"]?.ToString() ?? string.Empty,
                        EventDetails = reader["Details"]?.ToString() ?? string.Empty,
                        EventDate = DateTime.Parse(reader["EventDate"].ToString()),
                        UserID = reader["UserID"] != DBNull.Value ? Convert.ToInt32(reader["UserID"]) : 0
                    });

                }
            }
            return events;
        }*/

        public static void UpdateEvent(Event ev)
        {
            using var connection = GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
            UPDATE Events
            SET Title = @Title,
                Details = @Details,
                EventDate = @EventDate
            WHERE EventID = @EventID";

            command.Parameters.AddWithValue("@Title", ev.EventTitle);
            command.Parameters.AddWithValue("@Details", ev.EventDetails);
            command.Parameters.AddWithValue("@EventDate", ev.EventDate);
            command.Parameters.AddWithValue("@EventID", ev.EventID);

            command.ExecuteNonQuery();
        }

        public static void DeleteEvent(int EventID)
        {
            using var connection = GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
            DELETE FROM Events
            WHERE EventID = @EventID";

            command.Parameters.AddWithValue("@EventID", EventID);

            command.ExecuteNonQuery();
        }
    }
}
