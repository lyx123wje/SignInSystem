namespace SignInSystem.UI
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnOrganizer = new Button();
            btnUser = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label1.Location = new Point(93, 93);
            label1.Name = "label1";
            label1.Size = new Size(295, 36);
            label1.TabIndex = 0;
            label1.Text = "欢迎使用报名检录系统";
            label1.Click += label1_Click;
            // 
            // btnOrganizer
            // 
            btnOrganizer.Location = new Point(181, 182);
            btnOrganizer.Name = "btnOrganizer";
            btnOrganizer.Size = new Size(94, 29);
            btnOrganizer.TabIndex = 1;
            btnOrganizer.Text = "我是组织者";
            btnOrganizer.UseVisualStyleBackColor = true;
            btnOrganizer.Click += button1_Click;
            // 
            // btnUser
            // 
            btnUser.Location = new Point(181, 249);
            btnUser.Name = "btnUser";
            btnUser.Size = new Size(107, 29);
            btnUser.TabIndex = 2;
            btnUser.Text = "我是普通用户";
            btnUser.UseVisualStyleBackColor = true;
            btnUser.Click += btnUser_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnUser);
            Controls.Add(btnOrganizer);
            Controls.Add(label1);
            Name = "LoginForm";
            Text = "LoginForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnOrganizer;
        private Button btnUser;
    }
}