namespace SignInSystem.UI
{
    partial class CheckInForm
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
            dgvStudentList = new DataGridView();
            pbxCamera = new PictureBox();
            btnCheckIn = new Button();
            lblResult = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStudentList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbxCamera).BeginInit();
            SuspendLayout();
            // 
            // dgvStudentList
            // 
            dgvStudentList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudentList.Location = new Point(22, 28);
            dgvStudentList.Name = "dgvStudentList";
            dgvStudentList.ReadOnly = true;
            dgvStudentList.RowHeadersWidth = 51;
            dgvStudentList.Size = new Size(300, 188);
            dgvStudentList.TabIndex = 0;
            // 
            // pbxCamera
            // 
            pbxCamera.BorderStyle = BorderStyle.Fixed3D;
            pbxCamera.Location = new Point(395, 44);
            pbxCamera.Name = "pbxCamera";
            pbxCamera.Size = new Size(125, 62);
            pbxCamera.SizeMode = PictureBoxSizeMode.Zoom;
            pbxCamera.TabIndex = 1;
            pbxCamera.TabStop = false;
            // 
            // btnCheckIn
            // 
            btnCheckIn.Location = new Point(347, 154);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Size = new Size(173, 29);
            btnCheckIn.TabIndex = 2;
            btnCheckIn.Text = "模拟刷脸 (上传现场图)";
            btnCheckIn.UseVisualStyleBackColor = true;
            btnCheckIn.Click += btnCheckIn_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Microsoft Sans Serif", 8.25F);
            lblResult.Location = new Point(262, 387);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(76, 17);
            lblResult.TabIndex = 3;
            lblResult.Text = "等待检录...";
            // 
            // CheckInForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btnCheckIn);
            Controls.Add(pbxCamera);
            Controls.Add(dgvStudentList);
            Name = "CheckInForm";
            Text = "CheckInForm";
            Click += btnCheckIn_Click;
            ((System.ComponentModel.ISupportInitialize)dgvStudentList).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbxCamera).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvStudentList;
        private PictureBox pbxCamera;
        private Button btnCheckIn;
        private Label lblResult;
    }
}