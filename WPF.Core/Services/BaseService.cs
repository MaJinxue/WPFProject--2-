using WPF.Core.Dtos;
using WPF.Core.Models;
using Prism.Ioc;

namespace WPF.Core.Services
{
    public class BaseService<T,F> where T : BaseModel where F : BaseTable
    {
        public BaseService()
        {
            mapper = ContainerLocator.Container.Resolve<IAppMapper>();
        }

        //FreeSql的静态数据库对象
        static Lazy<IFreeSql> sqliteLazy = new Lazy<IFreeSql>(() => new FreeSql.FreeSqlBuilder()
                .UseAdoConnectionPool(true)
                .UseConnectionString(FreeSql.DataType.Sqlite, @"Data Source=freedb.db")
                .UseAutoSyncStructure(true) //自动同步实体结构到数据库，只有CRUD时才会生成表
                .Build());

        public static IFreeSql Sqlite => sqliteLazy.Value;
        public readonly IAppMapper mapper;

        /// <summary>
        /// 查询所有
        /// </summary>
        public async Task<List<T>> GetAll()
        {
            var models = await Sqlite.Select<F>()
                .ToListAsync();

            return mapper.Map<List<T>>(models);

            //return await Sqlite.Select<F>()
            //             .ToListAsync();
        }

        /// <summary>
        /// 创建
        /// </summary>
        public async Task Create(T input)
        {
            input.CreateDate = DateTime.Now;
            var model = mapper.Map<F>(input);
            await Sqlite.Insert(model).ExecuteAffrowsAsync();
        }

        /// <summary>
        /// 删除
        /// </summary>
        public async Task Delete(int Id)
        {
            await Sqlite.Delete<F>(new { Id = Id }).ExecuteAffrowsAsync();
        }

        /// <summary>
        /// 更新
        /// </summary>
        public async Task Update(T input)
        {
            input.UpdateDate = DateTime.Now;
            var model = mapper.Map<F>(input);
            var count =  await Sqlite.Update<F>()
                .SetDto(model)
                .Where(q => q.Id == input.Id)
                .ExecuteAffrowsAsync();
        }

        /// <summary>
        /// 根据Id查询
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<T> GetById(int Id)
        {
            var model =  await Sqlite.Select<F>().Where(q => q.Id == Id).FirstAsync();
            return mapper.Map<T>(model);
        }
    }
}
