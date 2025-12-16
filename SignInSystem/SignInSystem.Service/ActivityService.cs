using SignInSystem.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SignInSystem.Service
{
    /// <summary>
    /// 活动服务 (大脑)
    /// 职责：处理所有和 "活动" 有关的逻辑
    /// </summary>
    public class ActivityService
    {
        // 这是一个专用的"搬运工"，专门搬运 Activity (活动)
        private readonly BaseRepository<Activity> _activityRepository;

        // 构造函数：启动时，需要把数据库管理员(DbContext)传进来
        public ActivityService(SignInSystemDbContext context)
        {
            // 我们创建了一个专门搬运 Activity 的搬运工
            _activityRepository = new BaseRepository<Activity>(context);
        }

        /// <summary>
        /// 逻辑1：创建一个新活动
        /// </summary>
        public async Task CreateActivityAsync(Activity activity)
        {
            // 这里以后可以写复杂的检查逻辑，比如"活动名字不能叫XXX"
            // 现在我们直接指挥搬运工：把它存起来！
            await _activityRepository.AddAsync(activity);
        }

        /// <summary>
        /// 逻辑2：获取所有活动列表
        /// </summary>
        public async Task<List<Activity>> GetAllActivitiesAsync()
        {
            // 指挥搬运工：把所有活动都搬出来！
            return await _activityRepository.GetAllAsync();
        }

        /// <summary>
        /// 逻辑3：修改活动状态 (比如从"草稿"改成"开启报名")
        /// </summary>
        public async Task UpdateActivityStatusAsync(int activityId, ActivityStatus newStatus)
        {
            // 第一步：先让搬运工根据ID找到这个活动
            var activity = await _activityRepository.GetByIdAsync(activityId);

            // 如果找到了 (不是空的)
            if (activity != null)
            {
                // 第二步：修改它的状态
                activity.ActivityStatus = newStatus;

                // 第三步：让搬运工把修改后的结果存回去
                await _activityRepository.UpdateAsync(activity);
            }
        }
    }
}