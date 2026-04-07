using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Calender : Form
    {
        private DataConnection db = new DataConnection();
        private string currentTable = "appointments";
        private string currentQuery = "";
        private bool isAddingNew = false;
        private bool isEditing = false;
        private string selectedId = "";

        public Calender()
        {
            InitializeComponent();
            this.Load += Calender_Load;

            buttonTLH.Click += buttonTLH_Click;
            btnTim.Click += btnTim_Click;

            dataGridView1.DataError += (s, e) => { e.ThrowException = false; };
            dateTimePicker1.ValueChanged += (s, e) =>
            {
                txtbThoiGian.Text = dateTimePicker1.Value.ToString("dd/MM/yyyy HH:mm");
            };
        }

        private void Calender_Load(object sender, EventArgs e)
        {
            LoadComboBoxData();
            dataGridView1.CellClick += DataGridView1_CellClick;
        }

        public void LoadData(string query = "")
        {
            if (string.IsNullOrEmpty(query))
            {
                query = @"SELECT a.appointment_id, c.full_name AS [Khách Hàng], 
                  l.full_name AS [Luật Sư], a.appointment_date, 
                  a.location, a.note, a.status, a.client_id, a.lawyer_id
                  FROM appointments a
                  LEFT JOIN clients c ON a.client_id = c.client_id
                  LEFT JOIN lawyers l ON a.lawyer_id = l.lawyer_id";
            }

            DataTable dt = db.GetDataTable(query);
            dataGridView1.DataSource = dt;
            ApplyCustomDesign(dataGridView1);
            dataGridView1.Columns["client_id"].Visible = false;
            dataGridView1.Columns["lawyer_id"].Visible = false;
        }

        private void LoadComboBoxData()
        {
            cbBKhachHang.DataSource = db.GetDataTable("SELECT client_id, full_name FROM clients");
            cbBKhachHang.DisplayMember = "full_name";
            cbBKhachHang.ValueMember = "client_id";

            cbBLuatSu.DataSource = db.GetDataTable("SELECT lawyer_id, full_name FROM lawyers");
            cbBLuatSu.DisplayMember = "full_name";
            cbBLuatSu.ValueMember = "lawyer_id";

            cbBTrangThai.Items.Clear();
            cbBTrangThai.Items.AddRange(new string[] { "Pending", "Confirmed", "Completed", "Cancelled" });
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dataGridView1.Rows[e.RowIndex];
            selectedId = row.Cells["appointment_id"].Value.ToString();
            cbBKhachHang.SelectedValue = row.Cells["client_id"].Value;
            cbBLuatSu.SelectedValue = row.Cells["lawyer_id"].Value;
            txtBDiaDiem.Text = row.Cells["location"].Value.ToString();
            txtBGhiChu.Text = row.Cells["note"].Value.ToString();
            cbBTrangThai.SelectedItem = row.Cells["status"]?.ToString();
            if (DateTime.TryParse(row.Cells["appointment_date"].Value.ToString(), out DateTime dt))
            {
                dateTimePicker1.Value = dt;
                txtbThoiGian.Text = dt.ToString("HH:mm");
            }
            isEditing = true;
            isAddingNew = false;
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string k = txtBTim.Text.Trim();

            string sql = $@"
                SELECT a.appointment_id, c.full_name AS client_name, 
                       l.full_name AS lawyer_name, a.*
                FROM appointments a
                JOIN clients c ON a.client_id = c.client_id
                JOIN lawyers l ON a.lawyer_id = l.lawyer_id
                WHERE c.full_name LIKE N'%{k}%'
                   OR l.full_name LIKE N'%{k}%'
                   OR a.location LIKE N'%{k}%'";

            LoadData(sql);
        }

        private void buttonXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedId))
            {
                MessageBox.Show("Vui lòng chọn một lịch hẹn từ danh sách để xóa!");
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa lịch hẹn này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                string sql = "DELETE FROM appointments WHERE appointment_id=@id";
                var p = new Dictionary<string, object> { { "@id", selectedId } };
                if (db.ExecuteNonQuery(sql, p))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                    ClearFields();
                    ResetFormState();
                }
            }
        }

        private void buttonCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedId))
            {
                MessageBox.Show("Vui lòng chọn một lịch hẹn để cập nhật!");
                return;
            }
            isEditing = true;
            isAddingNew = false;
            SaveToDatabase();
        }

        private void buttonTLH_Click(object sender, EventArgs e)
        {
            if (!isAddingNew && !isEditing)
            {
                ClearFields();
                isAddingNew = true;
                buttonTLH.Text = "Lưu Lịch Hẹn";
                return;
            }
            SaveToDatabase();
        }

        private bool ValidateForm()
        {
            if (cbBKhachHang.SelectedValue == null)
            {
                MessageBox.Show("Chọn khách hàng!");
                return false;
            }

            if (cbBLuatSu.SelectedValue == null)
            {
                MessageBox.Show("Chọn luật sư!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtBDiaDiem.Text))
            {
                MessageBox.Show("Nhập địa điểm!");
                return false;
            }

            return true;
        }

        private void SaveToDatabase()
        {
            if (!ValidateForm()) return;
            DateTime finalDate = dateTimePicker1.Value.Date;

            if (TimeSpan.TryParse(txtbThoiGian.Text, out TimeSpan ts))
            {
                finalDate = finalDate.Add(ts);
            }

            var p = new Dictionary<string, object>
                {
                    { "@cid", cbBKhachHang.SelectedValue },
                    { "@lid", cbBLuatSu.SelectedValue },
                    { "@date", finalDate },
                    { "@loc", txtBDiaDiem.Text },
                    { "@note", txtBGhiChu.Text },
                    { "@status", cbBTrangThai.SelectedItem?.ToString() ?? "Pending" }
                };

            string sql;
            if (isAddingNew)
            {
                sql = @"INSERT INTO appointments (client_id, lawyer_id, appointment_date, location, note, status) 
                VALUES (@cid, @lid, @date, @loc, @note, @status)";
            }
            else
            {
                sql = @"UPDATE appointments SET 
                client_id=@cid, lawyer_id=@lid, appointment_date=@date,
                location=@loc, note=@note, status=@status
                WHERE appointment_id=@id";
                p.Add("@id", selectedId);
            }

            if (db.ExecuteNonQuery(sql, p))
            {
                MessageBox.Show("Lưu dữ liệu thành công!");
                LoadData();
                ResetFormState();
                ClearFields();
            }
        }

        private string GenerateAutoID()
        {
            DataTable dt = db.GetDataTable("SELECT ISNULL(MAX(appointment_id), 0) + 1 FROM appointments");
            return dt.Rows[0][0].ToString();
        }

        private void ClearFields()
        {
            txtBDiaDiem.Clear();
            txtBGhiChu.Clear();
            if (cbBKhachHang.Items.Count > 0)
                cbBKhachHang.SelectedIndex = 0;
            if (cbBLuatSu.Items.Count > 0)
                cbBLuatSu.SelectedIndex = 0;
            cbBTrangThai.SelectedIndex = 0;
            dateTimePicker1.Value = DateTime.Now;
            selectedId = "";
        }

        private void ResetFormState()
        {
            isAddingNew = false;
            isEditing = false;
            buttonTLH.Text = "Tạo Lịch Hẹn";
        }

        private void Calender_Load_1(object sender, EventArgs e)
        {

        }

        private void ApplyCustomDesign(DataGridView dgv)
        {
            Color navy = Color.FromArgb(20, 40, 70);
            Color gold = Color.FromArgb(190, 150, 90);
            Color lightnavy = Color.FromArgb(29, 60, 107);

            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = navy;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = gold;
            dgv.ColumnHeadersHeight = 40;
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = navy;
            dgv.DefaultCellStyle.SelectionBackColor = gold;
            dgv.DefaultCellStyle.SelectionForeColor = lightnavy;
            dgv.GridColor = gold;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}