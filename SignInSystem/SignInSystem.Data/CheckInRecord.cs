using System;

namespace SignInSystem.Data
{
    // 检录状态枚举 (未检录 / 已检录)
    public enum CheckInStatus
    {
        Unchecked,
        Checked
    }

    // 定义 "CheckInRecord" (检录记录) 实体类
    public class CheckInRecord
    {
        // 检录记录ID (主键)
        public int CheckInRecordId { get; set; }

        // 关联的用户报名ID (用来知道这条检录记录对应哪条报名信息)
        public int UserSignUpId { get; set; }

        // 检录状态 (使用上面定义的 CheckInStatus 枚举)
        public CheckInStatus CheckInStatus { get; set; }

        // 检录时间
        public DateTime CheckInTime { get; set; }

        // 比对结果 (例如: "匹配成功 (相似度 0.92)")
        public string MatchResult { get; set; }
    }
}