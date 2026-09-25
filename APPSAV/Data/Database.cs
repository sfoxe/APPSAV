using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Security.Cryptography;
using Microsoft.Data.Sqlite;
using APPSAV.Models;

namespace APPSAV.Data
{
    internal static class Database
    {
        private static string DbPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app.db");

        public static void Initialize()
        {
            var exists = File.Exists(DbPath);
            using var conn = GetConnection();
            conn.Open();

            // Improve concurrency: enable WAL and set a busy timeout so SQLite will wait
            // briefly for locks instead of failing immediately with 'database is locked'.
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "PRAGMA journal_mode = WAL;";
            cmd.ExecuteNonQuery();
            cmd.CommandText = "PRAGMA busy_timeout = 5000;";
            cmd.ExecuteNonQuery();

            // proceed with schema creation
            // SQLite DDL (used at runtime). Keep original for SQLite provider.
            // For compatibility with SQL Server tools that may parse these strings
            // during solution build, also provide an alternative T-SQL DDL and
            // apply it when the runtime provider is SQL Server.
            cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Email TEXT UNIQUE,
                FirstName TEXT,
                LastName TEXT,
                Phone TEXT,
                Address TEXT,
                PasswordHash TEXT,
                Salt TEXT,
                Role INTEGER DEFAULT 0,
                Specialization TEXT,
                IsActive INTEGER DEFAULT 1
            );";
            ExecuteNonQueryWithRetry(cmd);

            cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Tickets (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Numero TEXT,
                Title TEXT,
                Category TEXT,
                Description TEXT,
                Status TEXT,
                DateCreated TEXT,
                DateClosed TEXT,
                ClientId INTEGER,
                OrderNumber TEXT,
                OrderInfo TEXT,
                Address TEXT
            );";
            ExecuteNonQueryWithRetry(cmd);

            cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Messages (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                TicketId INTEGER,
                AuthorId INTEGER,
                Content TEXT,
                DateCreated TEXT
            );";
            ExecuteNonQueryWithRetry(cmd);

            // ensure basic superadmin exists
            cmd.CommandText = "SELECT COUNT(1) FROM Users WHERE Role >= 2";
            var count = Convert.ToInt32(cmd.ExecuteScalar());
            if (count == 0)
            {
                CreateUser(new User { Email = "superadmin@local", FirstName = "Super", LastName = "Admin", Role = 2 }, "admin123");
            }
        }

        private static SqliteConnection GetConnection()
        {
            // Use shared cache. Do not include 'Journal Mode' or 'BusyTimeout' here because
            // the ADO provider in use does not support those connection string keywords.
            // WAL and busy_timeout are applied via PRAGMA after opening the connection in Initialize().
            return new SqliteConnection($"Data Source={DbPath};Cache=Shared;Mode=ReadWriteCreate");
        }

        public static User? GetUserByEmail(string email)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Email, FirstName, LastName, Phone, Address, PasswordHash, Salt, Role, Specialization, IsActive FROM Users WHERE Email = $email";
            cmd.Parameters.AddWithValue("$email", email);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    Id = reader.IsDBNull(0) ? 0 : reader.GetInt32(0),
                    Email = reader.IsDBNull(1) ? null : reader.GetString(1),
                    FirstName = reader.IsDBNull(2) ? null : reader.GetString(2),
                    LastName = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Address = reader.IsDBNull(5) ? null : reader.GetString(5),
                    PasswordHash = reader.IsDBNull(6) ? null : reader.GetString(6),
                    Salt = reader.IsDBNull(7) ? null : reader.GetString(7),
                    Role = reader.IsDBNull(8) ? 0 : reader.GetInt32(8),
                    Specialization = reader.IsDBNull(9) ? null : reader.GetString(9),
                    IsActive = reader.IsDBNull(10) ? true : reader.GetInt32(10) == 1
                };
            }
            return null;
        }

        public static User CreateUser(User user, string password)
        {
            var saltBytes = new byte[16];
            RandomNumberGenerator.Fill(saltBytes);
            var salt = Convert.ToBase64String(saltBytes);
            var hash = HashPassword(password, salt);

            using var conn = GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO Users (Email, FirstName, LastName, Phone, Address, PasswordHash, Salt, Role, Specialization, IsActive)
                VALUES ($email,$first,$last,$phone,$addr,$hash,$salt,$role,$spec,1);";
            cmd.Parameters.AddWithValue("$email", user.Email ?? "");
            cmd.Parameters.AddWithValue("$first", user.FirstName ?? "");
            cmd.Parameters.AddWithValue("$last", user.LastName ?? "");
            cmd.Parameters.AddWithValue("$phone", user.Phone ?? "");
            cmd.Parameters.AddWithValue("$addr", user.Address ?? "");
            cmd.Parameters.AddWithValue("$hash", hash);
            cmd.Parameters.AddWithValue("$salt", salt);
            cmd.Parameters.AddWithValue("$role", user.Role);
            cmd.Parameters.AddWithValue("$spec", user.Specialization ?? "");
            ExecuteNonQueryWithRetry(cmd);

            using var idCmd = conn.CreateCommand();
            idCmd.CommandText = "SELECT last_insert_rowid()";
            var id = Convert.ToInt64(idCmd.ExecuteScalar());
            user.Id = (int)id;
            user.PasswordHash = hash;
            user.Salt = salt;
            user.IsActive = true;
            return user;
        }

        public static User? AuthenticateUser(string email, string password)
        {
            var user = GetUserByEmail(email);
            if (user == null) return null;
            if (string.IsNullOrEmpty(user.Salt) || string.IsNullOrEmpty(user.PasswordHash)) return null;
            var hash = HashPassword(password, user.Salt);
            if (hash == user.PasswordHash) return user;
            return null;
        }

        private static string HashPassword(string password, string salt)
        {
            var saltBytes = Convert.FromBase64String(salt);
            using var derive = new Rfc2898DeriveBytes(password, saltBytes, 100_000, HashAlgorithmName.SHA256);
            return Convert.ToBase64String(derive.GetBytes(32));
        }

        public static Ticket CreateTicket(Ticket ticket)
        {
            ticket.DateCreated = DateTime.UtcNow;
            ticket.Numero = Guid.NewGuid().ToString();
            using var conn = GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO Tickets (Numero, Title, Category, Description, Status, DateCreated, ClientId, OrderNumber, OrderInfo, Address)
                VALUES ($num,$title,$cat,$desc,$status,$date,$client,$ord,$ordinfo,$addr);";
            cmd.Parameters.AddWithValue("$num", ticket.Numero);
            cmd.Parameters.AddWithValue("$title", ticket.Title ?? "");
            cmd.Parameters.AddWithValue("$cat", ticket.Category ?? "");
            cmd.Parameters.AddWithValue("$desc", ticket.Description ?? "");
            cmd.Parameters.AddWithValue("$status", ticket.Status ?? "Ouvert");
            cmd.Parameters.AddWithValue("$date", ticket.DateCreated.ToString("o"));
            cmd.Parameters.AddWithValue("$client", ticket.ClientId);
            cmd.Parameters.AddWithValue("$ord", ticket.OrderNumber ?? "");
            cmd.Parameters.AddWithValue("$ordinfo", ticket.OrderInfo ?? "");
            cmd.Parameters.AddWithValue("$addr", ticket.Address ?? "");
            cmd.ExecuteNonQuery();

            using var idCmd = conn.CreateCommand();
            idCmd.CommandText = "SELECT last_insert_rowid()";
            var id = Convert.ToInt64(idCmd.ExecuteScalar());
            ticket.Id = (int)id;
            return ticket;
        }

        public static List<Ticket> GetTicketsForUser(int userId)
        {
            var list = new List<Ticket>();
            using var conn = GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Numero, Title, Category, Description, Status, DateCreated, DateClosed, ClientId, OrderNumber, OrderInfo, Address FROM Tickets WHERE ClientId = $client";
            cmd.Parameters.AddWithValue("$client", userId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(ReadTicket(reader));
            }
            return list;
        }

        public static List<Ticket> GetAllTickets()
        {
            var list = new List<Ticket>();
            using var conn = GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Numero, Title, Category, Description, Status, DateCreated, DateClosed, ClientId, OrderNumber, OrderInfo, Address FROM Tickets";
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) list.Add(ReadTicket(reader));
            return list;
        }

        private static Ticket ReadTicket(DbDataReader reader)
        {
            return new Ticket
            {
                Id = reader.IsDBNull(0) ? 0 : reader.GetInt32(0),
                Numero = reader.IsDBNull(1) ? null : reader.GetString(1),
                Title = reader.IsDBNull(2) ? null : reader.GetString(2),
                Category = reader.IsDBNull(3) ? null : reader.GetString(3),
                Description = reader.IsDBNull(4) ? null : reader.GetString(4),
                Status = reader.IsDBNull(5) ? null : reader.GetString(5),
                DateCreated = reader.IsDBNull(6) ? DateTime.MinValue : DateTime.Parse(reader.GetString(6)),
                DateClosed = reader.IsDBNull(7) ? (DateTime?)null : DateTime.Parse(reader.GetString(7)),
                ClientId = reader.IsDBNull(8) ? 0 : reader.GetInt32(8),
                OrderNumber = reader.IsDBNull(9) ? null : reader.GetString(9),
                OrderInfo = reader.IsDBNull(10) ? null : reader.GetString(10),
                Address = reader.IsDBNull(11) ? null : reader.GetString(11)
            };
        }

        public static void AddMessage(int ticketId, int authorId, string content)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Messages (TicketId, AuthorId, Content, DateCreated) VALUES ($t,$a,$c,$d)";
            cmd.Parameters.AddWithValue("$t", ticketId);
            cmd.Parameters.AddWithValue("$a", authorId);
            cmd.Parameters.AddWithValue("$c", content);
            cmd.Parameters.AddWithValue("$d", DateTime.UtcNow.ToString("o"));
            ExecuteNonQueryWithRetry(cmd);
        }

        private static void ExecuteNonQueryWithRetry(SqliteCommand cmd, int maxAttempts = 3)
        {
            int attempt = 0;
            int delayMs = 100;
            while (true)
            {
                try
                {
                    cmd.ExecuteNonQuery();
                    return;
                }
                catch (SqliteException ex) when (ex.SqliteErrorCode == 5)
                {
                    attempt++;
                    if (attempt >= maxAttempts) throw;
                    System.Threading.Thread.Sleep(delayMs);
                    delayMs *= 2;
                }
            }
        }

        public static List<APPSAV.Models.Message> GetMessagesForTicket(int ticketId)
        {
            var list = new List<APPSAV.Models.Message>();
            using var conn = GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, TicketId, AuthorId, Content, DateCreated FROM Messages WHERE TicketId = $t ORDER BY DateCreated";
            cmd.Parameters.AddWithValue("$t", ticketId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new APPSAV.Models.Message
                {
                    Id = reader.IsDBNull(0) ? 0 : reader.GetInt32(0),
                    TicketId = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                    AuthorId = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                    Content = reader.IsDBNull(3) ? null : reader.GetString(3),
                    DateCreated = reader.IsDBNull(4) ? DateTime.MinValue : DateTime.Parse(reader.GetString(4))
                });
            }
            return list;
        }

        public static void UpdateTicketStatus(int ticketId, string status)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Tickets SET Status = $s WHERE Id = $id";
            cmd.Parameters.AddWithValue("$s", status);
            cmd.Parameters.AddWithValue("$id", ticketId);
            cmd.ExecuteNonQuery();
        }

        public static List<User> GetAllUsers()
        {
            var list = new List<User>();
            using var conn = GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Email, FirstName, LastName, Phone, Address, PasswordHash, Salt, Role, Specialization, IsActive FROM Users";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new User
                {
                    Id = reader.IsDBNull(0) ? 0 : reader.GetInt32(0),
                    Email = reader.IsDBNull(1) ? null : reader.GetString(1),
                    FirstName = reader.IsDBNull(2) ? null : reader.GetString(2),
                    LastName = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Address = reader.IsDBNull(5) ? null : reader.GetString(5),
                    PasswordHash = reader.IsDBNull(6) ? null : reader.GetString(6),
                    Salt = reader.IsDBNull(7) ? null : reader.GetString(7),
                    Role = reader.IsDBNull(8) ? 0 : reader.GetInt32(8),
                    Specialization = reader.IsDBNull(9) ? null : reader.GetString(9),
                    IsActive = reader.IsDBNull(10) ? true : reader.GetInt32(10) == 1
                });
            }
            return list;
        }

        public static void UpdateUserRoleAndSpec(int userId, int role, string? specialization)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Users SET Role = $role, Specialization = $spec WHERE Id = $id";
            cmd.Parameters.AddWithValue("$role", role);
            cmd.Parameters.AddWithValue("$spec", specialization ?? string.Empty);
            cmd.Parameters.AddWithValue("$id", userId);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteUserByEmail(string email)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Users WHERE Email = $email";
            cmd.Parameters.AddWithValue("$email", email);
            cmd.ExecuteNonQuery();
        }
    }
}
