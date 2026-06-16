using App.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces
{
    public interface IResponseService
    {
        void AddResponse(Response response);
        void UpdateResponse(Response response);
        void DeleteResponse(string id);
        List<Response> GetAllResponses();
        Response? GetResponseById(string id);
        Task<List<Response>> GetAllResponsesAsync();
    }
}
