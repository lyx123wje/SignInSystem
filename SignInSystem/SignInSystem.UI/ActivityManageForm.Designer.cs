namespace SignInSystem.UI
{
    partial class ActivityManageForm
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
            txtActivityName = new TextBox();
            txtMaxPeople = new TextBox();
            dtpStartTime = new DateTimePicker();
            dtpDeadline = new DateTimePicker();
            btnCreate = new Button();
            label1 = new Label();
            label3 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label9 = new Label();
            label10 = new Label();
            txtLocation = new TextBox();
            dgvActivities = new DataGridView();
            btnGoCheckIn = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvActivities).BeginInit();
            SuspendLayout();
            // 
            // txtActivityName
            // 
            txtActivityName.Location = new Point(229, 48);
            txtActivityName.Name = "txtActivityName";
            txtActivityName.Size = new Size(125, 27);
            txtActivityName.TabIndex = 0;
            // 
            // txtMaxPeople
            // 
            txtMaxPeople.Location = new Point(229, 174);
            txtMaxPeople.Name = "txtMaxPeople";
            txtMaxPeople.Size = new Size(125, 27);
            txtMaxPeople.TabIndex = 1;
            // 
            // dtpStartTime
            // 
            dtpStartTime.Location = new Point(229, 231);
            dtpStartTime.Name = "dtpStartTime";
            dtpStartTime.Size = new Size(250, 27);
            dtpStartTime.TabIndex = 2;
            // 
            // dtpDeadline
            // 
            dtpDeadline.Location = new Point(229, 303);
            dtpDeadline.Name = "dtpDeadline";
            dtpDeadline.Size = new Size(250, 27);
            dtpDeadline.TabIndex = 3;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(229, 371);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(94, 29);
            btnCreate.TabIndex = 4;
            btnCreate.Text = "创建活动";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(114, 53);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 5;
            label1.Text = "活动名称";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(114, 114);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 6;
            label3.Text = "活动地点";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(114, 174);
            label5.Name = "label5";
            label5.Size = new Size(69, 20);
            label5.TabIndex = 7;
            label5.Text = "最大人数";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(390, 231);
            label6.Name = "label6";
            label6.Size = new Size(0, 20);
            label6.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(114, 236);
            label7.Name = "label7";
            label7.Size = new Size(53, 20);
            label7.TabIndex = 8;
            label7.Text = "label6";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(114, 308);
            label9.Name = "label9";
            label9.Size = new Size(69, 20);
            label9.TabIndex = 9;
            label9.Text = "报名截止";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(114, 236);
            label10.Name = "label10";
            label10.Size = new Size(69, 20);
            label10.TabIndex = 8;
            label10.Text = "开始时间";
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(229, 114);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(125, 27);
            txtLocation.TabIndex = 10;
            // 
            // dgvActivities
            // 
            dgvActivities.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvActivities.Location = new Point(496, 273);
            dgvActivities.Name = "dgvActivities";
            dgvActivities.RowHeadersWidth = 51;
            dgvActivities.Size = new Size(301, 177);
            dgvActivities.TabIndex = 11;
            dgvActivities.CellContentClick += dgvActivities_CellContentClick;
            // 
            // btnGoCheckIn
            // 
            btnGoCheckIn.Location = new Point(634, 200);
            btnGoCheckIn.Name = "btnGoCheckIn";
            btnGoCheckIn.Size = new Size(94, 29);
            btnGoCheckIn.TabIndex = 12;
            btnGoCheckIn.Text = "进入检录";
            btnGoCheckIn.UseVisualStyleBackColor = true;
            btnGoCheckIn.Click += btnGoCheckIn_Click;
            // 
            // ActivityManageForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGoCheckIn);
            Controls.Add(dgvActivities);
            Controls.Add(txtLocation);
            Controls.Add(label9);
            Controls.Add(label10);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(btnCreate);
            Controls.Add(dtpDeadline);
            Controls.Add(dtpStartTime);
            Controls.Add(txtMaxPeople);
            Controls.Add(txtActivityName);
            Name = "ActivityManageForm";
            Text = "ActivityManageForm";
            ((System.ComponentModel.ISupportInitialize)dgvActivities).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtActivityName;
        private TextBox txtMaxPeople;
        private DateTimePicker dtpStartTime;
        private DateTimePicker dtpDeadline;
        private Button btnCreate;
        private Label label1;
        private Label label3;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label9;
        private Label label10;
        private TextBox txtLocation;
        private DataGridView dgvActivities;
        private Button btnGoCheckIn;
    }
}