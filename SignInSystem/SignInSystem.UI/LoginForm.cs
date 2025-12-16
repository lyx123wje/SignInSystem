using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SignInSystem.UI
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 创建组织者窗口
            // 只要把代码贴在这里面就行，名字无所谓
            var form = new ActivityManageForm();
            form.Show();
            this.Hide();
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            // 创建用户窗口
            var form = new ActivityBrowseForm();
            form.Show();
            this.Hide();
        }
    }
}
