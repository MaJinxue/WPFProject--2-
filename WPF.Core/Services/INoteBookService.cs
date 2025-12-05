using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.Core.Dtos;

namespace WPF.Core.Services
{
    public interface INoteBookService
    {
        Task<NoteBookModel> GetById(int Id);
        Task<List<NoteBookModel>> GetAll(NoteBookPagingInfo paging);
        Task<List<NoteBookModel>> GetAll();
        Task Create(NoteBookModel t);
        Task Delete(int Id);
        Task Update(NoteBookModel t);
    }
}
