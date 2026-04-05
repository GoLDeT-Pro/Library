using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using LibrarySystem.DataAccess;
using LibrarySystem.Models;

namespace LibrarySystem.Forms
{
    public partial class FinesForm : Form
    {
        private FineRepository fineRep = new FineRepository();
        private ReaderRepository readerRep = new ReaderRepository();
        private List<Fine> allFines = new List<Fine>();
        private bool isLoaded = false;
        private bool isMenuOpen = false;
        private int menuPanelWidth = 250;

        public FinesForm()
        {
            InitializeComponent();
        }

        private void FinesForm_Load(object sender, EventArgs e)
        {
            LoadReaders();
            cmbStatusFilter.SelectedIndex = 0;
            isLoaded = true;
            LoadFines();
        }

        private void LoadReaders()
        {
            var readers = readerRep.GetAll();
            cmbReaderFilter.DataSource = readers;
            cmbReaderFilter.DisplayMember = "FullName";
            cmbReaderFilter.ValueMember = "Id";
        }

        private void LoadFines()
        {
            allFines = fineRep.GetAllFines();
            ApplyFilter();
            UpdateTotal();
        }

        private void ApplyFilter()
        {
            if (!isLoaded) return;

            var data = allFines;

            int readerId;
            if (cmbReaderFilter.SelectedValue != null &&
                int.TryParse(cmbReaderFilter.SelectedValue.ToString(), out readerId))
            {
                data = data.Where(f => f.ReaderId == readerId).ToList();
            }

            if (cmbStatusFilter.SelectedIndex == 1)
                data = data.Where(f => !f.Paid).ToList();
            else if (cmbStatusFilter.SelectedIndex == 2)
                data = data.Where(f => f.Paid).ToList();

            dgvFines.DataSource = null;
            dgvFines.DataSource = data;
            dgvFines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvFines.Columns.Contains("Id"))
                dgvFines.Columns["Id"].Visible = false;
            if (dgvFines.Columns.Contains("LoanId"))
                dgvFines.Columns["LoanId"].Visible = false;
            if (dgvFines.Columns.Contains("ReaderId"))
                dgvFines.Columns["ReaderId"].Visible = false;
        }

        private void UpdateTotal()
        {
            decimal total = allFines
                .Where(f => !f.Paid)
                .Sum(f => f.Amount);
            lblTotal.Text = $"Общий долг: {total} руб.";
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (dgvFines.CurrentRow == null)
            {
                MessageBox.Show("Выберите штраф");
                return;
            }

            int fineId = Convert.ToInt32(dgvFines.CurrentRow.Cells["Id"].Value);
            bool paid = Convert.ToBoolean(dgvFines.CurrentRow.Cells["Paid"].Value);

            if (paid)
            {
                MessageBox.Show("Штраф уже оплачен");
                return;
            }

            try
            {
                fineRep.PayFine(fineId);
                LoadFines();
                MessageBox.Show("Штраф оплачен");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при оплате: " + ex.Message);
            }
        }

        private void cmbReaderFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoaded) return;
            ApplyFilter();
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoaded) return;
            ApplyFilter();
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            if (cmbReaderFilter.Items.Count > 0)
                cmbReaderFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndex = 0;
            ApplyFilter();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ToggleMenu();
        }

        private void btnCloseMenu_Click(object sender, EventArgs e)
        {
            if (isMenuOpen)
            {
                ToggleMenu();
            }
        }

        private void ToggleMenu()
        {
            isMenuOpen = !isMenuOpen;
            menuTimer.Start();
        }

        private void menuTimer_Tick(object sender, EventArgs e)
        {
            if (isMenuOpen)
            {
                if (sideMenuPanel.Location.X > this.ClientSize.Width - menuPanelWidth)
                {
                    sideMenuPanel.Location = new System.Drawing.Point(sideMenuPanel.Location.X - 15, sideMenuPanel.Location.Y);
                }
                else
                {
                    menuTimer.Stop();
                }
            }
            else
            {
                if (sideMenuPanel.Location.X < this.ClientSize.Width)
                {
                    sideMenuPanel.Location = new System.Drawing.Point(sideMenuPanel.Location.X + 15, sideMenuPanel.Location.Y);
                }
                else
                {
                    menuTimer.Stop();
                }
            }
        }

        private void btnReadersMenu_Click(object sender, EventArgs e)
        {
            this.Close();
            MainForm mainForm = (MainForm)Application.OpenForms["MainForm"];
            mainForm.Visible = true;
        }

        private void btnLoansMenu_Click(object sender, EventArgs e)
        {
            this.Close();
            LoansForm loansForm = new LoansForm();
            loansForm.Show();
        }

        private void btnFinesMenu_Click(object sender, EventArgs e)
        {
            this.Close();
            ReadersForm readersForm = new ReadersForm();
            readersForm.Show();
        }
    }
}