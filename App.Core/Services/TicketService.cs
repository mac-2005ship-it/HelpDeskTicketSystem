using App.Core.Enums;
using App.Core.Interfaces;
using App.Core.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;

namespace App.Core.Services
{
    public class TicketService : ITicketService
    {
        private readonly string _connectionString;

        public TicketService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["HelpDeskDB"].ConnectionString;
        }

        public void AddTicket(Ticket ticket)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            string sql = "INSERT INTO Tickets(Id, UserId, Subject, Description, Status, Priority, CreatedDate) " +
                         "VALUES (@Id, @UserId, @Subject, @Description, @Status, @Priority, @CreatedDate)";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            MapParams(cmd, ticket);
            cmd.ExecuteNonQuery();
        }

        public void UpdateTicket(Ticket ticket)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            string sql = "UPDATE Tickets SET UserId=@UserId, Subject=@Subject, Description=@Description, " +
                         "Status=@Status, Priority=@Priority WHERE Id=@Id";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            MapParams(cmd, ticket);
            cmd.ExecuteNonQuery();
        }

        public void DeleteTicket(string id)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand("DELETE FROM Tickets WHERE Id=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }

        public List<Ticket> GetAllTickets()
        {
            List<Ticket> tickets = new List<Ticket>();
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            string sql = @"SELECT t.*, u.Name AS UserName
                           FROM Tickets t
                           LEFT JOIN Users u ON t.UserId = u.Id";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read()) tickets.Add(ReadTicket(reader));
            return tickets;
        }

        public async Task<List<Ticket>> GetAllTicketsAsync()
        {
            List<Ticket> tickets = new List<Ticket>();
            using SqlConnection conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            string sql = @"SELECT t.*, u.Name AS UserName
                           FROM Tickets t
                           LEFT JOIN Users u ON t.UserId = u.Id";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync()) tickets.Add(ReadTicket(reader));
            return tickets;
        }

        public Ticket? GetTicketById(string id)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            string sql = @"SELECT t.*, u.Name AS UserName
                           FROM Tickets t
                           LEFT JOIN Users u ON t.UserId = u.Id
                           WHERE t.Id=@Id";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read()) return ReadTicket(reader);
            return null;
        }

        private static void MapParams(SqlCommand cmd, Ticket ticket)
        {
            cmd.Parameters.AddWithValue("@Id", ticket.Id);
            cmd.Parameters.AddWithValue("@UserId", ticket.UserId);
            cmd.Parameters.AddWithValue("@Subject", ticket.Subject);
            cmd.Parameters.AddWithValue("@Description", ticket.Description);
            cmd.Parameters.AddWithValue("@Status", ticket.Status.ToString());
            cmd.Parameters.AddWithValue("@Priority", ticket.Priority.ToString());
            cmd.Parameters.AddWithValue("@CreatedDate", ticket.CreatedDate);
        }

        private static Ticket ReadTicket(SqlDataReader reader)
        {
            Ticket t = new Ticket();
            t.Id = reader["Id"].ToString() ?? string.Empty;
            t.UserId = reader["UserId"].ToString() ?? string.Empty;
            t.UserName = reader["UserName"].ToString() ?? string.Empty;
            t.Subject = reader["Subject"].ToString() ?? string.Empty;
            t.Description = reader["Description"].ToString() ?? string.Empty;
            t.Status = Enum.TryParse<TicketStatus>(reader["Status"].ToString(), true, out var status) ? status : TicketStatus.Open;
            t.Priority = Enum.TryParse<TicketPriority>(reader["Priority"].ToString(), true, out var priority) ? priority : TicketPriority.Medium;
            t.CreatedDate = Convert.ToDateTime(reader["CreatedDate"]);
            return t;
        }
    }
}
