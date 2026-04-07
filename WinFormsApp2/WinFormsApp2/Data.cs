using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        private DataConnection db = new DataConnection();
        private string currentTable = "";
        private string currentQuery = "";
        private string formMode = "None";

        public Form1()
        {
            InitializeComponent();
            SetupGrids();
            BtnThem.Click += BtnThem_Click;
            BtnSua.Click += BtnSua_Click;
            BtnXoa.Click += BtnXoa_Click;
            btnTim.Click += (s, e) => SearchData(textBoxTim.Text);
        }

        private void SetupGrids()
        {
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            ApplyCustomDesign(dataGridView1);

            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.EditMode = DataGridViewEditMode.EditOnEnter;
            dataGridView2.AllowUserToResizeColumns = false;
            dataGridView2.AllowUserToResizeRows = false;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            ApplyCustomDesign(dataGridView2);
        }

        public void LoadData(string query)
        {
            currentQuery = query;
            DataTable dt = db.GetDataTable(query);
            dataGridView1.DataSource = dt;
            string[] parts = query.Split(new[] { "FROM", "from" }, StringSplitOptions.None);
            if (parts.Length > 1)
                currentTable = parts[1].Trim().Split(' ')[0];

            SyncEditorGrid(dt);
            ResetFormState();
        }

        private void SyncEditorGrid(DataTable dt)
        {
            dataGridView2.Columns.Clear();
            foreach (DataColumn col in dt.Columns)
            {
                dataGridView2.Columns.Add(col.ColumnName, col.ColumnName);
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa ở bảng chính!");
                return;
            }
            string pkColumn = dataGridView1.Columns[0].Name;
            object pkValue = dataGridView1.CurrentRow.Cells[pkColumn].Value;

            DialogResult dr = MessageBox.Show($"Bạn có chắc muốn xóa bản ghi có ID: {pkValue}?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                string sql = $"DELETE FROM [{currentTable}] WHERE [{pkColumn}] = @id";
                var parameters = new Dictionary<string, object> { { "@id", pkValue } };

                if (db.ExecuteNonQuery(sql, parameters))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadData(currentQuery);
                }
            }
        }
        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (formMode == "None")
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một dòng ở bảng trên để sửa!");
                    return;
                }

                formMode = "Edit";
                BtnSua.Text = "Lưu";
                dataGridView2.Enabled = true;
                dataGridView1.Enabled = false;
                dataGridView2.Rows.Clear();
                int rowIndex = dataGridView2.Rows.Add();
                foreach (DataGridViewColumn col in dataGridView1.Columns)
                {
                    dataGridView2.Rows[rowIndex].Cells[col.Name].Value = dataGridView1.CurrentRow.Cells[col.Name].Value;
                }
                dataGridView2.Rows[rowIndex].Cells[0].ReadOnly = true;
            }
            else if (formMode == "Edit")
            {
                SaveData();
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (formMode == "None")
            {
                formMode = "Add";
                BtnThem.Text = "Lưu";
                BtnSua.Enabled = false;
                BtnXoa.Enabled = false;

                dataGridView2.Enabled = true;
                dataGridView1.Enabled = false;
                dataGridView2.Rows.Clear();

                int rowIndex = dataGridView2.Rows.Add();
                string pkColumn = dataGridView1.Columns[0].Name;
                string sqlMax = $"SELECT ISNULL(MAX(CAST([{pkColumn}] AS INT)), 0) + 1 FROM [{currentTable}]";
                object nextId = db.ExecuteScalar(sqlMax);

                dataGridView2.Rows[rowIndex].Cells[pkColumn].Value = nextId;
                dataGridView2.Rows[rowIndex].Cells[pkColumn].ReadOnly = true;
            }
            else if (formMode == "Add")
            {
                SaveData();
            }
        }

        private void SaveData()
        {
            if (dataGridView2.IsCurrentCellInEditMode)
            {
                dataGridView2.EndEdit();
            }

            if (dataGridView2.Rows.Count == 0) return;

            DataGridViewRow rowToSave = dataGridView2.Rows[0];
            foreach (DataGridViewCell cell in rowToSave.Cells)
            {
                string colName = cell.OwningColumn.Name;
                if (colName == dataGridView1.Columns[0].Name || colName.ToLower() == "created_at")
                    continue;
                if (cell.Value == null || string.IsNullOrWhiteSpace(cell.Value.ToString()))
                {
                    MessageBox.Show($"Vui lòng nhập dữ liệu cho cột: {colName}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dataGridView2.CurrentCell = cell;
                    return;
                }
            }

            if (formMode == "Add") PerformInsert(rowToSave);
            else if (formMode == "Edit") PerformUpdate(rowToSave);
        }

        private void ResetFormState()
        {
            formMode = "None";
            BtnThem.Text = "Thêm";
            BtnSua.Text = "Sửa";
            BtnThem.Enabled = true;
            BtnSua.Enabled = true;
            BtnXoa.Enabled = true;

            dataGridView2.Rows.Clear();
            dataGridView2.Enabled = false;
            dataGridView1.Enabled = true;
            dataGridView1.Focus();
        }

        private void PerformInsert(DataGridViewRow row)
        {
            try
            {
                List<string> cols = new List<string>();
                List<string> pNames = new List<string>();
                var parameters = new Dictionary<string, object>();
                string pkName = dataGridView1.Columns[0].Name;

                foreach (DataGridViewCell cell in row.Cells)
                {
                    string colName = cell.OwningColumn.Name;
                    if (colName == pkName) continue;

                    if (colName.ToLower() == "created_at")
                    {
                        cols.Add($"[{colName}]");
                        pNames.Add("GETDATE()");
                        continue;
                    }

                    cols.Add($"[{colName}]");
                    pNames.Add("@" + colName);
                    parameters.Add("@" + colName, cell.Value ?? DBNull.Value);
                }

                string sql = $"INSERT INTO [{currentTable}] ({string.Join(",", cols)}) VALUES ({string.Join(",", pNames)})";

                if (db.ExecuteNonQuery(sql, parameters))
                {
                    MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData(currentQuery);
                    ResetFormState();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thực thi SQL: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PerformUpdate(DataGridViewRow row)
        {
            try
            {
                string pkName = dataGridView1.Columns[0].Name;
                object pkValue = row.Cells[pkName].Value;

                StringBuilder sb = new StringBuilder();
                var parameters = new Dictionary<string, object>();

                foreach (DataGridViewCell cell in row.Cells)
                {
                    string colName = cell.OwningColumn.Name;
                    if (colName == pkName || colName.ToLower() == "created_at") continue;

                    sb.Append($"[{colName}] = @{colName},");
                    parameters.Add("@" + colName, cell.Value ?? DBNull.Value);
                }

                if (parameters.Count == 0) return;

                string sql = $"UPDATE [{currentTable}] SET {sb.ToString().TrimEnd(',')} WHERE [{pkName}] = @pkValue";
                parameters.Add("@pkValue", pkValue);

                if (db.ExecuteNonQuery(sql, parameters))
                {
                    MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData(currentQuery);
                    ResetFormState();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        public void SearchData(string keyword)
        {
            if (dataGridView1.DataSource is DataTable dt)
            {
                if (string.IsNullOrEmpty(keyword))
                {
                    dt.DefaultView.RowFilter = "";
                    return;
                }

                string filter = "";
                foreach (DataColumn col in dt.Columns)
                {
                    if (col.DataType == typeof(string))
                    {
                        if (filter != "") filter += " OR ";
                        filter += $"[{col.ColumnName}] LIKE '%{keyword}%'";
                    }
                }
                dt.DefaultView.RowFilter = filter;
            }
        }
    }
}