using SignInSystem.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq; // 这是一个用于查询数据的工具
using System.Threading.Tasks;

namespace SignInSystem.Service
{
    /// <summary>
    /// 检录服务 (大脑)
    /// 职责：处理"模拟人脸识别"和检录状态更新
    /// </summary>
    public class CheckInService
    {
        private readonly SignInSystemDbContext _context;
        private readonly BaseRepository<CheckInRecord> _checkInRepository;

        public CheckInService(SignInSystemDbContext context)
        {
            _context = context;
            _checkInRepository = new BaseRepository<CheckInRecord>(context);
        }

        /// <summary>
        /// 核心功能：模拟人脸识别检录
        /// 参数1 activityId: 当前是哪个活动
        /// 参数2 faceImagePath: 现场"拍摄"的照片路径
        /// </summary>
        public async Task<string> CheckInByFaceAsync(int activityId, string faceImagePath)
        {
            // 1. 获取这个活动所有"已报名、但未检录"的学生
            // (这里我们用 LINQ 语句向档案室查询)
            var pendingUsers = _context.UserSignUpInfos
                .Where(u => u.ActivityId == activityId) // 过滤活动
                .ToList(); // 先把名单拿出来

            // 2. 只有名单里有人，才需要检录
            if (pendingUsers.Count == 0)
            {
                return "错误：该活动没有未检录的用户。";
            }

            // --- 模拟人脸识别核心逻辑 (基础版) ---
            // 规则：如果你上传的照片文件名里，包含某个学生的"学号"，就算匹配成功！
            // 比如：学生学号是 2024001，你上传 "photo_2024001.jpg"，就匹配上了。

            UserSignUpInfo? matchedUser = null; // 用于存放匹配到的用户

            foreach (var user in pendingUsers)
            {
                // 检查：文件名是否包含学号？
                if (faceImagePath.Contains(user.StudentId))
                {
                    matchedUser = user;
                    break; // 找到了，停止查找
                }
            }

            // 3. 判断结果
            if (matchedUser == null)
            {
                return "识别失败：未找到匹配的人脸 (请确保文件名包含学号)。";
            }

            // --- 4. 匹配成功，记录检录信息 ---

            // 检查是不是已经检录过了 (防止重复刷脸)
            bool isCheckedIn = _context.CheckInRecords.Any(c => c.UserSignUpId == matchedUser.UserSignUpInfoId);
            if (isCheckedIn)
            {
                return $"用户 {matchedUser.UserName} 已经检录过了。";
            }

            // 创建新的检录记录
            var record = new CheckInRecord
            {
                UserSignUpId = matchedUser.UserSignUpInfoId,
                CheckInStatus = CheckInStatus.Checked,
                CheckInTime = DateTime.Now,
                MatchResult = "匹配成功 (模拟)"
            };

            // 存入档案室
            await _checkInRepository.AddAsync(record);

            return $"成功：用户 {matchedUser.UserName} ({matchedUser.StudentId}) 检录完成！";
        }

        /// <summary>
        /// 功能：获取某个活动已检录的记录列表 (用于显示)
        /// </summary>
        public List<CheckInRecord> GetCheckInRecords(int activityId)
        {
            // 这是一个稍微复杂的“连表查询”，把 检录记录 和 报名信息 连起来查
            // 这样我们才能知道这条检录记录属于哪个学生
            var records = _context.CheckInRecords
                .Where(r => _context.UserSignUpInfos.Any(u => u.UserSignUpInfoId == r.UserSignUpId && u.ActivityId == activityId))
                .ToList();

            return records;
        }
    }
}