using System;

namespace SignInSystem.Data
{
    // 定义 "UserSignUpInfo" (用户报名信息) 实体类
    public class UserSignUpInfo
    {
        // 报名信息ID (主键)
        public int UserSignUpInfoId { get; set; }

        // 关联的活动ID (用来S知道这条报名信息属于哪个活动)
        public int ActivityId { get; set; }

        // 姓名
        public string UserName { get; set; }

        // 学号
        public string StudentId { get; set; }

        // 电话
        public string Phone { get; set; }

        // 人脸图片本地路径 (我们只存路径，不存图片本身)
        public string FaceImagePath { get; set; }

        // 报名时间
        public DateTime SignUpTime { get; set; }
    }
}