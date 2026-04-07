using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Account : Form
    {
        private DataConnection db = new DataConnection();
        private int loggedInLawyerId = 1;
        private Form activeForm = null;

        public Account()
        {
            InitializeComponent();
            this.Load += Account_Load;
        }

        private void Account_Load(object sender, EventArgs e)
        {
            ShowLawyerProfile();
            LoadDefaultView();
        }

        private void LoadDefaultView()
        {
            buttonLH_Click(null, null);
        }

        private void openChildForm(Form childForm)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panel4.Controls.Clear();
            panel4.Controls.Add(childForm);
            panel4.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void ShowLawyerProfile()
        {
            string sql = $"SELECT * FROM lawyers WHERE lawyer_id = {loggedInLawyerId}";
            DataTable dt = db.GetDataTable(sql);

            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                labelHVT.Text = r["full_name"]?.ToString();
                labelE.Text = r["email"]?.ToString();
                labelSTD.Text = r["phone"]?.ToString();
                labelCM.Text = r["specialization"]?.ToString();

                string status = r["status"]?.ToString();
                labelTT.Text = (status == "active") ? "Đang hoạt động" : "Tạm nghỉ";

                if (r["experience_years"] != DBNull.Value)
                {
                    labelNKN.Text = r["experience_years"].ToString() + " Năm";
                }
            }
        }

        private void buttonLH_Click(object sender, EventArgs e)
        {
            Calender frm = new Calender();
            openChildForm(frm);

            string sql = $@"SELECT 
                                a.appointment_id AS [Mã Lịch], 
                                c.full_name AS [Khách Hàng], 
                                a.appointment_date AS [Thời Gian], 
                                a.location AS [Địa Điểm], 
                                a.status AS [Trạng Thái]
                            FROM appointments a
                            JOIN clients c ON a.client_id = c.client_id
                            WHERE a.lawyer_id = {loggedInLawyerId}
                            ORDER BY a.appointment_date DESC";

            frm.LoadData(sql);
            label1.Text = "DANH SÁCH LỊCH HẸN";
            HighlightButton(buttonLH);
        }

        private void buttonHD_Click(object sender, EventArgs e)
        {
            DataView frm = new DataView();
            openChildForm(frm);

            string sql = $@"SELECT 
                                contract_id AS [Mã HĐ], 
                                contract_title AS [Tiêu Đề], 
                                contract_value AS [Giá Trị], 
                                start_date AS [Ngày Ký], 
                                status AS [Trạng Thái]
                            FROM contracts 
                            WHERE lawyer_id = {loggedInLawyerId}
                            ORDER BY created_at DESC";

            frm.LoadData(sql);
            label1.Text = "DANH SÁCH HỢP ĐỒNG";
            HighlightButton(buttonHD);
        }

        private void HighlightButton(Button btn)
        {
            buttonLH.BackColor = Color.FromArgb(20, 40, 70);
            buttonHD.BackColor = Color.FromArgb(20, 40, 70);
            btn.BackColor = Color.FromArgb(190, 150, 90);
        }

        public static void ApplyGridDesign(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 40, 70);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(190, 150, 90);
            dgv.ColumnHeadersHeight = 40;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(190, 150, 90);
        }
    }
}