
namespace SignInSystem.Data
{
    // 定义一个叫 "ActivityStatus" (活动状态) 的枚举
    // 枚举就是一组固定的选项
    public enum ActivityStatus
    {
        // 选项1: 草稿
        Draft,

        // 选项2: 开启报名
        Open,

        // 选项3: 报名截止
        Closed,

        // 选项4: 活动结束
        Ended
    }
}