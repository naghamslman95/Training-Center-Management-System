namespace Training_Center_Management_System
{
    partial class frmMain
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.peopleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.studentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.instructorsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.coursesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.enrollmentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.paymentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.monthlyReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.instructorReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.courseStatisticsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.accountSettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.currentUserInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changePasswordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblDatetime = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.pnlTimeAndUser = new System.Windows.Forms.Panel();
            this.lblUserTxt = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.pnlStudentsCard = new System.Windows.Forms.Panel();
            this.pnlInstructorsCard = new System.Windows.Forms.Panel();
            this.pnlCoursesCard = new System.Windows.Forms.Panel();
            this.pnlActiveEnrollmentsCard = new System.Windows.Forms.Panel();
            this.lblStudentsCount = new System.Windows.Forms.Label();
            this.lblStudentsTitle = new System.Windows.Forms.Label();
            this.lblInstructorsCount = new System.Windows.Forms.Label();
            this.lblInstructorsTitle = new System.Windows.Forms.Label();
            this.lblCoursesCount = new System.Windows.Forms.Label();
            this.lblCoursesTitle = new System.Windows.Forms.Label();
            this.lblActiveEnrollmentsCount = new System.Windows.Forms.Label();
            this.lblActiveEnrollmentsTitle = new System.Windows.Forms.Label();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuStrip1.SuspendLayout();
            this.pnlTimeAndUser.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.pnlStudentsCard.SuspendLayout();
            this.pnlInstructorsCard.SuspendLayout();
            this.pnlCoursesCard.SuspendLayout();
            this.pnlActiveEnrollmentsCard.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.Control;
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.Left;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.peopleToolStripMenuItem,
            this.usersToolStripMenuItem,
            this.studentsToolStripMenuItem,
            this.instructorsToolStripMenuItem,
            this.coursesToolStripMenuItem,
            this.enrollmentsToolStripMenuItem,
            this.paymentsToolStripMenuItem,
            this.reportsToolStripMenuItem,
            this.accountSettingsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(115, 406);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // peopleToolStripMenuItem
            // 
            this.peopleToolStripMenuItem.ForeColor = System.Drawing.Color.Black;
            this.peopleToolStripMenuItem.Name = "peopleToolStripMenuItem";
            this.peopleToolStripMenuItem.Size = new System.Drawing.Size(102, 19);
            this.peopleToolStripMenuItem.Text = "&People";
            this.peopleToolStripMenuItem.Click += new System.EventHandler(this.peopleToolStripMenuItem_Click);
            // 
            // usersToolStripMenuItem
            // 
            this.usersToolStripMenuItem.ForeColor = System.Drawing.Color.Black;
            this.usersToolStripMenuItem.Name = "usersToolStripMenuItem";
            this.usersToolStripMenuItem.Size = new System.Drawing.Size(102, 19);
            this.usersToolStripMenuItem.Text = "&Users";
            this.usersToolStripMenuItem.Click += new System.EventHandler(this.usersToolStripMenuItem_Click);
            // 
            // studentsToolStripMenuItem
            // 
            this.studentsToolStripMenuItem.ForeColor = System.Drawing.Color.Black;
            this.studentsToolStripMenuItem.Name = "studentsToolStripMenuItem";
            this.studentsToolStripMenuItem.Size = new System.Drawing.Size(102, 19);
            this.studentsToolStripMenuItem.Text = "S&tudents";
            this.studentsToolStripMenuItem.Click += new System.EventHandler(this.studentsToolStripMenuItem_Click);
            // 
            // instructorsToolStripMenuItem
            // 
            this.instructorsToolStripMenuItem.ForeColor = System.Drawing.Color.Black;
            this.instructorsToolStripMenuItem.Name = "instructorsToolStripMenuItem";
            this.instructorsToolStripMenuItem.Size = new System.Drawing.Size(102, 19);
            this.instructorsToolStripMenuItem.Text = "I&nstructors";
            this.instructorsToolStripMenuItem.Click += new System.EventHandler(this.instructorsToolStripMenuItem_Click);
            // 
            // coursesToolStripMenuItem
            // 
            this.coursesToolStripMenuItem.ForeColor = System.Drawing.Color.Black;
            this.coursesToolStripMenuItem.Name = "coursesToolStripMenuItem";
            this.coursesToolStripMenuItem.Size = new System.Drawing.Size(102, 19);
            this.coursesToolStripMenuItem.Text = "&Courses";
            this.coursesToolStripMenuItem.Click += new System.EventHandler(this.coursesToolStripMenuItem_Click);
            // 
            // enrollmentsToolStripMenuItem
            // 
            this.enrollmentsToolStripMenuItem.ForeColor = System.Drawing.Color.Black;
            this.enrollmentsToolStripMenuItem.Name = "enrollmentsToolStripMenuItem";
            this.enrollmentsToolStripMenuItem.Size = new System.Drawing.Size(102, 19);
            this.enrollmentsToolStripMenuItem.Text = "&Enrollments";
            this.enrollmentsToolStripMenuItem.Click += new System.EventHandler(this.enrollmentToolStripMenuItem_Click);
            // 
            // paymentsToolStripMenuItem
            // 
            this.paymentsToolStripMenuItem.ForeColor = System.Drawing.Color.Black;
            this.paymentsToolStripMenuItem.Name = "paymentsToolStripMenuItem";
            this.paymentsToolStripMenuItem.Size = new System.Drawing.Size(102, 19);
            this.paymentsToolStripMenuItem.Text = "Pa&yments";
            this.paymentsToolStripMenuItem.Click += new System.EventHandler(this.paymentsToolStripMenuItem_Click);
            // 
            // reportsToolStripMenuItem
            // 
            this.reportsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.monthlyReportToolStripMenuItem,
            this.instructorReportToolStripMenuItem,
            this.courseStatisticsToolStripMenuItem});
            this.reportsToolStripMenuItem.ForeColor = System.Drawing.Color.Black;
            this.reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            this.reportsToolStripMenuItem.Size = new System.Drawing.Size(102, 19);
            this.reportsToolStripMenuItem.Text = "&Reports";
            // 
            // monthlyReportToolStripMenuItem
            // 
            this.monthlyReportToolStripMenuItem.Name = "monthlyReportToolStripMenuItem";
            this.monthlyReportToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.monthlyReportToolStripMenuItem.Text = "&Monthly Report";
            this.monthlyReportToolStripMenuItem.Click += new System.EventHandler(this.monthlyReportToolStripMenuItem_Click);
            // 
            // instructorReportToolStripMenuItem
            // 
            this.instructorReportToolStripMenuItem.Name = "instructorReportToolStripMenuItem";
            this.instructorReportToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.instructorReportToolStripMenuItem.Text = "I&nstructor Report";
            this.instructorReportToolStripMenuItem.Click += new System.EventHandler(this.instructorReportToolStripMenuItem_Click);
            // 
            // courseStatisticsToolStripMenuItem
            // 
            this.courseStatisticsToolStripMenuItem.Name = "courseStatisticsToolStripMenuItem";
            this.courseStatisticsToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.courseStatisticsToolStripMenuItem.Text = "Co&urse Statistics";
            this.courseStatisticsToolStripMenuItem.Click += new System.EventHandler(this.courseToolStripMenuItem_Click);
            // 
            // accountSettingsToolStripMenuItem
            // 
            this.accountSettingsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.currentUserInfoToolStripMenuItem,
            this.changePasswordToolStripMenuItem,
            this.logoutToolStripMenuItem});
            this.accountSettingsToolStripMenuItem.ForeColor = System.Drawing.Color.Black;
            this.accountSettingsToolStripMenuItem.Name = "accountSettingsToolStripMenuItem";
            this.accountSettingsToolStripMenuItem.Size = new System.Drawing.Size(102, 19);
            this.accountSettingsToolStripMenuItem.Text = "&Account Settings";
            // 
            // currentUserInfoToolStripMenuItem
            // 
            this.currentUserInfoToolStripMenuItem.Name = "currentUserInfoToolStripMenuItem";
            this.currentUserInfoToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.currentUserInfoToolStripMenuItem.Text = "Current User Info";
            this.currentUserInfoToolStripMenuItem.Click += new System.EventHandler(this.currentUserInfoToolStripMenuItem_Click);
            // 
            // changePasswordToolStripMenuItem
            // 
            this.changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
            this.changePasswordToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.changePasswordToolStripMenuItem.Text = "Change Password";
            this.changePasswordToolStripMenuItem.Click += new System.EventHandler(this.changePasswordToolStripMenuItem_Click);
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            // 
            // lblDatetime
            // 
            this.lblDatetime.AutoSize = true;
            this.lblDatetime.Location = new System.Drawing.Point(25, 428);
            this.lblDatetime.Name = "lblDatetime";
            this.lblDatetime.Size = new System.Drawing.Size(0, 13);
            this.lblDatetime.TabIndex = 6;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(25, 10);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(30, 13);
            this.lblDate.TabIndex = 7;
            this.lblDate.Text = "Date";
            // 
            // lblUser
            // 
            this.lblUser.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUser.AutoSize = true;
            this.lblUser.Location = new System.Drawing.Point(737, 10);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(25, 13);
            this.lblUser.TabIndex = 8;
            this.lblUser.Text = "???";
            // 
            // pnlTimeAndUser
            // 
            this.pnlTimeAndUser.Controls.Add(this.lblUserTxt);
            this.pnlTimeAndUser.Controls.Add(this.lblUser);
            this.pnlTimeAndUser.Controls.Add(this.lblDate);
            this.pnlTimeAndUser.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTimeAndUser.Location = new System.Drawing.Point(115, 370);
            this.pnlTimeAndUser.Name = "pnlTimeAndUser";
            this.pnlTimeAndUser.Size = new System.Drawing.Size(848, 36);
            this.pnlTimeAndUser.TabIndex = 9;
            // 
            // lblUserTxt
            // 
            this.lblUserTxt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserTxt.AutoSize = true;
            this.lblUserTxt.Location = new System.Drawing.Point(705, 10);
            this.lblUserTxt.Name = "lblUserTxt";
            this.lblUserTxt.Size = new System.Drawing.Size(35, 13);
            this.lblUserTxt.TabIndex = 9;
            this.lblUserTxt.Text = "User: ";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(204, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(678, 302);
            this.tableLayoutPanel1.TabIndex = 14;
            this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel1_Paint);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.ColumnCount = 4;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.Controls.Add(this.pnlActiveEnrollmentsCard, 3, 0);
            this.tableLayoutPanel2.Controls.Add(this.pnlCoursesCard, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.pnlInstructorsCard, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.pnlStudentsCard, 0, 0);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(8, 190);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(8);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(662, 104);
            this.tableLayoutPanel2.TabIndex = 15;
            // 
            // pnlStudentsCard
            // 
            this.pnlStudentsCard.Controls.Add(this.lblStudentsTitle);
            this.pnlStudentsCard.Controls.Add(this.lblStudentsCount);
            this.pnlStudentsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStudentsCard.Location = new System.Drawing.Point(3, 3);
            this.pnlStudentsCard.Name = "pnlStudentsCard";
            this.pnlStudentsCard.Size = new System.Drawing.Size(159, 98);
            this.pnlStudentsCard.TabIndex = 0;
            // 
            // pnlInstructorsCard
            // 
            this.pnlInstructorsCard.Controls.Add(this.lblInstructorsTitle);
            this.pnlInstructorsCard.Controls.Add(this.lblInstructorsCount);
            this.pnlInstructorsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInstructorsCard.Location = new System.Drawing.Point(168, 3);
            this.pnlInstructorsCard.Name = "pnlInstructorsCard";
            this.pnlInstructorsCard.Size = new System.Drawing.Size(159, 98);
            this.pnlInstructorsCard.TabIndex = 1;
            // 
            // pnlCoursesCard
            // 
            this.pnlCoursesCard.Controls.Add(this.lblCoursesTitle);
            this.pnlCoursesCard.Controls.Add(this.lblCoursesCount);
            this.pnlCoursesCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCoursesCard.Location = new System.Drawing.Point(333, 3);
            this.pnlCoursesCard.Name = "pnlCoursesCard";
            this.pnlCoursesCard.Size = new System.Drawing.Size(159, 98);
            this.pnlCoursesCard.TabIndex = 2;
            // 
            // pnlActiveEnrollmentsCard
            // 
            this.pnlActiveEnrollmentsCard.Controls.Add(this.lblActiveEnrollmentsTitle);
            this.pnlActiveEnrollmentsCard.Controls.Add(this.lblActiveEnrollmentsCount);
            this.pnlActiveEnrollmentsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActiveEnrollmentsCard.Location = new System.Drawing.Point(498, 3);
            this.pnlActiveEnrollmentsCard.Name = "pnlActiveEnrollmentsCard";
            this.pnlActiveEnrollmentsCard.Size = new System.Drawing.Size(161, 98);
            this.pnlActiveEnrollmentsCard.TabIndex = 3;
            // 
            // lblStudentsCount
            // 
            this.lblStudentsCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStudentsCount.Location = new System.Drawing.Point(0, 0);
            this.lblStudentsCount.Name = "lblStudentsCount";
            this.lblStudentsCount.Size = new System.Drawing.Size(159, 98);
            this.lblStudentsCount.TabIndex = 1;
            this.lblStudentsCount.Text = "000";
            this.lblStudentsCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStudentsTitle
            // 
            this.lblStudentsTitle.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStudentsTitle.Location = new System.Drawing.Point(0, 73);
            this.lblStudentsTitle.Name = "lblStudentsTitle";
            this.lblStudentsTitle.Size = new System.Drawing.Size(159, 25);
            this.lblStudentsTitle.TabIndex = 2;
            this.lblStudentsTitle.Text = "Students";
            this.lblStudentsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblInstructorsCount
            // 
            this.lblInstructorsCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInstructorsCount.Location = new System.Drawing.Point(0, 0);
            this.lblInstructorsCount.Name = "lblInstructorsCount";
            this.lblInstructorsCount.Size = new System.Drawing.Size(159, 98);
            this.lblInstructorsCount.TabIndex = 1;
            this.lblInstructorsCount.Text = "000";
            this.lblInstructorsCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblInstructorsTitle
            // 
            this.lblInstructorsTitle.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblInstructorsTitle.Location = new System.Drawing.Point(0, 73);
            this.lblInstructorsTitle.Name = "lblInstructorsTitle";
            this.lblInstructorsTitle.Size = new System.Drawing.Size(159, 25);
            this.lblInstructorsTitle.TabIndex = 2;
            this.lblInstructorsTitle.Text = "Instructors";
            this.lblInstructorsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCoursesCount
            // 
            this.lblCoursesCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCoursesCount.Location = new System.Drawing.Point(0, 0);
            this.lblCoursesCount.Name = "lblCoursesCount";
            this.lblCoursesCount.Size = new System.Drawing.Size(159, 98);
            this.lblCoursesCount.TabIndex = 1;
            this.lblCoursesCount.Text = "000";
            this.lblCoursesCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCoursesTitle
            // 
            this.lblCoursesTitle.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblCoursesTitle.Location = new System.Drawing.Point(0, 73);
            this.lblCoursesTitle.Name = "lblCoursesTitle";
            this.lblCoursesTitle.Size = new System.Drawing.Size(159, 25);
            this.lblCoursesTitle.TabIndex = 2;
            this.lblCoursesTitle.Text = "Courses";
            this.lblCoursesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblActiveEnrollmentsCount
            // 
            this.lblActiveEnrollmentsCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblActiveEnrollmentsCount.Location = new System.Drawing.Point(0, 0);
            this.lblActiveEnrollmentsCount.Name = "lblActiveEnrollmentsCount";
            this.lblActiveEnrollmentsCount.Size = new System.Drawing.Size(161, 98);
            this.lblActiveEnrollmentsCount.TabIndex = 1;
            this.lblActiveEnrollmentsCount.Text = "000";
            this.lblActiveEnrollmentsCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblActiveEnrollmentsTitle
            // 
            this.lblActiveEnrollmentsTitle.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblActiveEnrollmentsTitle.Location = new System.Drawing.Point(0, 73);
            this.lblActiveEnrollmentsTitle.Name = "lblActiveEnrollmentsTitle";
            this.lblActiveEnrollmentsTitle.Size = new System.Drawing.Size(161, 25);
            this.lblActiveEnrollmentsTitle.TabIndex = 2;
            this.lblActiveEnrollmentsTitle.Text = "Active Enrollments";
            this.lblActiveEnrollmentsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.pictureBox1, 0, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 2;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.Size = new System.Drawing.Size(672, 176);
            this.tableLayoutPanel3.TabIndex = 20;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(3, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(666, 73);
            this.label2.TabIndex = 14;
            this.label2.Text = "WELCOME :)";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::Training_Center_Management_System.Properties.Resources.logo_transparent;
            this.pictureBox1.Location = new System.Drawing.Point(3, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(666, 97);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 13;
            this.pictureBox1.TabStop = false;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(963, 406);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.pnlTimeAndUser);
            this.Controls.Add(this.lblDatetime);
            this.Controls.Add(this.menuStrip1);
            this.DoubleBuffered = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMain";
            this.Text = "Training Center";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.pnlTimeAndUser.ResumeLayout(false);
            this.pnlTimeAndUser.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.pnlStudentsCard.ResumeLayout(false);
            this.pnlInstructorsCard.ResumeLayout(false);
            this.pnlCoursesCard.ResumeLayout(false);
            this.pnlActiveEnrollmentsCard.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem studentsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem coursesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem enrollmentsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem monthlyReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem instructorReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem courseStatisticsToolStripMenuItem;
        private System.Windows.Forms.Label lblDatetime;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Panel pnlTimeAndUser;
        private System.Windows.Forms.ToolStripMenuItem instructorsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem peopleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem usersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem paymentsToolStripMenuItem;
        private System.Windows.Forms.Label lblUserTxt;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ToolStripMenuItem accountSettingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem currentUserInfoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changePasswordToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Panel pnlActiveEnrollmentsCard;
        private System.Windows.Forms.Label lblActiveEnrollmentsTitle;
        private System.Windows.Forms.Label lblActiveEnrollmentsCount;
        private System.Windows.Forms.Panel pnlCoursesCard;
        private System.Windows.Forms.Label lblCoursesTitle;
        private System.Windows.Forms.Label lblCoursesCount;
        private System.Windows.Forms.Panel pnlInstructorsCard;
        private System.Windows.Forms.Label lblInstructorsTitle;
        private System.Windows.Forms.Label lblInstructorsCount;
        private System.Windows.Forms.Panel pnlStudentsCard;
        private System.Windows.Forms.Label lblStudentsTitle;
        private System.Windows.Forms.Label lblStudentsCount;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

