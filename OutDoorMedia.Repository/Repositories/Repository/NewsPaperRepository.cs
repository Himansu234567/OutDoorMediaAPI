using Dapper;
using Microsoft.Data.SqlClient;
using OutDoorMedia.Model.Entities.NewsPaperModel;
using OutDoorMedia.Repository.BaseRepository;
using OutDoorMedia.Repository.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutDoorMedia.Repository.Repositories.Repository
{
    public class NewsPaperRepository : OutDoorMediaRepositoryBase, INewsPaperRepository
    {
        public NewsPaperRepository(IOutDoorMediaDBConnectionFactory OutDoorMediaDBConnectionFactory) : base(OutDoorMediaDBConnectionFactory)
        {

        }


        public async Task<(IEnumerable<dynamic> recordset, int returnval)> getROList(
    string user_id,
    string fin_year,
    string np_cd,
    string action)
        {
            var parameters = new DynamicParameters();
            parameters.Add("user_id", user_id, DbType.String, size: 5);
            parameters.Add("fin_year", fin_year, DbType.String, size: 9);
            parameters.Add("np_cd", np_cd, DbType.String, size: 6);
            parameters.Add("action", action, DbType.String, size: 10);
            parameters.Add("returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var recordset = (await Connection.QueryAsync(
                "NP_ROList",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList(); // ✅ important

            int returnval = parameters.Get<int?>("returnval") ?? 0;

            return (recordset, returnval);
        }


        public async Task<PrintRoResponseDTO> GetPrintROAsync(string userId, DateTime roDate,string advt_no, string finYear)
        {

            var parameters = new DynamicParameters();
            parameters.Add("@user_id", userId);
            parameters.Add("@ro_date", roDate);
            parameters.Add("@advt_no", advt_no);
            parameters.Add("@fin_year", finYear);

            var result = await Connection.QueryFirstOrDefaultAsync<string>(
                "NP_Print_RO",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return new PrintRoResponseDTO
            {
                WorkOrder = result
            };
        }

        public List<UserDeviceModel> GetUsersByNpList(List<string> npList)
        {
            var table = new DataTable();
            table.Columns.Add("np_cd", typeof(string));
            foreach (var item in npList)
            {
                table.Rows.Add(item);
            }

            var parameters = new DynamicParameters();
            parameters.Add("@NpList", table.AsTableValuedParameter("dbo.NpCdListType"));

            var users = Connection.Query<UserDeviceModel>(
                "dbo.GetUsersByNpCdList",
                parameters,
                commandType: CommandType.StoredProcedure
            ).ToList();

            // ✅ Trim \r\n and spaces from device token
            foreach (var user in users)
            {
                user.device_token = user.device_token?.Trim();
            }

            return users;
        }
    }
}
