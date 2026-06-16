using App.Core.Interfaces;
using App.Core.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;

namespace App.Core.Services
{
    public class UserService : IUserService
    {
        private readonly string _connectionString;

        public UserService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["HelpDeskDB"].ConnectionString;
        }

        public void AddUser(User user)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand(
                "INSERT INTO Users(Id, Name, Email, Phone) VALUES (@Id, @Name, @Email, @Phone)", conn);
            MapParams(cmd, user);
            cmd.ExecuteNonQuery();
        }

        public void UpdateUser(User user)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand(
                "UPDATE Users SET Name=@Name, Email=@Email, Phone=@Phone WHERE Id=@Id", conn);
            MapParams(cmd, user);
            cmd.ExecuteNonQuery();
        }

        public void DeleteUser(string id)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            using SqlTransaction transaction = conn.BeginTransaction();

            try
            {
                // 1. Delete responses linked to any ticket owned by this user
                using (SqlCommand cmdResponses = new SqlCommand(
                    "DELETE FROM Responses WHERE TicketId IN (SELECT Id FROM Tickets WHERE UserId = @Id)",
                    conn, transaction))
                {
                    cmdResponses.Parameters.AddWithValue("@Id", id);
                    cmdResponses.ExecuteNonQuery();
                }

                // 2. Delete tickets owned by this user
                using (SqlCommand cmdTickets = new SqlCommand(
                    "DELETE FROM Tickets WHERE UserId = @Id",
                    conn, transaction))
                {
                    cmdTickets.Parameters.AddWithValue("@Id", id);
                    cmdTickets.ExecuteNonQuery();
                }

                // 3. Delete the user
                using (SqlCommand cmdUser = new SqlCommand(
                    "DELETE FROM Users WHERE Id = @Id",
                    conn, transaction))
                {
                    cmdUser.Parameters.AddWithValue("@Id", id);
                    cmdUser.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand("SELECT * FROM Users", conn);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read()) users.Add(ReadUser(reader));
            return users;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            List<User> users = new List<User>();
            using SqlConnection conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            using SqlCommand cmd = new SqlCommand("SELECT * FROM Users", conn);
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync()) users.Add(ReadUser(reader));
            return users;
        }

        public User? GetUserById(string id)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand("SELECT * FROM Users WHERE Id=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read()) return ReadUser(reader);
            return null;
        }

        private static void MapParams(SqlCommand cmd, User user)
        {
            cmd.Parameters.AddWithValue("@Id", user.Id);
            cmd.Parameters.AddWithValue("@Name", user.Name);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Phone", user.Phone);
        }

        private static User ReadUser(SqlDataReader reader)
        {
            User u = new User();
            u.Id = reader["Id"].ToString() ?? string.Empty;
            u.Name = reader["Name"].ToString() ?? string.Empty;
            u.Email = reader["Email"].ToString() ?? string.Empty;
            u.Phone = reader["Phone"].ToString() ?? string.Empty;
            return u;
        }
    }
}