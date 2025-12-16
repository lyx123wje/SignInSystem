using Microsoft.EntityFrameworkCore;
using SignInSystem.Data;
using SignInSystem.Service;
using System;
using System.Windows.Forms;

namespace SignInSystem.UI
{
    public partial class ActivityManageForm : Form
    {
        private readonly ActivityService _activityService;

        public ActivityManageForm()
        {
            InitializeComponent();

            var context = new SignInSystemDbContextFactory().CreateDbContext(null);
            context.Database.Migrate(); // 自动建表
            _activityService = new ActivityService(context);

            // 🌟🌟🌟 窗口一打开，先加载一次列表 🌟🌟🌟
            LoadActivityList();
        }

        // --- 新增：加载活动列表的方法 ---
        private async void LoadActivityList()
        {
            // 1. 问大脑要所有数据
            var list = await _activityService.GetAllActivitiesAsync();

            // 2. 把数据倒进表格里
            dgvActivities.DataSource = null; // 先清空旧的
            dgvActivities.DataSource = list; // 填入新的
        }

        private async void btnCreate_Click(object sender, EventArgs e)
        {
            string name = txtActivityName.Text.Trim();
            string location = txtLocation.Text.Trim();
            string maxPeopleStr = txtMaxPeople.Text.Trim();
            DateTime startTime = dtpStartTime.Value;
            DateTime deadline = dtpDeadline.Value;

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("活动名称不能为空！");
                return;
            }
            if (!int.TryParse(maxPeopleStr, out int maxPeople))
            {
                MessageBox.Show("最大人数必须是数字！");
                return;
            }

            var newActivity = new Activity
            {
                ActivityName = name,
                Location = location,
                MaxPeople = maxPeople,
                StartTime = startTime,
                SignUpDeadline = deadline,
                ActivityStatus = ActivityStatus.Open,
                RequiredFields = "姓名,学号,电话"
            };

            try
            {
                btnCreate.Enabled = false;
                btnCreate.Text = "保存中...";

                await _activityService.CreateActivityAsync(newActivity);

                MessageBox.Show("成功：活动已创建！");

                // 清空输入框
                txtActivityName.Clear();
                txtLocation.Clear();
                txtMaxPeople.Clear();

                // 🌟🌟🌟 创建成功后，刷新一下列表，立刻看到新活动 🌟🌟🌟
                LoadActivityList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"出错了：{ex.Message}\n{ex.InnerException?.Message}");
            }
            finally
            {
                btnCreate.Enabled = true;
                btnCreate.Text = "创建活动";
            }
        }

        private void dgvActivities_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnGoCheckIn_Click(object sender, EventArgs e)
        {
            // 1. 检查有没有选中一个活动
            if (dgvActivities.SelectedRows.Count == 0 && dgvActivities.CurrentRow == null)
            {
                MessageBox.Show("请先在表格里选中一个要检录的活动！");
                return;
            }

            // 2. 获取选中的活动ID
            var currentRow = dgvActivities.CurrentRow;
            var selectedActivity = currentRow.DataBoundItem as Activity;

            if (selectedActivity == null) return;

            // 3. 跳转到检录台！
            var checkInForm = new CheckInForm(selectedActivity.ActivityId);
            checkInForm.ShowDialog();
        }
    }
}