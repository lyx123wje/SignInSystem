using Microsoft.EntityFrameworkCore;

namespace SignInSystem.Data
{
    // SignInSystemDbContext 必须继承自 DbContext，这样它才能拥有管理数据库的能力
    public class SignInSystemDbContext : DbContext
    {
        // 构造函数：用来接收数据库配置
        public SignInSystemDbContext(DbContextOptions<SignInSystemDbContext> options) : base(options)
        {
        }

        // --- 核心：DbSet (数据集合) ---
        // 这里的每一个 DbSet，都代表了数据库中的一张表格
        // 我们告诉 EF Core：有 Activity (活动) 这张设计图，请你把它变成数据库表格
        public DbSet<Activity> Activities { get; set; }
        public DbSet<UserSignUpInfo> UserSignUpInfos { get; set; }
        public DbSet<CheckInRecord> CheckInRecords { get; set; }

        // 在这里，我们也可以添加额外的配置，但为了简单，现在先留空
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 确保 RequiredFields 字段在数据库中存储为文本 (Text)
            modelBuilder.Entity<Activity>().Property(a => a.RequiredFields).HasConversion<string>();
        }
    }
}