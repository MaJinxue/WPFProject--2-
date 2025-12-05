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
    /// 记事本服务
    /// </summary>
    public class NoteBookService : BaseService<NoteBookModel,NoteBook>, INoteBookService
    {
        public async Task<List<NoteBookModel>> GetAll(NoteBookPagingInfo pageing)
        {
            var models = await Sqlite.Select<NoteBook>()
                .Where(q => q.Title.Contains(pageing.Name))
                .Count(out var Count)
                .Page(pageing.PageNumber, pageing.PageSize)
                .ToListAsync();

            pageing.Count = Count;

            return mapper.Map<List<NoteBookModel>>(models);
        }
    }
}
