using App.Core.Interfaces;
using App.Core.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;

namespace App.Core.Services
{
    public class ResponseService : IResponseService
    {
        private readonly string _connectionString;

        public ResponseService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["HelpDeskDB"].ConnectionString;
        }

        public void AddResponse(Response response)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            string sql = "INSERT INTO Responses(Id, TicketId, AdminId, Message, ResponseDate) " +
                         "VALUES (@Id, @TicketId, @AdminId, @Message, @ResponseDate)";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            MapParams(cmd, response);
            cmd.ExecuteNonQuery();
        }

        public void UpdateResponse(Response response)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            string sql = "UPDATE Responses SET TicketId=@TicketId, AdminId=@AdminId, Message=@Message, ResponseDate=@ResponseDate WHERE Id=@Id";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            MapParams(cmd, response);
            cmd.ExecuteNonQuery();
        }

        public void DeleteResponse(string id)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand("DELETE FROM Responses WHERE Id=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }

        public List<Response> GetAllResponses()
        {
            List<Response> responses = new List<Response>();
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            string sql = @"SELECT r.*, a.Name AS AdminName, t.Subject AS TicketSubject
                           FROM Responses r
                           LEFT JOIN Admins a ON r.AdminId = a.Id
                           LEFT JOIN Tickets t ON r.TicketId = t.Id";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read()) responses.Add(ReadResponse(reader));
            return responses;
        }

        public async Task<List<Response>> GetAllResponsesAsync()
        {
            List<Response> responses = new List<Response>();
            using SqlConnection conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            string sql = @"SELECT r.*, a.Name AS AdminName, t.Subject AS TicketSubject
                           FROM Responses r
                           LEFT JOIN Admins a ON r.AdminId = a.Id
                           LEFT JOIN Tickets t ON r.TicketId = t.Id";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync()) responses.Add(ReadResponse(reader));
            return responses;
        }

        public Response? GetResponseById(string id)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            string sql = @"SELECT r.*, a.Name AS AdminName, t.Subject AS TicketSubject
                           FROM Responses r
                           LEFT JOIN Admins a ON r.AdminId = a.Id
                           LEFT JOIN Tickets t ON r.TicketId = t.Id
                           WHERE r.Id=@Id";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read()) return ReadResponse(reader);
            return null;
        }

        private static void MapParams(SqlCommand cmd, Response response)
        {
            cmd.Parameters.AddWithValue("@Id", response.Id);
            cmd.Parameters.AddWithValue("@TicketId", response.TicketId);
            cmd.Parameters.AddWithValue("@AdminId", response.AdminId);
            cmd.Parameters.AddWithValue("@Message", response.Message);
            cmd.Parameters.AddWithValue("@ResponseDate", response.ResponseDate);
        }

        private static Response ReadResponse(SqlDataReader reader)
        {
            Response r = new Response();
            r.Id = reader["Id"].ToString() ?? string.Empty;
            r.TicketId = reader["TicketId"].ToString() ?? string.Empty;
            r.AdminId = reader["AdminId"].ToString() ?? string.Empty;
            r.AdminName = reader["AdminName"].ToString() ?? string.Empty;
            r.TicketSubject = reader["TicketSubject"].ToString() ?? string.Empty;
            r.Message = reader["Message"].ToString() ?? string.Empty;
            r.ResponseDate = Convert.ToDateTime(reader["ResponseDate"]);
            return r;
        }
    }
}
