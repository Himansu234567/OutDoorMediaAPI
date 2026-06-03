using OutDoorMedia.Model.Entities.NewsPaperModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutDoorMedia.Repository.Repositories.Interfaces
{
    public interface INewsPaperRepository
    {
        Task<(IEnumerable<dynamic> recordset, int returnval)> getROList(
    string user_id,
    string fin_year,
    string np_cd,
    string action
);
        Task<PrintRoResponseDTO> GetPrintROAsync(string userId, DateTime roDate,string advt_no, string finYear);
        List<UserDeviceModel> GetUsersByNpList(List<string> npList);

    }
}
