using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SignInSystem.Data
{
    /// <summary>
    /// 万能搬运工 (泛型仓库)
    /// T 代表 "Type"，意思是它可以处理任何类型的实体(活动、用户等)
    /// </summary>
    public class BaseRepository<T> where T : class
    {
        // 引用我们的档案室管理员 (DbContext)
        private readonly SignInSystemDbContext _context;

        // 构造函数：启动时需要把管理员传进来
        public BaseRepository(SignInSystemDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 功能1：添加一条数据 (例如：创建一个新活动)
        /// </summary>
        public async Task AddAsync(T entity)
        {
            // 往对应的表里放一条数据
            await _context.Set<T>().AddAsync(entity);
            // 真正保存到数据库文件里
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 功能2：根据ID查找数据 (例如：查找ID为1的活动)
        /// </summary>
        public async Task<T?> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        /// <summary>
        /// 功能3：获取所有数据 (例如：列出所有活动)
        /// </summary>
        public async Task<List<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }

        /// <summary>
        /// 功能4：更新数据 (例如：修改活动时间)
        /// </summary>
        public async Task UpdateAsync(T entity)
        {
            _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 功能5：删除数据 (例如：删除一个活动)
        /// </summary>
        public async Task DeleteAsync(T entity)
        {
            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}