using System;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using SignInSystem.Data;
using SignInSystem.Service;

namespace SignInSystem.UI
{
    public partial class ActivityBrowseForm : Form
    {
        private readonly ActivityService _activityService;

        public ActivityBrowseForm()
        {
            InitializeComponent();

            // 1. 连接大脑
            var context = new SignInSystemDbContextFactory().CreateDbContext(null);
            // 保险起见，确保数据库存在
            context.Database.Migrate();
            _activityService = new ActivityService(context);

            // 2. 进门看黑板
            LoadActivityList();
        }

        // 加载活动列表
        private async void LoadActivityList()
        {
            var list = await _activityService.GetAllActivitiesAsync();

            dgvActivities.DataSource = null;
            dgvActivities.DataSource = list;
        }

        // "我要报名" 按钮点击事件
        private void btnSignUp_Click(object sender, EventArgs e)
        {
            // 1. 检查有没有选中活动
            if (dgvActivities.SelectedRows.Count == 0 && dgvActivities.CurrentRow == null)
            {
                MessageBox.Show("请先在表格里选中一个活动！");
                return;
            }

            // 获取选中的那一行数据
            var currentRow = dgvActivities.CurrentRow;
            var selectedActivity = currentRow.DataBoundItem as Activity;

            if (selectedActivity == null) return;

            // 2. 打开报名窗口，并把 活动ID 传过去
            var signUpForm = new SignUpForm(selectedActivity.ActivityId);

            // 使用 ShowDialog，必须关掉新窗口才能回到旧窗口
            signUpForm.ShowDialog();
        }
    }
}