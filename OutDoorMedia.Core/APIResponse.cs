using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OutDoorMedia.Core
{
    public class APIResponse<T> where T : class
    {
        public bool IsSuccess { get; set; }
        public HttpStatusCode StatusCode { get; set; }
        public string? Status { get; set; }
        public T Data { get; set; }
        public Error? Error { get; set; }
    }

    public class APIResponsed<T>
    {
        public T Result { get; set; }
        public int Status { get; set; }
        public string Message { get; set; }
    }
}
