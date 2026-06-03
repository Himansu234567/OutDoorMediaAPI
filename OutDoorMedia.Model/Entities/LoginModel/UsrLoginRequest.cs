using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutDoorMedia.Model.Entities.LoginModel
{
   
    public class SamvadUsrLoginRequest
    {
        public string? userid { get; set; }
        public string? usrpassword { get; set; }
        public string? usertypecode { get; set; }
        public string? usertypeid { get; set; }
    }
    public class NPUsrLoginRequest
    {
        public string? userid { get; set; }
        public string? usrpassword { get; set; }
        public string? device_token { get; set; }
    }

    public class AgencyLoginRequestonlyLogin
    {
        public string? userid { get; set; }
        public string? usrpassword { get; set; }
        public string? usertypecode { get; set; }
        public string? usertypeid { get; set; }
    }

    public class SamvadLoginResponse
    {
        public string? userid { get; set; }
        public string? usrpassword { get; set; }
        public string? username { get; set; }
        public string? usertypecode { get; set; }
        public string? loginusertypecd { get; set; }
        public string? loginusertypeid { get; set; }
        public string? loginusertypename { get; set; }
        public string? loginusername { get; set; }
        public string? loginpath { get; set; }
        public string? section_cd { get; set; }
        public int? userstatus { get; set; }
    }


    public class AgencyLoginResponseOnlyLogin
    {
        public string? userid { get; set; }
        public string? usrpassword { get; set; }
        public string? username { get; set; }
        public string? usertypecode { get; set; }
        public string? loginusertypecd { get; set; }
        public string? loginusertypeid { get; set; }
        public string? loginusertypename { get; set; }
        public string? loginusername { get; set; }
        public string? loginpath { get; set; }
        public int? userstatus { get; set; }
        public int? agency_id { get; set; }
    }
    public class AgencyLoginRequest
    {
        //public string PAction { get; set; }   // INSERT / UPDATE
        public int? Id { get; set; }

        public int? AgencyId { get; set; }
        public string? UserName { get; set; }
        public string? LoginUserTypeCd { get; set; }
        public string? LoginUserTypeName { get; set; }
        public string? AgencyName { get; set; }
        public string? ContactNo { get; set; }
        public string? EmailId { get; set; }
        public string? FaxNo { get; set; }
        public string? Address { get; set; }
        public string? DistrictCode { get; set; }
        public string? StdCode { get; set; }
        public string? LandlineNo { get; set; }
        public string? FcmToken { get; set; }
        public string? EntryByUserId { get; set; }
        public string? EntryByUserName { get; set; }
        public string? IpAddress { get; set; }
    }

    public class AgencyLoginResponse
    {
        public int? Status { get; set; }
        public string? Message { get; set; }
        public string? User_Id { get; set; }
        public string? Password { get; set; }
    }

    public class ALResponse
    {
        public int? Id { get; set; }
        public string? User_Id { get; set; }
        public int? Agency_Id { get; set; }

        public string? AgencyName { get; set; }
        public string? OwnerName { get; set; }
        public string? GSTIN { get; set; }
        public string? AgencyAddress { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }
        public string? State { get; set; }
        public string? ContactPerson { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
                     
        public string? User_Name { get; set; }
        public string? Login_User_Type_Cd { get; set; }
        public string? Login_User_Type_Name { get; set; }
        public string? Contact_No { get; set; }
        public string? Email_Id { get; set; }
        public string? Fax_No { get; set; }
        public string? Address { get; set; }
        public string? District_Code { get; set; }
        public string? Std_Code { get; set; }
        public string? Landline_No { get; set; }
        public string? Fcm_Token { get; set; }
        public string? Status { get; set; }
    }

    public class MenuResponse
    {
        public string? FullMenuHtml { get; set; }
    }




}
