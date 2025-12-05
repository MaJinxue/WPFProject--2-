using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF.Core.Dtos
{
    public class UserModel : BaseModel
    {
        public string UserName { get; set; }
        public string Account { get; set; }
        public string Password { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Tel { get; set; }
    }
}
