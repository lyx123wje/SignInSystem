namespace SignInSystem.UI
{
    partial class SignUpForm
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
            Lable1 = new Label();
            txtName = new TextBox();
            label1 = new Label();
            txtStudentId = new TextBox();
            label2 = new Label();
            txtPhone = new TextBox();
            pbxFace = new PictureBox();
            btnUpload = new Button();
            btnSubmit = new Button();
            ((System.ComponentModel.ISupportInitialize)pbxFace).BeginInit();
            SuspendLayout();
            // 
            // Lable1
            // 
            Lable1.AutoSize = true;
            Lable1.Location = new Point(64, 40);
            Lable1.Name = "Lable1";
            Lable1.Size = new Size(39, 20);
            Lable1.TabIndex = 0;
            Lable1.Text = "姓名";
            // 
            // txtName
            // 
            txtName.Location = new Point(118, 40);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(64, 96);
            label1.Name = "label1";
            label1.Size = new Size(39, 20);
            label1.TabIndex = 2;
            label1.Text = "学号";
            // 
            // txtStudentId
            // 
            txtStudentId.Location = new Point(118, 93);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(125, 27);
            txtStudentId.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(64, 146);
            label2.Name = "label2";
            label2.Size = new Size(39, 20);
            label2.TabIndex = 4;
            label2.Text = "电话";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(118, 146);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(125, 27);
            txtPhone.TabIndex = 5;
            // 
            // pbxFace
            // 
            pbxFace.BorderStyle = BorderStyle.FixedSingle;
            pbxFace.Location = new Point(74, 201);
            pbxFace.Name = "pbxFace";
            pbxFace.Size = new Size(153, 159);
            pbxFace.SizeMode = PictureBoxSizeMode.Zoom;
            pbxFace.TabIndex = 6;
            pbxFace.TabStop = false;
            // 
            // btnUpload
            // 
            btnUpload.Location = new Point(46, 385);
            btnUpload.Name = "btnUpload";
            btnUpload.Size = new Size(94, 29);
            btnUpload.TabIndex = 7;
            btnUpload.Text = "上传人脸";
            btnUpload.UseVisualStyleBackColor = true;
            btnUpload.Click += btnUpload_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(189, 385);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(94, 29);
            btnSubmit.TabIndex = 8;
            btnSubmit.Text = "确认报名";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // SignUpForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSubmit);
            Controls.Add(btnUpload);
            Controls.Add(pbxFace);
            Controls.Add(txtPhone);
            Controls.Add(label2);
            Controls.Add(txtStudentId);
            Controls.Add(label1);
            Controls.Add(txtName);
            Controls.Add(Lable1);
            Name = "SignUpForm";
            Text = "SignUpForm";
            ((System.ComponentModel.ISupportInitialize)pbxFace).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Lable1;
        private TextBox txtName;
        private Label label1;
        private TextBox txtStudentId;
        private Label label2;
        private TextBox txtPhone;
        private PictureBox pbxFace;
        private Button btnUpload;
        private Button btnSubmit;
    }
}