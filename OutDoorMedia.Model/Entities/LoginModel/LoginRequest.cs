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
}
