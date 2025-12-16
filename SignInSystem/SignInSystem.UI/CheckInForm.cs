using Microsoft.EntityFrameworkCore; // 记得引用这个，为了用 ToList() 等方法
using SignInSystem.Data;
using SignInSystem.Service;
using System;
using System.Drawing;
using System.Linq; // 记得引用这个，为了用 Where 查询
using System.Windows.Forms;

namespace SignInSystem.UI
{
    public partial class CheckInForm : Form
    {
        private readonly CheckInService _checkInService;
        private readonly SignInSystemDbContext _context; // ✨新增：我们需要直接查库来显示名单
        private readonly int _activityId;

        // 构造函数
        public CheckInForm(int activityId)
        {
            InitializeComponent();
            _activityId = activityId;

            // 1. 连接大脑和档案室
            var factory = new SignInSystemDbContextFactory();
            _context = factory.CreateDbContext(null); // 初始化上下文

            // 保险起见，确保数据库存在
            _context.Database.Migrate();

            _checkInService = new CheckInService(_context);

            // 2. 进门先刷新名单
            LoadPendingList();
        }

        // ✨修复：加载报名名单的逻辑
        private void LoadPendingList()
        {
            // 1. 去数据库查：谁报名了当前这个活动 (_activityId)
            // 这里的逻辑是：查 UserSignUpInfos 表，过滤 ActivityId
            var studentList = _context.UserSignUpInfos
                                      .Where(u => u.ActivityId == _activityId)
                                      .ToList();

            // 2. 塞给表格
            dgvStudentList.DataSource = null; // 先清空旧数据
            dgvStudentList.DataSource = studentList; // 填入新数据
        }

        // --- 核心按钮：模拟刷脸 ---
        private async void btnCheckIn_Click(object sender, EventArgs e)
        {
            // 1. 假装开启摄像头
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "模拟摄像头采集：请选择现场照片";
            openFileDialog.Filter = "图片文件|*.jpg;*.png";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // 2. 显示照片
                string photoPath = openFileDialog.FileName;
                pbxCamera.Image = Image.FromFile(photoPath);
                pbxCamera.SizeMode = PictureBoxSizeMode.Zoom; // 确保图片缩放

                // 3. 呼叫大脑进行比对
                lblResult.Text = "正在识别中...";
                lblResult.ForeColor = Color.Blue;

                // 🌟 调用 Service
                // 注意：如果 CheckInService 里的逻辑有异常，try-catch 会更好，这里保持简单
                string result = await _checkInService.CheckInByFaceAsync(_activityId, photoPath);

                // 4. 显示结果
                lblResult.Text = result;

                // 根据结果变颜色
                if (result.Contains("成功"))
                {
                    lblResult.ForeColor = Color.Green; // 成功变绿
                    MessageBox.Show(result);

                    // ✨ 关键：检录成功后，刷新一下左边的名单
                    // (如果是已检录，以后可以在 LoadPendingList 里过滤掉，现在先都显示)
                    LoadPendingList();
                }
                else
                {
                    lblResult.ForeColor = Color.Red; // 失败变红
                }
            }
        }
    }
}