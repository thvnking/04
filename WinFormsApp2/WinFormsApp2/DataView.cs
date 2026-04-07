using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class DataView : Form
    {
        private DataConnection db = new DataConnection();
        private string currentQuery = "SELECT * FROM contracts";
        private string formMode = "None";

        public DataView()
        {
            InitializeComponent();
            SetupGrids();
            LoadComboboxData();
            LoadData(currentQuery);
        }

        private void SetupGrids()
        {
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.CellClick += DataGridView1_CellClick;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ApplyCustomDesign(dataGridView1);
            ApplyCustomDesign(dataGridView2);
        }

        public void LoadData(string query)
        {
            currentQuery = query;
            dataGridView1.DataSource = db.GetDataTable(query);
        }

        private void LoadComboboxData()
        {
            cbBTKH.DataSource = db.GetDataTable("SELECT client_id, full_name FROM clients");
            cbBTKH.DisplayMember = "full_name";
            cbBTKH.ValueMember = "client_id";

            cbBTLS.DataSource = db.GetDataTable("SELECT lawyer_id, full_name FROM lawyers");
            cbBTLS.DisplayMember = "full_name";
            cbBTLS.ValueMember = "lawyer_id";

            var statusList = new List<object>
            {
                new { Name = "Mới tạo", Value = "Mới tạo" },
                new { Name = "Đang thực hiện", Value = "Đang thực hiện" },
                new { Name = "Đã hoàn thành", Value = "Đã hoàn thành" },
                new { Name = "Đã hủy", Value = "Đã hủy" },
                new { Name = "Quá hạn", Value = "Quá hạn" }
            };
            cbBTT.DataSource = statusList;
            cbBTT.DisplayMember = "Name";
            cbBTT.ValueMember = "Value";
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            FillDataToControls(row);
            LoadFileList(row.Cells["contract_id"].Value.ToString());
            formMode = "None";
        }

        private void FillDataToControls(DataGridViewRow row)
        {
            txtBMHD.Text = row.Cells["contract_id"].Value?.ToString();
            txtBTHD.Text = row.Cells["contract_title"].Value?.ToString();
            cbBTKH.SelectedValue = row.Cells["client_id"].Value;
            cbBTLS.SelectedValue = row.Cells["lawyer_id"].Value;

            if (DateTime.TryParse(row.Cells["start_date"].Value?.ToString(), out DateTime start))
                dateTimeBD.Value = start;
            if (DateTime.TryParse(row.Cells["end_date"].Value?.ToString(), out DateTime end))
                dateTimeKT.Value = end;
            cbBTT.Text = row.Cells["status"].Value?.ToString();
        }

        private void LoadFileList(string contractId)
        {
            string sql = "SELECT file_id, file_name, file_path, uploaded_at FROM contract_files WHERE contract_id = @id";
            var p = new Dictionary<string, object> { { "@id", contractId } };
            dataGridView2.DataSource = db.GetDataTable(sql, p);
        }

        private decimal CalculateContractValue(DateTime start, DateTime end)
        {
            int months = ((end.Year - start.Year) * 12) + end.Month - start.Month;
            if (end.Day < start.Day) months--;
            months = Math.Max(1, months + 1);
            decimal value = 5000000 + (Math.Max(0, months - 1) * 2500000);
            return value;
        }
        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (formMode != "Add")
            {
                formMode = "Add";
                ClearInputs();
                txtBMHD.Text = "(Tự động)";
                BtnThem.Text = "Lưu";
                BtnSua.Enabled = false;
                txtBTHD.Focus();
            }
            else
            {
                SaveContract();
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một hợp đồng để sửa!");
                return;
            }

            if (formMode != "Edit")
            {
                formMode = "Edit";
                BtnSua.Text = "Lưu";
                BtnThem.Enabled = false;
                txtBTHD.Focus();
            }
            else
            {
                SaveContract();
            }
        }
        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một hợp đồng để xóa!");
                return;
            }

            string id = dataGridView1.CurrentRow.Cells["contract_id"].Value.ToString();

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa hợp đồng này?\n(Các file và thanh toán liên quan cũng sẽ bị xóa)",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                var p = new Dictionary<string, object> { { "@id", id } };
                db.ExecuteNonQuery("DELETE FROM contract_files WHERE contract_id = @id", p);
                db.ExecuteNonQuery("DELETE FROM payments WHERE contract_id = @id", p);
                if (db.ExecuteNonQuery("DELETE FROM contracts WHERE contract_id = @id", p))
                {
                    MessageBox.Show("Đã xóa dữ liệu thành công!");
                    LoadData(currentQuery);
                    ClearInputs();
                    ResetFormStatus();
                }
            }
        }

        private void SaveContract()
        {
            if (string.IsNullOrWhiteSpace(txtBTHD.Text))
            {
                MessageBox.Show("Tên hợp đồng không được để trống!");
                return;
            }

            decimal contractValue = CalculateContractValue(dateTimeBD.Value, dateTimeKT.Value);

            var p = new Dictionary<string, object> {
        {"@cid", cbBTKH.SelectedValue},
        {"@lid", cbBTLS.SelectedValue},
        {"@title", txtBTHD.Text},
        {"@value", contractValue},
        {"@start", dateTimeBD.Value},
        {"@end", dateTimeKT.Value},
        {"@status", cbBTT.SelectedValue}
    };

            if (formMode == "Add")
            {
                string sqlInsert = @"INSERT INTO contracts (client_id, lawyer_id, contract_title, contract_value, start_date, end_date, status, created_at) 
                             VALUES (@cid, @lid, @title, @value, @start, @end, @status, GETDATE())";

                if (db.ExecuteNonQuery(sqlInsert, p))
                {
                    DataTable dt = db.GetDataTable("SELECT MAX(contract_id) FROM contracts");
                    string newId = dt.Rows[0][0].ToString();

                    string sqlPay = @"INSERT INTO payments (contract_id, amount, payment_date, payment_method, note) 
                              VALUES (@id, @amount, GETDATE(), N'Chưa thiết lập', N'Thanh toán khởi tạo hệ thống')";
                    var pPay = new Dictionary<string, object> { { "@id", newId }, { "@amount", contractValue } };
                    db.ExecuteNonQuery(sqlPay, pPay);

                    MessageBox.Show($"Thêm thành công! Giá trị HĐ: {contractValue:N0} VNĐ");
                }
            }
            else if (formMode == "Edit")
            {
                string sqlUpdate = @"UPDATE contracts SET client_id=@cid, lawyer_id=@lid, contract_title=@title, 
                             contract_value=@value, start_date=@start, end_date=@end, status=@status 
                             WHERE contract_id=@id";
                p.Add("@id", txtBMHD.Text);

                if (db.ExecuteNonQuery(sqlUpdate, p))
                {
                    MessageBox.Show($"Cập nhật thành công! Giá trị HĐ mới: {contractValue:N0} VNĐ");
                }
            }

            ResetFormStatus();
            LoadData(currentQuery);
        }

        private void DeleteContract(string id)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa hợp đồng này và toàn bộ file liên quan?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                var p = new Dictionary<string, object> { { "@id", id } };
                db.ExecuteNonQuery("DELETE FROM contract_files WHERE contract_id = @id", p);
                db.ExecuteNonQuery("DELETE FROM contracts WHERE contract_id = @id", p);

                LoadData(currentQuery);
                ClearInputs();
                dataGridView2.DataSource = null;
            }
        }

        private void ResetFormStatus()
        {
            formMode = "None";
            BtnThem.Text = "Thêm";
            BtnSua.Text = "Sửa";
            BtnThem.Enabled = true;
            BtnSua.Enabled = true;
        }

        private void ClearInputs()
        {
            txtBMHD.Clear();
            txtBTHD.Clear();
            dateTimeBD.Value = DateTime.Now;
            dateTimeKT.Value = DateTime.Now.AddMonths(6);
            if (cbBTT.Items.Count > 0) cbBTT.SelectedIndex = 0;
        }

        private void btnThem2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBMHD.Text) || formMode == "Add")
            {
                MessageBox.Show("Hãy chọn hoặc lưu hợp đồng trước khi thêm file!", "Thông báo");
                return;
            }

            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ContractFiles");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    string fileName = Path.GetFileName(ofd.FileName);
                    string destPath = Path.Combine(folderPath, $"{DateTime.Now.Ticks}_{fileName}");

                    File.Copy(ofd.FileName, destPath, true);

                    string sql = "INSERT INTO contract_files (contract_id, file_name, file_path, uploaded_at) VALUES (@id, @name, @path, GETDATE())";
                    var p = new Dictionary<string, object> {
                        {"@id", txtBMHD.Text}, {"@name", fileName}, {"@path", destPath}
                    };

                    if (db.ExecuteNonQuery(sql, p))
                    {
                        LoadFileList(txtBMHD.Text);
                        MessageBox.Show("Đã đính kèm file.");
                    }
                }
                catch (Exception ex) { MessageBox.Show("Lỗi lưu file: " + ex.Message); }
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM contracts WHERE contract_title LIKE @key OR contract_id LIKE @key";
            var p = new Dictionary<string, object> { { "@key", "%" + textBoxTim.Text + "%" } };
            dataGridView1.DataSource = db.GetDataTable(sql, p);
        }

        private void ApplyCustomDesign(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 40, 70);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(190, 150, 90);
            dgv.ColumnHeadersHeight = 40;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(190, 150, 90);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(29, 60, 107);
            dgv.GridColor = Color.FromArgb(190, 150, 90);
            dgv.ReadOnly = true;
        }
    }
}