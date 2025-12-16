// using System; 是为了让我们能使用 DateTime (日期时间) 类型
using System;

namespace SignInSystem.Data
{
    // 定义 "Activity" (活动) 实体类
    // 类(Class) 就像是数据库表格的"设计图纸"
    public class Activity
    {
        // --- 属性 (Property) ---
        // 属性就像是设计图纸上的一个个字段，对应表格的"列"
        // { get; set; } 是 C# 固定写法，表示这个字段可读可写

        // 活动ID (我们用它来唯一标识一个活动)
        public int ActivityId { get; set; }

        // 活动名称
        public string ActivityName { get; set; }

        // 活动开始时间
        public DateTime StartTime { get; set; }

        // 报名截止时间
        public DateTime SignUpDeadline { get; set; }

        // 活动地点
        public string Location { get; set; }

        // 最大报名人数
        public int MaxPeople { get; set; }

        // 活动状态 (使用我们上一步定义的 ActivityStatus 枚举)
        public ActivityStatus ActivityStatus { get; set; }

        // 报名必填项 (我们用逗号分隔的字符串来存，例如 "姓名,学号,电话")
        public string RequiredFields { get; set; }
    }
}