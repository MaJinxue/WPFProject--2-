using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.Core.Dtos;
using WPF.Core.Models;

namespace WPF.Core.Services
{
    /// <summary>
    /// 账单服务
    /// </summary>
    public class BillService : BaseService<BillModel, Bill>, IBillService
    {
        public async Task<List<BillModel>> GetAll(BillPagingInfo pageing)
        {
            var models = await Sqlite.Select<Bill>()
                 .Where(q => q.Title.Contains(pageing.Name))
                 .Count(out var Count)
                 .Page(pageing.PageNumber, pageing.PageSize)
                 .ToListAsync();

            pageing.Count = Count;

            return mapper.Map<List<BillModel>>(models);
        }
    }
}
