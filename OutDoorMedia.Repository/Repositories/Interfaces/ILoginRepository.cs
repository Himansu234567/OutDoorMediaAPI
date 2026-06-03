using Dapper;
using OutDoorMedia.Model.Entities.LoginModel;
//using OutDoorMedia.Model.Responses;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutDoorMedia.Repository.Repositories.Interfaces
{
    public  interface ILoginRepository
    {

        Task<SamvadLoginResponse> samvadUsrLogin(SamvadUsrLoginRequest user);
        Task<SamvadLoginResponse> NPUsrLogin(NPUsrLoginRequest user);
        //Task<(SamvadLoginResponse User, string MenuHtml)> samvadUsrLogin(SamvadUsrLoginRequest user);
        Task<AgencyLoginResponse> SaveAgencyLogin(AgencyLoginRequest request);
        Task<AgencyLoginResponseOnlyLogin> agencyLogin(AgencyLoginRequestonlyLogin user);
        Task<IEnumerable<ALResponse>> GetAgencyLogin(int? id);
        Task<string> GetUserMenuHtmlAsync(string userId, string userTypeCd);
        Task<MenuResponse> GetUserMenuAsync(string userId, string userTypeCd);
        Task<IEnumerable<LoginTypeDto>> GetAllLoginTypeAsync();
    }
}
