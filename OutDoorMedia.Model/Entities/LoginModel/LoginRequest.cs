using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutDoorMedia.Model.Entities.LoginModel
{
    public class LoginRequest
    {
        public string? userid { get; set; }
        public string? usrpassword { get; set; }
        public string? username { get; set; }
        public string? usertypecode { get; set; }
        public string? loginusertypecd { get; set; }
        public string? loginusertypename { get; set; }
        public string? fcmtoken { get; set; }
    }

    public class LoginTypeDto
    {
        public int? Id { get; set; }
        public string? Login_User_Type_Code { get; set; }
        public string? Login_User_Type_Name { get; set; }
        public string? Login_Path { get; set; }
        public int? Status { get; set; }
        public int? Display_Order { get; set; }
    }
}
