namespace WinFormsApp2
{
    partial class DataView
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            panel4 = new Panel();
            panel5 = new Panel();
            panel6 = new Panel();
            dataGridView2 = new DataGridView();
            panel1 = new Panel();
            btnXuat2 = new Button();
            btnThem2 = new Button();
            btnMo2 = new Button();
            panel2 = new Panel();
            BtnXoa = new Button();
            BtnSua = new Button();
            cbBTT = new ComboBox();
            label1 = new Label();
            btnTim = new Button();
            textBoxTim = new TextBox();
            labelStatus = new Label();
            BtnThem = new Button();
            labelSD = new Label();
            dateTimeKT = new DateTimePicker();
            dateTimeBD = new DateTimePicker();
            cbBTLS = new ComboBox();
            cbBTKH = new ComboBox();
            txtBTHD = new TextBox();
            txtBMHD = new TextBox();
            labelTLS = new Label();
            labelTKH = new Label();
            labelTHD = new Label();
            labelMHD = new Label();
            panel3 = new Panel();
            dataGridView1 = new DataGridView();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(29, 60, 107);
            panel4.Controls.Add(panel5);
            panel4.Controls.Add(panel2);
            panel4.Dock = DockStyle.Right;
            panel4.Location = new Point(932, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(454, 774);
            panel4.TabIndex = 10;
            // 
            // panel5
            // 
            panel5.Controls.Add(panel6);
            panel5.Controls.Add(panel1);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(0, 335);
            panel5.Name = "panel5";
            panel5.Padding = new Padding(30);
            panel5.Size = new Size(454, 439);
            panel5.TabIndex = 10;
            // 
            // panel6
            // 
            panel6.Controls.Add(dataGridView2);
            panel6.Dock = DockStyle.Fill;
            panel6.Location = new Point(30, 62);
            panel6.Name = "panel6";
            panel6.Size = new Size(394, 347);
            panel6.TabIndex = 24;
            // 
            // dataGridView2
            // 
            dataGridViewCellStyle4.BackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle4.ForeColor = SystemColors.ActiveCaptionText;
            dataGridViewCellStyle4.SelectionBackColor = Color.Aquamarine;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.ActiveCaptionText;
            dataGridView2.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridView2.BackgroundColor = SystemColors.ActiveBorder;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(33, 52, 72);
            dataGridViewCellStyle5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(148, 180, 193);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(148, 180, 193);
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.ActiveCaptionText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = SystemColors.AppWorkspace;
            dataGridViewCellStyle6.SelectionBackColor = Color.Aquamarine;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.ActiveCaptionText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dataGridView2.DefaultCellStyle = dataGridViewCellStyle6;
            dataGridView2.Dock = DockStyle.Fill;
            dataGridView2.Location = new Point(0, 0);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.Size = new Size(394, 347);
            dataGridView2.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnXuat2);
            panel1.Controls.Add(btnThem2);
            panel1.Controls.Add(btnMo2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(30, 30);
            panel1.Name = "panel1";
            panel1.Size = new Size(394, 32);
            panel1.TabIndex = 23;
            // 
            // btnXuat2
            // 
            btnXuat2.AutoSize = true;
            btnXuat2.BackColor = Color.FromArgb(29, 60, 107);
            btnXuat2.Dock = DockStyle.Right;
            btnXuat2.FlatStyle = FlatStyle.Flat;
            btnXuat2.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnXuat2.ForeColor = Color.FromArgb(177, 148, 95);
            btnXuat2.Location = new Point(145, 0);
            btnXuat2.Margin = new Padding(5);
            btnXuat2.Name = "btnXuat2";
            btnXuat2.Size = new Size(83, 32);
            btnXuat2.TabIndex = 22;
            btnXuat2.Text = "Xuất";
            btnXuat2.UseVisualStyleBackColor = false;
            // 
            // btnThem2
            // 
            btnThem2.AutoSize = true;
            btnThem2.BackColor = Color.FromArgb(29, 60, 107);
            btnThem2.Dock = DockStyle.Right;
            btnThem2.FlatStyle = FlatStyle.Flat;
            btnThem2.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThem2.ForeColor = Color.FromArgb(177, 148, 95);
            btnThem2.Location = new Point(228, 0);
            btnThem2.Margin = new Padding(5);
            btnThem2.Name = "btnThem2";
            btnThem2.Size = new Size(83, 32);
            btnThem2.TabIndex = 20;
            btnThem2.Text = "Thêm";
            btnThem2.UseVisualStyleBackColor = false;
            btnThem2.Click += btnThem2_Click;
            // 
            // btnMo2
            // 
            btnMo2.AutoSize = true;
            btnMo2.BackColor = Color.FromArgb(29, 60, 107);
            btnMo2.Dock = DockStyle.Right;
            btnMo2.FlatStyle = FlatStyle.Flat;
            btnMo2.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMo2.ForeColor = Color.FromArgb(177, 148, 95);
            btnMo2.Location = new Point(311, 0);
            btnMo2.Margin = new Padding(5);
            btnMo2.Name = "btnMo2";
            btnMo2.Size = new Size(83, 32);
            btnMo2.TabIndex = 21;
            btnMo2.Text = "Mở";
            btnMo2.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(BtnXoa);
            panel2.Controls.Add(BtnSua);
            panel2.Controls.Add(cbBTT);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(btnTim);
            panel2.Controls.Add(textBoxTim);
            panel2.Controls.Add(labelStatus);
            panel2.Controls.Add(BtnThem);
            panel2.Controls.Add(labelSD);
            panel2.Controls.Add(dateTimeKT);
            panel2.Controls.Add(dateTimeBD);
            panel2.Controls.Add(cbBTLS);
            panel2.Controls.Add(cbBTKH);
            panel2.Controls.Add(txtBTHD);
            panel2.Controls.Add(txtBMHD);
            panel2.Controls.Add(labelTLS);
            panel2.Controls.Add(labelTKH);
            panel2.Controls.Add(labelTHD);
            panel2.Controls.Add(labelMHD);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(454, 335);
            panel2.TabIndex = 9;
            // 
            // BtnXoa
            // 
            BtnXoa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnXoa.BackColor = Color.FromArgb(29, 60, 107);
            BtnXoa.FlatStyle = FlatStyle.Flat;
            BtnXoa.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnXoa.ForeColor = Color.FromArgb(177, 148, 95);
            BtnXoa.Location = new Point(133, 64);
            BtnXoa.Margin = new Padding(5);
            BtnXoa.Name = "BtnXoa";
            BtnXoa.Size = new Size(90, 29);
            BtnXoa.TabIndex = 23;
            BtnXoa.Text = "Xóa";
            BtnXoa.UseVisualStyleBackColor = false;
            BtnXoa.Click += BtnXoa_Click;
            // 
            // BtnSua
            // 
            BtnSua.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnSua.BackColor = Color.FromArgb(29, 60, 107);
            BtnSua.FlatStyle = FlatStyle.Flat;
            BtnSua.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnSua.ForeColor = Color.FromArgb(177, 148, 95);
            BtnSua.Location = new Point(235, 64);
            BtnSua.Margin = new Padding(5);
            BtnSua.Name = "BtnSua";
            BtnSua.Size = new Size(90, 29);
            BtnSua.TabIndex = 22;
            BtnSua.Text = "Sửa";
            BtnSua.UseVisualStyleBackColor = false;
            BtnSua.Click += BtnSua_Click;
            // 
            // cbBTT
            // 
            cbBTT.BackColor = SystemColors.ButtonFace;
            cbBTT.FlatStyle = FlatStyle.Flat;
            cbBTT.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbBTT.FormattingEnabled = true;
            cbBTT.Location = new Point(174, 298);
            cbBTT.Name = "cbBTT";
            cbBTT.Size = new Size(251, 23);
            cbBTT.TabIndex = 21;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 14.25F);
            label1.ForeColor = Color.FromArgb(177, 148, 95);
            label1.Location = new Point(34, 300);
            label1.Name = "label1";
            label1.Size = new Size(91, 21);
            label1.TabIndex = 20;
            label1.Text = "Trạng Thái";
            // 
            // btnTim
            // 
            btnTim.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTim.BackColor = Color.FromArgb(29, 60, 107);
            btnTim.FlatStyle = FlatStyle.Flat;
            btnTim.Font = new Font("Times New Roman", 14.25F);
            btnTim.ForeColor = Color.FromArgb(177, 148, 95);
            btnTim.Location = new Point(337, 30);
            btnTim.Margin = new Padding(0);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(90, 29);
            btnTim.TabIndex = 6;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = false;
            btnTim.Click += btnTim_Click;
            // 
            // textBoxTim
            // 
            textBoxTim.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBoxTim.Font = new Font("Times New Roman", 14.25F);
            textBoxTim.Location = new Point(132, 31);
            textBoxTim.Margin = new Padding(0);
            textBoxTim.Name = "textBoxTim";
            textBoxTim.Size = new Size(205, 29);
            textBoxTim.TabIndex = 7;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Font = new Font("Times New Roman", 14.25F);
            labelStatus.ForeColor = Color.FromArgb(177, 148, 95);
            labelStatus.Location = new Point(34, 266);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(124, 21);
            labelStatus.TabIndex = 19;
            labelStatus.Text = "Ngày Kết Thúc";
            // 
            // BtnThem
            // 
            BtnThem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnThem.BackColor = Color.FromArgb(29, 60, 107);
            BtnThem.FlatStyle = FlatStyle.Flat;
            BtnThem.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnThem.ForeColor = Color.FromArgb(177, 148, 95);
            BtnThem.Location = new Point(337, 64);
            BtnThem.Margin = new Padding(5);
            BtnThem.Name = "BtnThem";
            BtnThem.Size = new Size(90, 29);
            BtnThem.TabIndex = 8;
            BtnThem.Text = "Thêm";
            BtnThem.UseVisualStyleBackColor = false;
            BtnThem.Click += BtnThem_Click;
            // 
            // labelSD
            // 
            labelSD.AutoSize = true;
            labelSD.Font = new Font("Times New Roman", 14.25F);
            labelSD.ForeColor = Color.FromArgb(177, 148, 95);
            labelSD.Location = new Point(34, 233);
            labelSD.Name = "labelSD";
            labelSD.Size = new Size(115, 21);
            labelSD.TabIndex = 18;
            labelSD.Text = "Ngày Bắt Đầu";
            // 
            // dateTimeKT
            // 
            dateTimeKT.Location = new Point(174, 264);
            dateTimeKT.Name = "dateTimeKT";
            dateTimeKT.Size = new Size(253, 23);
            dateTimeKT.TabIndex = 17;
            // 
            // dateTimeBD
            // 
            dateTimeBD.Location = new Point(174, 230);
            dateTimeBD.Name = "dateTimeBD";
            dateTimeBD.Size = new Size(253, 23);
            dateTimeBD.TabIndex = 1;
            // 
            // cbBTLS
            // 
            cbBTLS.BackColor = SystemColors.ButtonFace;
            cbBTLS.FlatStyle = FlatStyle.Flat;
            cbBTLS.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbBTLS.FormattingEnabled = true;
            cbBTLS.Location = new Point(176, 196);
            cbBTLS.Name = "cbBTLS";
            cbBTLS.Size = new Size(251, 23);
            cbBTLS.TabIndex = 16;
            // 
            // cbBTKH
            // 
            cbBTKH.BackColor = SystemColors.ButtonFace;
            cbBTKH.FlatStyle = FlatStyle.Flat;
            cbBTKH.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbBTKH.FormattingEnabled = true;
            cbBTKH.Location = new Point(176, 162);
            cbBTKH.Name = "cbBTKH";
            cbBTKH.Size = new Size(251, 23);
            cbBTKH.TabIndex = 15;
            // 
            // txtBTHD
            // 
            txtBTHD.BackColor = SystemColors.ButtonFace;
            txtBTHD.BorderStyle = BorderStyle.None;
            txtBTHD.Font = new Font("Times New Roman", 12F);
            txtBTHD.ForeColor = SystemColors.WindowText;
            txtBTHD.Location = new Point(176, 132);
            txtBTHD.Name = "txtBTHD";
            txtBTHD.Size = new Size(251, 19);
            txtBTHD.TabIndex = 14;
            // 
            // txtBMHD
            // 
            txtBMHD.BackColor = SystemColors.ButtonFace;
            txtBMHD.BorderStyle = BorderStyle.None;
            txtBMHD.Font = new Font("Times New Roman", 12F);
            txtBMHD.ForeColor = SystemColors.WindowText;
            txtBMHD.Location = new Point(176, 101);
            txtBMHD.Name = "txtBMHD";
            txtBMHD.Size = new Size(251, 19);
            txtBMHD.TabIndex = 13;
            // 
            // labelTLS
            // 
            labelTLS.AutoSize = true;
            labelTLS.Font = new Font("Times New Roman", 14.25F);
            labelTLS.ForeColor = Color.FromArgb(177, 148, 95);
            labelTLS.Location = new Point(34, 200);
            labelTLS.Name = "labelTLS";
            labelTLS.Size = new Size(103, 21);
            labelTLS.TabIndex = 12;
            labelTLS.Text = "Tên Luật Sư";
            // 
            // labelTKH
            // 
            labelTKH.AutoSize = true;
            labelTKH.Font = new Font("Times New Roman", 14.25F);
            labelTKH.ForeColor = Color.FromArgb(177, 148, 95);
            labelTKH.Location = new Point(34, 167);
            labelTKH.Name = "labelTKH";
            labelTKH.Size = new Size(136, 21);
            labelTKH.TabIndex = 11;
            labelTKH.Text = "Tên Khách Hàng";
            // 
            // labelTHD
            // 
            labelTHD.AutoSize = true;
            labelTHD.Font = new Font("Times New Roman", 14.25F);
            labelTHD.ForeColor = Color.FromArgb(177, 148, 95);
            labelTHD.Location = new Point(34, 134);
            labelTHD.Name = "labelTHD";
            labelTHD.Size = new Size(124, 21);
            labelTHD.TabIndex = 10;
            labelTHD.Text = "Tên Hợp Đồng";
            // 
            // labelMHD
            // 
            labelMHD.AutoSize = true;
            labelMHD.Font = new Font("Times New Roman", 14.25F);
            labelMHD.ForeColor = Color.FromArgb(177, 148, 95);
            labelMHD.Location = new Point(34, 101);
            labelMHD.Name = "labelMHD";
            labelMHD.Size = new Size(119, 21);
            labelMHD.TabIndex = 9;
            labelMHD.Text = "Mã Hợp Đồng";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(29, 60, 107);
            panel3.Controls.Add(dataGridView1);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(30);
            panel3.Size = new Size(932, 774);
            panel3.TabIndex = 11;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(30, 30);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(872, 714);
            dataGridView1.TabIndex = 0;
            // 
            // DataView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1386, 774);
            Controls.Add(panel3);
            Controls.Add(panel4);
            Name = "DataView";
            Text = "DataView";
            panel4.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel4;
        private Panel panel3;
        private DataGridView dataGridView2;
        private Button btnTim;
        private Button BtnThem;
        private Panel panel5;
        private Panel panel2;
        private Label labelTLS;
        private Label labelTKH;
        private Label labelTHD;
        private Label labelMHD;
        private TextBox txtBMHD;
        private DataGridView dataGridView1;
        private ComboBox cbBTKH;
        private TextBox txtBTHD;
        private ComboBox cbBTLS;
        private DateTimePicker dateTimeBD;
        private Label labelStatus;
        private Label labelSD;
        private DateTimePicker dateTimeKT;
        private Button btnXuat2;
        private Button btnMo2;
        private Button btnThem2;
        private Panel panel1;
        private Panel panel6;
        private Label label1;
        private ComboBox cbBTT;
        private Button BtnSua;
        private Button BtnXoa;
        private TextBox textBoxTim;
    }
}