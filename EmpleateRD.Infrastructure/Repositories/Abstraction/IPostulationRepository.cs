using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmpleateRD.Domain.Entities;

namespace EmpleateRD.Infrastructure.Repositories.Abstraction
{
    public interface IPostulationRepository
    {

        Task CreatePostulation(Postulation postulation);
        Task UpdatePostulation(Postulation postulation);
        Task DeletePostulation(Postulation postulation); 
        Task<Postulation?> GetPostulationById(int id);    
        Task<IEnumerable<Postulation>> GetAllPostulationByJob(int jobId);
        Task<IEnumerable<Postulation>> GetAllPostulationByCandidate(string userId);
    }
}
