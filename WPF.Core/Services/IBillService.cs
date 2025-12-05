using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.Core.Dtos;

namespace WPF.Core.Services
{
    public interface IBillService
    {
        Task<BillModel> GetById(int Id);
        Task<List<BillModel>> GetAll(BillPagingInfo paging);
        Task<List<BillModel>> GetAll();
        Task Create(BillModel t);
        Task Delete(int Id);
        Task Update(BillModel t);
    }
}
