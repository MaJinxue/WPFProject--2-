using WPF.Core.Dtos;

namespace WPF.Core.Services
{
    public interface IToDoService
    {
        Task<ToDoModel> GetById(int Id);
        Task<List<ToDoModel>> GetAll(ToDoPagingInfo paging);
        Task<List<ToDoModel>> GetAll();
        Task Create(ToDoModel t);
        Task Delete(int Id);
        Task Update(ToDoModel t);

    }
}
