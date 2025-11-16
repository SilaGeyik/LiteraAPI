using LiteraAPI.Models;
using System.Collections.Generic;

namespace LiteraAPI.Repositories.Interfaces
{
    public interface IWorkRepository
    {
        IEnumerable<Work> GetAllWorks();
        Work GetWorkById(int id);
    }
}
