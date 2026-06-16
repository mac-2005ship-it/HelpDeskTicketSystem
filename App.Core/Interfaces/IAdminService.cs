using App.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces
{
    public interface IAdminService
    {
        void AddAdmin(Admin admin);
        void UpdateAdmin(Admin admin);
        void DeleteAdmin(string id);
        List<Admin> GetAllAdmins();
        Admin? GetAdminById(string id);
        Task<List<Admin>> GetAllAdminsAsync();
    }
}
