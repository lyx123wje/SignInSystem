using SignInSystem.Data;
using SignInSystem.Service;
using System;
using System.Drawing;
using System.IO; // 这一行是为了让我们能处理文件复制
using System.Windows.Forms;

namespace SignInSystem.UI
{
    public partial class SignUpForm : Form
    {
        private readonly SignUpService _signUpService;
        private readonly int _activityId;
        private string _selectedPhotoPath; // 用来临时记住你选了哪张图

        // 构造函数：接收活动ID
        public SignUpForm(int activityId)
        {
            InitializeComponent();
            _activityId = activityId;

            // 连接大脑
            var context = new SignInSystemDbContextFactory().CreateDbContext(null);
            _signUpService = new SignUpService(context);
        }

        // --- 按钮1：上传人脸 ---
        private void btnUpload_Click(object sender, EventArgs e)
        {
            // 1. 创建文件选择器
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "请选择你的帅照/美照";
            openFileDialog.Filter = "图片文件|*.jpg;*.png;*.jpeg";

            // 2. 如果选好了图
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // 3. 记住路径，并显示出来
                _selectedPhotoPath = openFileDialog.FileName;
                pbxFace.Image = Image.FromFile(_selectedPhotoPath); // 显示图片
                pbxFace.SizeMode = PictureBoxSizeMode.Zoom; // 自动缩放
            }
        }

        // --- 按钮2：确认报名 ---
        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            // 1. 检查有没有填完
            string name = txtName.Text.Trim();
            string studentId = txtStudentId.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(studentId) || string.IsNullOrEmpty(_selectedPhotoPath))
            {
                MessageBox.Show("同学，信息没填全，或者没传照片哦！");
                return;
            }

            // 2. 处理照片 (核心黑科技)
            // 我们不能直接用你电脑桌面的图，万一你删了怎么办？
            // 所以我们要把它“复制”一份到程序自己的文件夹里。

            // 找到程序运行的目录/FaceImages
            string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FaceImages");
            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath); // 没有就建一个

            // 给图片起个新名字：活动ID_学号.jpg
            string extension = Path.GetExtension(_selectedPhotoPath);
            string newFileName = $"{_activityId}_{studentId}{extension}";
            string targetPath = Path.Combine(folderPath, newFileName);

            try
            {
                File.Copy(_selectedPhotoPath, targetPath, true); // 复制过去！
            }
            catch (Exception ex)
            {
                MessageBox.Show("照片保存失败：" + ex.Message);
                return;
            }

            // 3. 打包数据
            var info = new UserSignUpInfo
            {
                ActivityId = _activityId,
                UserName = name,
                StudentId = studentId,
                Phone = phone,
                FaceImagePath = targetPath // 数据库里存的是新路径
            };

            // 4. 发给大脑
            btnSubmit.Enabled = false;
            btnSubmit.Text = "正在提交...";

            string result = await _signUpService.SignUpAsync(info);

            btnSubmit.Enabled = true;
            btnSubmit.Text = "确认报名";

            if (result == "报名成功")
            {
                MessageBox.Show("恭喜！报名成功！\n请记得准时参加活动！");
                this.Close(); // 关掉报名窗口
            }
            else
            {
                MessageBox.Show(result); // 显示比如"重复报名"的错误
            }
        }
    }
}