namespace Həftəlik_iş_planlayıcı_sistem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            btnAdd = new Button();
            txtTime = new MaskedTextBox();
            cmbPriority = new ComboBox();
            cmbCategory = new ComboBox();
            cmbDay = new ComboBox();
            txtTitle = new TextBox();
            label2 = new Label();
            panel2 = new Panel();
            lblWeekRange = new Label();
            btnNextWeek = new Button();
            btnPrevWeek = new Button();
            btnCurrentWeek = new Button();
            label1 = new Label();
            panel3 = new Panel();
            lblOpen = new Label();
            lblCompleted = new Label();
            lblTotal = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel4 = new Panel();
            label12 = new Label();
            panel5 = new Panel();
            label13 = new Label();
            panel6 = new Panel();
            label14 = new Label();
            panel7 = new Panel();
            label15 = new Label();
            panel8 = new Panel();
            label16 = new Label();
            panel9 = new Panel();
            label17 = new Label();
            panel10 = new Panel();
            label18 = new Label();
            flpDay1 = new FlowLayoutPanel();
            flpDay2 = new FlowLayoutPanel();
            flpDay3 = new FlowLayoutPanel();
            flpDay4 = new FlowLayoutPanel();
            flpDay5 = new FlowLayoutPanel();
            flpDay6 = new FlowLayoutPanel();
            flpDay7 = new FlowLayoutPanel();
            lblStatus = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            panel7.SuspendLayout();
            panel8.SuspendLayout();
            panel9.SuspendLayout();
            panel10.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLight;
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(txtTime);
            panel1.Controls.Add(cmbPriority);
            panel1.Controls.Add(cmbCategory);
            panel1.Controls.Add(cmbDay);
            panel1.Controls.Add(txtTitle);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(23, 66);
            panel1.Name = "panel1";
            panel1.Size = new Size(334, 495);
            panel1.TabIndex = 0;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(32, 349);
            label7.Name = "label7";
            label7.Size = new Size(43, 20);
            label7.TabIndex = 11;
            label7.Text = "Vaxt:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(31, 280);
            label6.Name = "label6";
            label6.Size = new Size(69, 20);
            label6.TabIndex = 10;
            label6.Text = "Prioritet:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(31, 206);
            label5.Name = "label5";
            label5.Size = new Size(87, 20);
            label5.TabIndex = 9;
            label5.Text = "Kateqoriya:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(31, 142);
            label4.Name = "label4";
            label4.Size = new Size(41, 20);
            label4.TabIndex = 8;
            label4.Text = "Gün:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(31, 75);
            label3.Name = "label3";
            label3.Size = new Size(91, 20);
            label3.TabIndex = 7;
            label3.Text = "Tapşırıq adı:";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.SteelBlue;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(66, 427);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(186, 54);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Əlavə et";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtTime
            // 
            txtTime.Location = new Point(29, 372);
            txtTime.Mask = "00:00";
            txtTime.Name = "txtTime";
            txtTime.Size = new Size(256, 27);
            txtTime.TabIndex = 5;
            txtTime.ValidatingType = typeof(DateTime);
            // 
            // cmbPriority
            // 
            cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPriority.FormattingEnabled = true;
            cmbPriority.Items.AddRange(new object[] { "Yüksək", "Orta", "Aşağı" });
            cmbPriority.Location = new Point(29, 303);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.Size = new Size(256, 28);
            cmbPriority.TabIndex = 4;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "İş", "Dərs", "Şəxsi" });
            cmbCategory.Location = new Point(29, 235);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(256, 28);
            cmbCategory.TabIndex = 3;
            // 
            // cmbDay
            // 
            cmbDay.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDay.FormattingEnabled = true;
            cmbDay.Items.AddRange(new object[] { "Bazar ertəsi", "Çərşənbə axşamı", "Çərşənbə", "Cümə axşamı", "Cümə", "Şənbə", "Bazar" });
            cmbDay.Location = new Point(29, 165);
            cmbDay.Name = "cmbDay";
            cmbDay.Size = new Size(256, 28);
            cmbDay.TabIndex = 2;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(29, 104);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(256, 27);
            txtTitle.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(26, 21);
            label2.Name = "label2";
            label2.Size = new Size(264, 32);
            label2.TabIndex = 0;
            label2.Text = "Yeni tapşırıq əlavə et";
            // 
            // panel2
            // 
            panel2.BackColor = Color.SteelBlue;
            panel2.Controls.Add(lblWeekRange);
            panel2.Controls.Add(btnNextWeek);
            panel2.Controls.Add(btnPrevWeek);
            panel2.Controls.Add(btnCurrentWeek);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(379, 26);
            panel2.Name = "panel2";
            panel2.Size = new Size(1160, 139);
            panel2.TabIndex = 1;
            // 
            // lblWeekRange
            // 
            lblWeekRange.AutoSize = true;
            lblWeekRange.ForeColor = Color.White;
            lblWeekRange.Location = new Point(49, 88);
            lblWeekRange.Name = "lblWeekRange";
            lblWeekRange.Size = new Size(145, 20);
            lblWeekRange.TabIndex = 5;
            lblWeekRange.Text = "21 – 27 Dekabr 2026";
            // 
            // btnNextWeek
            // 
            btnNextWeek.BackColor = Color.Navy;
            btnNextWeek.FlatStyle = FlatStyle.Flat;
            btnNextWeek.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNextWeek.Location = new Point(996, 54);
            btnNextWeek.Name = "btnNextWeek";
            btnNextWeek.Size = new Size(37, 35);
            btnNextWeek.TabIndex = 3;
            btnNextWeek.Text = ">";
            btnNextWeek.UseVisualStyleBackColor = false;
            btnNextWeek.Click += btnNextWeek_Click;
            // 
            // btnPrevWeek
            // 
            btnPrevWeek.BackColor = Color.Navy;
            btnPrevWeek.FlatStyle = FlatStyle.Flat;
            btnPrevWeek.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrevWeek.Location = new Point(944, 54);
            btnPrevWeek.Name = "btnPrevWeek";
            btnPrevWeek.Size = new Size(37, 35);
            btnPrevWeek.TabIndex = 2;
            btnPrevWeek.Text = "<";
            btnPrevWeek.UseVisualStyleBackColor = false;
            btnPrevWeek.Click += btnPrevWeek_Click;
            // 
            // btnCurrentWeek
            // 
            btnCurrentWeek.BackColor = Color.Navy;
            btnCurrentWeek.FlatStyle = FlatStyle.Flat;
            btnCurrentWeek.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCurrentWeek.Location = new Point(810, 54);
            btnCurrentWeek.Name = "btnCurrentWeek";
            btnCurrentWeek.Size = new Size(116, 35);
            btnCurrentWeek.TabIndex = 1;
            btnCurrentWeek.Text = "Cari həftə";
            btnCurrentWeek.UseVisualStyleBackColor = false;
            btnCurrentWeek.Click += btnCurrentWeek_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(26, 19);
            label1.Name = "label1";
            label1.Size = new Size(405, 51);
            label1.TabIndex = 0;
            label1.Text = "Həftəlik iş planlayıcı";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ControlLight;
            panel3.Controls.Add(lblOpen);
            panel3.Controls.Add(lblCompleted);
            panel3.Controls.Add(lblTotal);
            panel3.Controls.Add(label11);
            panel3.Controls.Add(label10);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(label8);
            panel3.Location = new Point(23, 630);
            panel3.Name = "panel3";
            panel3.Size = new Size(334, 182);
            panel3.TabIndex = 2;
            // 
            // lblOpen
            // 
            lblOpen.AutoSize = true;
            lblOpen.Location = new Point(166, 132);
            lblOpen.Name = "lblOpen";
            lblOpen.Size = new Size(17, 20);
            lblOpen.TabIndex = 6;
            lblOpen.Text = "0";
            // 
            // lblCompleted
            // 
            lblCompleted.AutoSize = true;
            lblCompleted.Location = new Point(166, 99);
            lblCompleted.Name = "lblCompleted";
            lblCompleted.Size = new Size(17, 20);
            lblCompleted.TabIndex = 5;
            lblCompleted.Text = "0";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(166, 67);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(17, 20);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "0";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(32, 129);
            label11.Name = "label11";
            label11.Size = new Size(47, 23);
            label11.TabIndex = 3;
            label11.Text = "Açıq:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(32, 97);
            label10.Name = "label10";
            label10.Size = new Size(111, 23);
            label10.TabIndex = 2;
            label10.Text = "Tamamlanan:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(32, 63);
            label9.Name = "label9";
            label9.Size = new Size(95, 25);
            label9.TabIndex = 1;
            label9.Text = "Tapşırıqlar:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(22, 19);
            label8.Name = "label8";
            label8.Size = new Size(127, 32);
            label8.TabIndex = 0;
            label8.Text = "Statistika";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 7;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857113F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857161F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857161F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857161F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857161F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857161F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857132F));
            tableLayoutPanel1.Controls.Add(panel4, 0, 0);
            tableLayoutPanel1.Controls.Add(panel5, 1, 0);
            tableLayoutPanel1.Controls.Add(panel6, 2, 0);
            tableLayoutPanel1.Controls.Add(panel7, 3, 0);
            tableLayoutPanel1.Controls.Add(panel8, 4, 0);
            tableLayoutPanel1.Controls.Add(panel9, 5, 0);
            tableLayoutPanel1.Controls.Add(panel10, 6, 0);
            tableLayoutPanel1.Controls.Add(flpDay1, 0, 1);
            tableLayoutPanel1.Controls.Add(flpDay2, 1, 1);
            tableLayoutPanel1.Controls.Add(flpDay3, 2, 1);
            tableLayoutPanel1.Controls.Add(flpDay4, 3, 1);
            tableLayoutPanel1.Controls.Add(flpDay5, 4, 1);
            tableLayoutPanel1.Controls.Add(flpDay6, 5, 1);
            tableLayoutPanel1.Controls.Add(flpDay7, 6, 1);
            tableLayoutPanel1.Location = new Point(379, 187);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1160, 601);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // panel4
            // 
            panel4.BackColor = Color.DarkGray;
            panel4.Controls.Add(label12);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(3, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(159, 49);
            panel4.TabIndex = 4;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(14, 10);
            label12.Name = "label12";
            label12.Size = new Size(76, 28);
            label12.TabIndex = 0;
            label12.Text = "B.E. 21";
            // 
            // panel5
            // 
            panel5.BackColor = Color.DarkGray;
            panel5.Controls.Add(label13);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(168, 3);
            panel5.Name = "panel5";
            panel5.Size = new Size(159, 49);
            panel5.TabIndex = 5;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(15, 10);
            label13.Name = "label13";
            label13.Size = new Size(78, 28);
            label13.TabIndex = 1;
            label13.Text = "Ç.A. 22";
            // 
            // panel6
            // 
            panel6.BackColor = Color.DarkGray;
            panel6.Controls.Add(label14);
            panel6.Dock = DockStyle.Fill;
            panel6.Location = new Point(333, 3);
            panel6.Name = "panel6";
            panel6.Size = new Size(159, 49);
            panel6.TabIndex = 6;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(16, 10);
            label14.Name = "label14";
            label14.Size = new Size(59, 28);
            label14.TabIndex = 1;
            label14.Text = "Ç. 23";
            // 
            // panel7
            // 
            panel7.BackColor = Color.DarkGray;
            panel7.Controls.Add(label15);
            panel7.Dock = DockStyle.Fill;
            panel7.Location = new Point(498, 3);
            panel7.Name = "panel7";
            panel7.Size = new Size(159, 49);
            panel7.TabIndex = 7;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(16, 10);
            label15.Name = "label15";
            label15.Size = new Size(78, 28);
            label15.TabIndex = 1;
            label15.Text = "C.A. 24";
            // 
            // panel8
            // 
            panel8.BackColor = Color.DarkGray;
            panel8.Controls.Add(label16);
            panel8.Dock = DockStyle.Fill;
            panel8.Location = new Point(663, 3);
            panel8.Name = "panel8";
            panel8.Size = new Size(159, 49);
            panel8.TabIndex = 8;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(16, 10);
            label16.Name = "label16";
            label16.Size = new Size(59, 28);
            label16.TabIndex = 1;
            label16.Text = "C. 25";
            // 
            // panel9
            // 
            panel9.BackColor = Color.DarkGray;
            panel9.Controls.Add(label17);
            panel9.Dock = DockStyle.Fill;
            panel9.Location = new Point(828, 3);
            panel9.Name = "panel9";
            panel9.Size = new Size(159, 49);
            panel9.TabIndex = 9;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.Location = new Point(18, 10);
            label17.Name = "label17";
            label17.Size = new Size(58, 28);
            label17.TabIndex = 1;
            label17.Text = "Ş. 26";
            // 
            // panel10
            // 
            panel10.BackColor = Color.DarkGray;
            panel10.Controls.Add(label18);
            panel10.Dock = DockStyle.Fill;
            panel10.Location = new Point(993, 3);
            panel10.Name = "panel10";
            panel10.Size = new Size(164, 49);
            panel10.TabIndex = 10;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.Location = new Point(15, 10);
            label18.Name = "label18";
            label18.Size = new Size(60, 28);
            label18.TabIndex = 1;
            label18.Text = "B. 27";
            // 
            // flpDay1
            // 
            flpDay1.AutoScroll = true;
            flpDay1.Dock = DockStyle.Fill;
            flpDay1.FlowDirection = FlowDirection.TopDown;
            flpDay1.Location = new Point(3, 58);
            flpDay1.Name = "flpDay1";
            flpDay1.Size = new Size(159, 540);
            flpDay1.TabIndex = 11;
            flpDay1.WrapContents = false;
            // 
            // flpDay2
            // 
            flpDay2.AutoScroll = true;
            flpDay2.Dock = DockStyle.Fill;
            flpDay2.FlowDirection = FlowDirection.TopDown;
            flpDay2.Location = new Point(168, 58);
            flpDay2.Name = "flpDay2";
            flpDay2.Size = new Size(159, 540);
            flpDay2.TabIndex = 12;
            flpDay2.WrapContents = false;
            // 
            // flpDay3
            // 
            flpDay3.AutoScroll = true;
            flpDay3.Dock = DockStyle.Fill;
            flpDay3.FlowDirection = FlowDirection.TopDown;
            flpDay3.Location = new Point(333, 58);
            flpDay3.Name = "flpDay3";
            flpDay3.Size = new Size(159, 540);
            flpDay3.TabIndex = 13;
            flpDay3.WrapContents = false;
            // 
            // flpDay4
            // 
            flpDay4.AutoScroll = true;
            flpDay4.Dock = DockStyle.Fill;
            flpDay4.FlowDirection = FlowDirection.TopDown;
            flpDay4.Location = new Point(498, 58);
            flpDay4.Name = "flpDay4";
            flpDay4.Size = new Size(159, 540);
            flpDay4.TabIndex = 14;
            flpDay4.WrapContents = false;
            // 
            // flpDay5
            // 
            flpDay5.AutoScroll = true;
            flpDay5.Dock = DockStyle.Fill;
            flpDay5.FlowDirection = FlowDirection.TopDown;
            flpDay5.Location = new Point(663, 58);
            flpDay5.Name = "flpDay5";
            flpDay5.Size = new Size(159, 540);
            flpDay5.TabIndex = 15;
            flpDay5.WrapContents = false;
            // 
            // flpDay6
            // 
            flpDay6.AutoScroll = true;
            flpDay6.Dock = DockStyle.Fill;
            flpDay6.FlowDirection = FlowDirection.TopDown;
            flpDay6.Location = new Point(828, 58);
            flpDay6.Name = "flpDay6";
            flpDay6.Size = new Size(159, 540);
            flpDay6.TabIndex = 16;
            flpDay6.WrapContents = false;
            // 
            // flpDay7
            // 
            flpDay7.AutoScroll = true;
            flpDay7.Dock = DockStyle.Fill;
            flpDay7.FlowDirection = FlowDirection.TopDown;
            flpDay7.Location = new Point(993, 58);
            flpDay7.Name = "flpDay7";
            flpDay7.Size = new Size(164, 540);
            flpDay7.TabIndex = 17;
            flpDay7.WrapContents = false;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(1189, 815);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(350, 20);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Hazırdır. Ümumi Tapşırıqlar: 0 | Cəmi: 0 Tamamlandı";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGray;
            ClientSize = new Size(1580, 862);
            Controls.Add(lblStatus);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Həftəlik iş planlayıcı";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label2;
        private Panel panel2;
        private Label label1;
        private Panel panel3;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Button btnAdd;
        private MaskedTextBox txtTime;
        private ComboBox cmbPriority;
        private ComboBox cmbCategory;
        private ComboBox cmbDay;
        private TextBox txtTitle;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel4;
        private Label label12;
        private Panel panel5;
        private Label label13;
        private Panel panel6;
        private Label label14;
        private Panel panel7;
        private Label label15;
        private Panel panel8;
        private Label label16;
        private Panel panel9;
        private Label label17;
        private Panel panel10;
        private Label label18;
        private FlowLayoutPanel flpDay1;
        private FlowLayoutPanel flpDay2;
        private FlowLayoutPanel flpDay3;
        private FlowLayoutPanel flpDay4;
        private FlowLayoutPanel flpDay5;
        private FlowLayoutPanel flpDay6;
        private FlowLayoutPanel flpDay7;
        private Label lblOpen;
        private Label lblCompleted;
        private Label lblTotal;
        private Button btnPrevWeek;
        private Button btnCurrentWeek;
        private Label lblStatus;
        private Button btnNextWeek;
        private Label lblWeekRange;
    }
}
