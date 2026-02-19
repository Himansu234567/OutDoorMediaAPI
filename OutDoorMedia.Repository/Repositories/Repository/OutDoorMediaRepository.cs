using Dapper;
using OutDoorMedia.Model.Entities;
using OutDoorMedia.Repository.BaseRepository;
using OutDoorMedia.Repository.Factory;
using OutDoorMedia.Repository.Repositories.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OutDoorMedia.Repository.Repositories.Repository
{
    public class OutDoorMediaRepository
        : OutDoorMediaRepositoryBase, IOutDoorMediaRepository
    {
        public OutDoorMediaRepository(
            IOutDoorMediaDBConnectionFactory factory)
            : base(factory)
        {
        }

        public async Task<IEnumerable<OutDoorMediaModel>> GetAll()
        {
            return await Connection.QueryAsync<OutDoorMediaModel>(
                "SELECT * FROM OutDoorMedia");
        }
    }
}
