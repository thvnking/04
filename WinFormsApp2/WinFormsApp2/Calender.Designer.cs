namespace WinFormsApp2
{
    partial class Calender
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
            txtBTim = new TextBox();
            btnTim = new Button();
            panel2 = new Panel();
            panel6 = new Panel();
            dataGridView1 = new DataGridView();
            panel3 = new Panel();
            panel4 = new Panel();
            buttonCapNhat = new Button();
            buttonXoa = new Button();
            dateTimePicker1 = new DateTimePicker();
            cbBTrangThai = new ComboBox();
            label1 = new Label();
            buttonTLH = new Button();
            txtBGhiChu = new TextBox();
            txtbThoiGian = new TextBox();
            txtBDiaDiem = new TextBox();
            cbBLuatSu = new ComboBox();
            cbBKhachHang = new ComboBox();
            labeGC = new Label();
            labelTKH = new Label();
            labelTLS = new Label();
            labelTG = new Label();
            labelDD = new Label();
            panel2.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // txtBTim
            // 
            txtBTim.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtBTim.Font = new Font("Times New Roman", 14.25F);
            txtBTim.Location = new Point(18, 31);
            txtBTim.Margin = new Padding(0);
            txtBTim.Name = "txtBTim";
            txtBTim.Size = new Size(260, 29);
            txtBTim.TabIndex = 5;
            // 
            // btnTim
            // 
            btnTim.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTim.BackColor = Color.FromArgb(29, 60, 107);
            btnTim.FlatStyle = FlatStyle.Flat;
            btnTim.Font = new Font("Times New Roman", 14.25F);
            btnTim.ForeColor = Color.FromArgb(177, 148, 95);
            btnTim.Location = new Point(278, 31);
            btnTim.Margin = new Padding(0);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(129, 29);
            btnTim.TabIndex = 2;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = false;
            btnTim.Click += btnTim_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(29, 60, 107);
            panel2.Controls.Add(panel6);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(30);
            panel2.Size = new Size(735, 486);
            panel2.TabIndex = 11;
            // 
            // panel6
            // 
            panel6.Controls.Add(dataGridView1);
            panel6.Dock = DockStyle.Fill;
            panel6.Location = new Point(30, 30);
            panel6.Name = "panel6";
            panel6.Size = new Size(675, 426);
            panel6.TabIndex = 3;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(675, 426);
            dataGridView1.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(29, 60, 107);
            panel3.Controls.Add(panel2);
            panel3.Controls.Add(panel4);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(1167, 486);
            panel3.TabIndex = 12;
            // 
            // panel4
            // 
            panel4.Controls.Add(buttonCapNhat);
            panel4.Controls.Add(buttonXoa);
            panel4.Controls.Add(txtBTim);
            panel4.Controls.Add(dateTimePicker1);
            panel4.Controls.Add(cbBTrangThai);
            panel4.Controls.Add(btnTim);
            panel4.Controls.Add(label1);
            panel4.Controls.Add(buttonTLH);
            panel4.Controls.Add(txtBGhiChu);
            panel4.Controls.Add(txtbThoiGian);
            panel4.Controls.Add(txtBDiaDiem);
            panel4.Controls.Add(cbBLuatSu);
            panel4.Controls.Add(cbBKhachHang);
            panel4.Controls.Add(labeGC);
            panel4.Controls.Add(labelTKH);
            panel4.Controls.Add(labelTLS);
            panel4.Controls.Add(labelTG);
            panel4.Controls.Add(labelDD);
            panel4.Dock = DockStyle.Right;
            panel4.Location = new Point(735, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(432, 486);
            panel4.TabIndex = 0;
            // 
            // buttonCapNhat
            // 
            buttonCapNhat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCapNhat.BackColor = Color.FromArgb(29, 60, 107);
            buttonCapNhat.FlatStyle = FlatStyle.Flat;
            buttonCapNhat.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonCapNhat.ForeColor = Color.FromArgb(177, 148, 95);
            buttonCapNhat.Location = new Point(18, 73);
            buttonCapNhat.Margin = new Padding(0);
            buttonCapNhat.Name = "buttonCapNhat";
            buttonCapNhat.Size = new Size(129, 33);
            buttonCapNhat.TabIndex = 26;
            buttonCapNhat.Text = "Cập Nhật";
            buttonCapNhat.UseVisualStyleBackColor = false;
            buttonCapNhat.Click += buttonCapNhat_Click;
            // 
            // buttonXoa
            // 
            buttonXoa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonXoa.BackColor = Color.FromArgb(29, 60, 107);
            buttonXoa.FlatStyle = FlatStyle.Flat;
            buttonXoa.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonXoa.ForeColor = Color.FromArgb(177, 148, 95);
            buttonXoa.Location = new Point(148, 73);
            buttonXoa.Margin = new Padding(0);
            buttonXoa.Name = "buttonXoa";
            buttonXoa.Size = new Size(129, 33);
            buttonXoa.TabIndex = 25;
            buttonXoa.Text = "Xóa";
            buttonXoa.UseVisualStyleBackColor = false;
            buttonXoa.Click += buttonXoa_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(235, 244);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(173, 23);
            dateTimePicker1.TabIndex = 24;
            // 
            // cbBTrangThai
            // 
            cbBTrangThai.FormattingEnabled = true;
            cbBTrangThai.Location = new Point(130, 433);
            cbBTrangThai.Name = "cbBTrangThai";
            cbBTrangThai.Size = new Size(277, 23);
            cbBTrangThai.TabIndex = 23;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 14.25F);
            label1.ForeColor = Color.FromArgb(177, 148, 95);
            label1.Location = new Point(17, 435);
            label1.Margin = new Padding(3, 30, 3, 30);
            label1.Name = "label1";
            label1.Size = new Size(91, 21);
            label1.TabIndex = 22;
            label1.Text = "Trạng Thái";
            // 
            // buttonTLH
            // 
            buttonTLH.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonTLH.BackColor = Color.FromArgb(29, 60, 107);
            buttonTLH.FlatStyle = FlatStyle.Flat;
            buttonTLH.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonTLH.ForeColor = Color.FromArgb(177, 148, 95);
            buttonTLH.Location = new Point(278, 73);
            buttonTLH.Margin = new Padding(0);
            buttonTLH.Name = "buttonTLH";
            buttonTLH.Size = new Size(129, 33);
            buttonTLH.TabIndex = 6;
            buttonTLH.Text = "Tạo Lịch Hẹn";
            buttonTLH.UseVisualStyleBackColor = false;
            buttonTLH.Click += buttonTLH_Click;
            // 
            // txtBGhiChu
            // 
            txtBGhiChu.Location = new Point(131, 285);
            txtBGhiChu.Multiline = true;
            txtBGhiChu.Name = "txtBGhiChu";
            txtBGhiChu.Size = new Size(277, 130);
            txtBGhiChu.TabIndex = 21;
            // 
            // txtbThoiGian
            // 
            txtbThoiGian.Location = new Point(131, 244);
            txtbThoiGian.Name = "txtbThoiGian";
            txtbThoiGian.Size = new Size(100, 23);
            txtbThoiGian.TabIndex = 20;
            // 
            // txtBDiaDiem
            // 
            txtBDiaDiem.Location = new Point(131, 201);
            txtBDiaDiem.Name = "txtBDiaDiem";
            txtBDiaDiem.Size = new Size(277, 23);
            txtBDiaDiem.TabIndex = 19;
            // 
            // cbBLuatSu
            // 
            cbBLuatSu.FormattingEnabled = true;
            cbBLuatSu.Location = new Point(131, 161);
            cbBLuatSu.Name = "cbBLuatSu";
            cbBLuatSu.Size = new Size(277, 23);
            cbBLuatSu.TabIndex = 18;
            // 
            // cbBKhachHang
            // 
            cbBKhachHang.FormattingEnabled = true;
            cbBKhachHang.Location = new Point(131, 121);
            cbBKhachHang.Name = "cbBKhachHang";
            cbBKhachHang.Size = new Size(277, 23);
            cbBKhachHang.TabIndex = 17;
            // 
            // labeGC
            // 
            labeGC.AutoSize = true;
            labeGC.Font = new Font("Times New Roman", 14.25F);
            labeGC.ForeColor = Color.FromArgb(177, 148, 95);
            labeGC.Location = new Point(18, 285);
            labeGC.Margin = new Padding(3, 30, 3, 30);
            labeGC.Name = "labeGC";
            labeGC.Size = new Size(73, 21);
            labeGC.TabIndex = 15;
            labeGC.Text = "Ghi Chú";
            // 
            // labelTKH
            // 
            labelTKH.AutoSize = true;
            labelTKH.Font = new Font("Times New Roman", 14.25F);
            labelTKH.ForeColor = Color.FromArgb(177, 148, 95);
            labelTKH.Location = new Point(18, 123);
            labelTKH.Margin = new Padding(3, 30, 3, 30);
            labelTKH.Name = "labelTKH";
            labelTKH.Size = new Size(102, 21);
            labelTKH.TabIndex = 14;
            labelTKH.Text = "Khách Hàng";
            // 
            // labelTLS
            // 
            labelTLS.AutoSize = true;
            labelTLS.Font = new Font("Times New Roman", 14.25F);
            labelTLS.ForeColor = Color.FromArgb(177, 148, 95);
            labelTLS.Location = new Point(18, 165);
            labelTLS.Margin = new Padding(3, 30, 3, 30);
            labelTLS.Name = "labelTLS";
            labelTLS.Size = new Size(69, 21);
            labelTLS.TabIndex = 13;
            labelTLS.Text = "Luật Sư";
            // 
            // labelTG
            // 
            labelTG.AutoSize = true;
            labelTG.Font = new Font("Times New Roman", 14.25F);
            labelTG.ForeColor = Color.FromArgb(177, 148, 95);
            labelTG.Location = new Point(18, 246);
            labelTG.Margin = new Padding(3, 30, 3, 30);
            labelTG.Name = "labelTG";
            labelTG.Size = new Size(85, 21);
            labelTG.TabIndex = 12;
            labelTG.Text = "Thời Gian";
            // 
            // labelDD
            // 
            labelDD.AutoSize = true;
            labelDD.Font = new Font("Times New Roman", 14.25F);
            labelDD.ForeColor = Color.FromArgb(177, 148, 95);
            labelDD.Location = new Point(18, 204);
            labelDD.Margin = new Padding(3, 30, 3, 30);
            labelDD.Name = "labelDD";
            labelDD.Size = new Size(81, 21);
            labelDD.TabIndex = 11;
            labelDD.Text = "Địa Điểm";
            // 
            // Calender
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1167, 486);
            Controls.Add(panel3);
            Name = "Calender";
            Text = "Calender";
            Load += Calender_Load_1;
            panel2.ResumeLayout(false);
            panel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel3.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button btnTim;
        private TextBox txtBTim;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Label labelTKH;
        private Label labelTLS;
        private Label labelTG;
        private Label labelDD;
        private Label labeGC;
        private Button buttonTLH;
        private TextBox txtBGhiChu;
        private TextBox txtbThoiGian;
        private TextBox txtBDiaDiem;
        private ComboBox cbBLuatSu;
        private ComboBox cbBKhachHang;
        private ComboBox cbBTrangThai;
        private Label label1;
        private Panel panel6;
        private DataGridView dataGridView1;
        private DateTimePicker dateTimePicker1;
        private Button buttonCapNhat;
        private Button buttonXoa;
    }
}