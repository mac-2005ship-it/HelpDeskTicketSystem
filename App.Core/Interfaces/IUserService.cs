using App.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces
{
    public interface IUserService
    {
        void AddUser(User user);
        void UpdateUser(User user);
        void DeleteUser(string id);
        List<User> GetAllUsers();
        User? GetUserById(string id);
        Task<List<User>> GetAllUsersAsync();
    }
}
