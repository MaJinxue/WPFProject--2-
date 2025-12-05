using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using WPF.Core.Dtos;
using WPF.Core.Models;

namespace WPF.Core.Services
{
    /// <summary>
    /// 用户服务
    /// </summary>
    public class UserService : BaseService<UserModel,User>
    {
        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="acount"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public async Task<User> LoginAsync(string acount, string password)
        {
           return await Sqlite.Select<User>().Where(q => q.Account == acount && q.Password == password)
                        .FirstAsync();
        }


    }
}
