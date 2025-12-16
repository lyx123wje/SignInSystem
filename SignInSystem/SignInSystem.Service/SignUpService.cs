using Microsoft.EntityFrameworkCore;
using SignInSystem.Data;
using System;
using System.Threading.Tasks;

namespace SignInSystem.Service
{
    /// <summary>
    /// 报名服务 (大脑)
    /// 职责：处理用户报名的所有校验和保存逻辑
    /// </summary>
    public class SignUpService
    {
        private readonly SignInSystemDbContext _context; // 档案管理员 (用来做复杂查询)
        private readonly BaseRepository<UserSignUpInfo> _signUpRepository; // 搬运工 (用来保存报名表)
        private readonly BaseRepository<Activity> _activityRepository; // 搬运工 (用来查活动信息)

        public SignUpService(SignInSystemDbContext context)
        {
            _context = context;
            _signUpRepository = new BaseRepository<UserSignUpInfo>(context);
            _activityRepository = new BaseRepository<Activity>(context);
        }

        /// <summary>
        /// 核心功能：尝试报名
        /// 如果成功，返回 "报名成功"
        /// 如果失败，返回具体的错误原因 (比如 "活动已满")
        /// </summary>
        public async Task<string> SignUpAsync(UserSignUpInfo info)
        {
            // --- 第 1 关：检查活动是否存在 ---
            var activity = await _activityRepository.GetByIdAsync(info.ActivityId);
            if (activity == null)
                return "错误：找不到该活动。";

            // --- 第 2 关：检查活动状态和时间 ---
            if (activity.ActivityStatus != ActivityStatus.Open)
                return "错误：该活动尚未开启报名或已结束。";

            if (DateTime.Now > activity.SignUpDeadline)
                return "错误：报名时间已截止。";

            // --- 第 3 关：检查是否重复报名 (学号 + 活动ID) ---
            // 我们问管理员：有没有哪条记录，活动ID是这个，且学号也是这个？
            bool isRepeat = await _context.UserSignUpInfos
                .AnyAsync(x => x.ActivityId == info.ActivityId && x.StudentId == info.StudentId);

            if (isRepeat)
                return "错误：你已经报过名了，请勿重复提交。";

            // --- 第 4 关：检查人数是否已满 ---
            // 我们问管理员：这个活动目前有多少人报名了？
            int currentCount = await _context.UserSignUpInfos
                .CountAsync(x => x.ActivityId == info.ActivityId);

            if (currentCount >= activity.MaxPeople)
                return "错误：活动名额已满。";

            // --- 通关成功！保存数据 ---
            info.SignUpTime = DateTime.Now; // 自动记录当前时间
            await _signUpRepository.AddAsync(info);

            return "报名成功";
        }
    }
}