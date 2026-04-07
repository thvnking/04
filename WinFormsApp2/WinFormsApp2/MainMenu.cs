using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class MainMenu : Form
    {
        private Form activeForm = null;
        private int userRole;

        public MainMenu(int roleId)
        {
            InitializeComponent();
            this.userRole = roleId;
            this.Load += MainMenu_Load;
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {
            if (userRole == 2)
            {
                buttonTK.Visible = false;
            }
        }

        private void openChildForm(Form childForm)
        {
            if (activeForm != null)
                activeForm.Close();
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelBody.Controls.Add(childForm);
            panelBody.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void buttonTC_Click(object sender, EventArgs e)
        {
            if (activeForm != null)
            {
                activeForm.Close();
                activeForm = null;
            }
            label1.Text = "HOME";
        }

        private void buttonHS_Click(object sender, EventArgs e)
        {
            DataView frm = new DataView();
            openChildForm(frm);
            frm.LoadData("SELECT * FROM contracts");
            label1.Text = "CONTRACTS";
        }

        private void buttonKH_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            openChildForm(frm);
            frm.LoadData("SELECT * FROM clients");
            label1.Text = "CLIENTS";
        }

        private void buttonLS_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            openChildForm(frm);
            frm.LoadData("SELECT * FROM lawyers");
            label1.Text = "LAWYERS";
        }

        private void buttonLH_Click(object sender, EventArgs e)
        {
            Calender frm = new Calender();
            openChildForm(frm);
            frm.LoadData("SELECT * FROM appointments");
            label1.Text = "APPOINTMENTS";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            openChildForm(frm);
            frm.LoadData("SELECT * FROM staff");
            label1.Text = "STAFF";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            openChildForm(frm);
            frm.LoadData("SELECT * FROM payments");
            label1.Text = "PAYMENT";
        }

        private void buttonTK_Click(object sender, EventArgs e)
        {
            switch (userRole)
            {
                case 1:
                    Form1 frmAdmin = new Form1();
                    openChildForm(frmAdmin);
                    frmAdmin.LoadData("SELECT * FROM users");
                    label1.Text = "ACCOUNTS (ADMIN)";
                    break;
                case 3:
                    Account frmAccount = new Account();
                    openChildForm(frmAccount);
                    label1.Text = "ACCOUNT MANAGEMENT";
                    break;
                default:
                    MessageBox.Show("Bạn không có quyền truy cập chức năng này.");
                    break;
            }
        }

        private void buttonDX_Click_1(object sender, EventArgs e)
        {
            Sign_in login = new Sign_in();
            login.Show();
            this.Close();
        }
    }
}