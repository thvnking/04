namespace WinFormsApp2
{
    partial class Form1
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            BtnThem = new Button();
            panel4 = new Panel();
            dataGridView1 = new DataGridView();
            textBoxTim = new TextBox();
            btnTim = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            dataGridView2 = new DataGridView();
            panel3 = new Panel();
            BtnSua = new Button();
            BtnXoa = new Button();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // BtnThem
            // 
            BtnThem.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnThem.BackColor = Color.FromArgb(29, 60, 107);
            BtnThem.FlatStyle = FlatStyle.Flat;
            BtnThem.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnThem.ForeColor = Color.FromArgb(177, 148, 95);
            BtnThem.Location = new Point(208, 64);
            BtnThem.Margin = new Padding(5);
            BtnThem.Name = "BtnThem";
            BtnThem.Size = new Size(90, 29);
            BtnThem.TabIndex = 3;
            BtnThem.Text = "Thêm";
            BtnThem.UseVisualStyleBackColor = false;
            BtnThem.Click += BtnThem_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(29, 60, 107);
            panel4.Controls.Add(dataGridView1);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(0, 104);
            panel4.Name = "panel4";
            panel4.Padding = new Padding(30, 0, 30, 30);
            panel4.Size = new Size(1111, 619);
            panel4.TabIndex = 6;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.FromArgb(234, 224, 207);
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.AppWorkspace;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.ActiveCaptionText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(30, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1051, 589);
            dataGridView1.TabIndex = 0;
            // 
            // textBoxTim
            // 
            textBoxTim.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBoxTim.Font = new Font("Times New Roman", 14.25F);
            textBoxTim.Location = new Point(8, 30);
            textBoxTim.Margin = new Padding(0);
            textBoxTim.Name = "textBoxTim";
            textBoxTim.Size = new Size(200, 29);
            textBoxTim.TabIndex = 5;
            // 
            // btnTim
            // 
            btnTim.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTim.BackColor = Color.FromArgb(29, 60, 107);
            btnTim.FlatStyle = FlatStyle.Flat;
            btnTim.Font = new Font("Times New Roman", 14.25F);
            btnTim.ForeColor = Color.FromArgb(177, 148, 95);
            btnTim.Location = new Point(208, 30);
            btnTim.Margin = new Padding(0);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(90, 29);
            btnTim.TabIndex = 2;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(29, 60, 107);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(panel3);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1111, 104);
            panel1.TabIndex = 9;
            // 
            // panel2
            // 
            panel2.AutoScroll = true;
            panel2.AutoSize = true;
            panel2.BackColor = Color.FromArgb(29, 60, 107);
            panel2.Controls.Add(dataGridView2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(30, 30, 10, 10);
            panel2.Size = new Size(783, 104);
            panel2.TabIndex = 9;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Dock = DockStyle.Fill;
            dataGridView2.Location = new Point(30, 30);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.Size = new Size(743, 64);
            dataGridView2.TabIndex = 8;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(29, 60, 107);
            panel3.Controls.Add(BtnThem);
            panel3.Controls.Add(BtnSua);
            panel3.Controls.Add(btnTim);
            panel3.Controls.Add(textBoxTim);
            panel3.Controls.Add(BtnXoa);
            panel3.Dock = DockStyle.Right;
            panel3.Location = new Point(783, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(328, 104);
            panel3.TabIndex = 10;
            // 
            // BtnSua
            // 
            BtnSua.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnSua.BackColor = Color.FromArgb(29, 60, 107);
            BtnSua.FlatStyle = FlatStyle.Flat;
            BtnSua.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnSua.ForeColor = Color.FromArgb(177, 148, 95);
            BtnSua.Location = new Point(108, 64);
            BtnSua.Margin = new Padding(5);
            BtnSua.Name = "BtnSua";
            BtnSua.Size = new Size(90, 29);
            BtnSua.TabIndex = 6;
            BtnSua.Text = "Sửa";
            BtnSua.UseVisualStyleBackColor = false;
            // 
            // BtnXoa
            // 
            BtnXoa.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnXoa.BackColor = Color.FromArgb(29, 60, 107);
            BtnXoa.FlatStyle = FlatStyle.Flat;
            BtnXoa.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnXoa.ForeColor = Color.FromArgb(177, 148, 95);
            BtnXoa.Location = new Point(8, 64);
            BtnXoa.Margin = new Padding(5);
            BtnXoa.Name = "BtnXoa";
            BtnXoa.Size = new Size(90, 29);
            BtnXoa.TabIndex = 7;
            BtnXoa.Text = "Xóa";
            BtnXoa.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 224, 207);
            ClientSize = new Size(1111, 723);
            Controls.Add(panel4);
            Controls.Add(panel1);
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.AppWorkspace;
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Form1";
            panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button BtnThem;
        private Panel panel4;
        private Label label1;
        private DataGridView dataGridView1;
        private TextBox textBoxTim;
        private Button btnTim;
        private Panel panel1;
        private Button BtnXoa;
        private Button BtnSua;
        private Panel panel2;
        private DataGridView dataGridView2;
        private Panel panel3;
    }
}