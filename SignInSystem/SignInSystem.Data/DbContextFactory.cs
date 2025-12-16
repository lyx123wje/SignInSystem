using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SignInSystem.Data
{
    // 这个工厂专门负责在设计时（运行迁移命令时）为 DbContext 提供配置
    public class SignInSystemDbContextFactory : IDesignTimeDbContextFactory<SignInSystemDbContext>
    {
        // 实现 IDesignTimeDbContextFactory 接口所需的方法
        public SignInSystemDbContext CreateDbContext(string[] args)
        {
            // 1. 创建配置构建器
            var optionsBuilder = new DbContextOptionsBuilder<SignInSystemDbContext>();

            // 2. 指定 SQLite 连接字符串
            // Data Source= 是 SQLite 的固定写法，后面是数据库文件名
            string connectionString = "Data Source=SignInSystem.sqlite";

            // 3. 告诉 EF Core 使用 SQLite 驱动
            optionsBuilder.UseSqlite(connectionString);

            // 4. 返回一个配置好的 DbContext 实例
            return new SignInSystemDbContext(optionsBuilder.Options);
        }
    }
}