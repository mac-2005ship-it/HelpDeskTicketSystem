using App.Core.Interfaces;
using App.Core.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;

namespace App.Core.Services
{
    public class AdminService : IAdminService
    {
        private readonly string _connectionString;

        public AdminService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["HelpDeskDB"].ConnectionString;
        }

        public void AddAdmin(Admin admin)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand("INSERT INTO Admins(Id, Name, Email) VALUES (@Id, @Name, @Email)", conn);
            MapParams(cmd, admin);
            cmd.ExecuteNonQuery();
        }

        public void UpdateAdmin(Admin admin)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand("UPDATE Admins SET Name=@Name, Email=@Email WHERE Id=@Id", conn);
            MapParams(cmd, admin);
            cmd.ExecuteNonQuery();
        }

        public void DeleteAdmin(string id)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            using SqlTransaction transaction = conn.BeginTransaction();

            try
            {
                // 1. Delete responses posted by this admin
                using (SqlCommand cmdResponses = new SqlCommand(
                    "DELETE FROM Responses WHERE AdminId = @Id",
                    conn, transaction))
                {
                    cmdResponses.Parameters.AddWithValue("@Id", id);
                    cmdResponses.ExecuteNonQuery();
                }

                // 2. Delete the admin
                using (SqlCommand cmdAdmin = new SqlCommand(
                    "DELETE FROM Admins WHERE Id = @Id",
                    conn, transaction))
                {
                    cmdAdmin.Parameters.AddWithValue("@Id", id);
                    cmdAdmin.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public List<Admin> GetAllAdmins()
        {
            List<Admin> admins = new List<Admin>();
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand("SELECT * FROM Admins", conn);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read()) admins.Add(ReadAdmin(reader));
            return admins;
        }

        public async Task<List<Admin>> GetAllAdminsAsync()
        {
            List<Admin> admins = new List<Admin>();
            using SqlConnection conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            using SqlCommand cmd = new SqlCommand("SELECT * FROM Admins", conn);
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync()) admins.Add(ReadAdmin(reader));
            return admins;
        }

        public Admin? GetAdminById(string id)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand("SELECT * FROM Admins WHERE Id=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read()) return ReadAdmin(reader);
            return null;
        }

        private static void MapParams(SqlCommand cmd, Admin admin)
        {
            cmd.Parameters.AddWithValue("@Id", admin.Id);
            cmd.Parameters.AddWithValue("@Name", admin.Name);
            cmd.Parameters.AddWithValue("@Email", admin.Email);
        }

        private static Admin ReadAdmin(SqlDataReader reader)
        {
            Admin a = new Admin();
            a.Id = reader["Id"].ToString() ?? string.Empty;
            a.Name = reader["Name"].ToString() ?? string.Empty;
            a.Email = reader["Email"].ToString() ?? string.Empty;
            return a;
        }
    }
}