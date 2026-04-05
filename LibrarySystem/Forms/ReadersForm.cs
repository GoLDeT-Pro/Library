using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LibrarySystem.DataAccess;
using LibrarySystem.Models;

namespace LibrarySystem.Forms
{
    public partial class ReadersForm : Form
    {
        private ReaderRepository readerRepo = new ReaderRepository();
        private LoanRepository loanRepo = new LoanRepository();
        private FineRepository fineRepo = new FineRepository();
        private Reader currentReader = null;
        private bool isMenuOpen = false;
        private int menuPanelWidth = 250;

        public ReadersForm()
        {
            InitializeComponent();
        }

        private void ReadersForm_Load(object sender, EventArgs e)
        {
            LoadReaders();
        }

        private void LoadReaders()
        {
            var readers = readerRepo.GetAll();
            dgvReaders.DataSource = readers;
            dgvReaders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvReaders.Columns.Contains("Id"))
                dgvReaders.Columns["Id"].Visible = false;
            if (dgvReaders.Columns.Contains("RegistrationDate"))
                dgvReaders.Columns["RegistrationDate"].Visible = false;

            if (dgvReaders.Rows.Count > 0)
            {
                dgvReaders.ClearSelection();
            }

            ClearCard();
        }

        private void dgvReaders_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvReaders.CurrentRow != null)
            {
                int id = (int)dgvReaders.CurrentRow.Cells["Id"].Value;
                currentReader = readerRepo.GetById(id);
                LoadReaderCard();
            }
        }

        private void LoadReaderCard()
        {
            if (currentReader != null)
            {
                lblFullNameValue.Text = currentReader.FullName;
                lblStudentIdValue.Text = currentReader.StudentId;
                lblPhoneValue.Text = currentReader.Phone;
                lblEmailValue.Text = currentReader.Email;

                LoadLoans();
                LoadTotalFine();
            }
        }

        private void LoadLoans()
        {
            try
            {
                List<Loan> activeLoans = loanRepo.GetActiveLoansByReader(currentReader.Id);
                dgvLoans.DataSource = activeLoans;
                dgvLoans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (dgvLoans.Columns.Contains("Id"))
                    dgvLoans.Columns["Id"].Visible = false;
                if (dgvLoans.Columns.Contains("BookId"))
                    dgvLoans.Columns["BookId"].Visible = false;
                if (dgvLoans.Columns.Contains("ReaderId"))
                    dgvLoans.Columns["ReaderId"].Visible = false;
                if (dgvLoans.Columns.Contains("ReaderName"))
                    dgvLoans.Columns["ReaderName"].Visible = false;

                if (activeLoans.Count == 0)
                {
                    lblLoansTitle.Text = "Текущие выдачи книг (нет активных выдач)";
                }
                else
                {
                    lblLoansTitle.Text = $"Текущие выдачи книг ({activeLoans.Count})";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке выдач: " + ex.Message);
            }
        }

        private void LoadTotalFine()
        {
            try
            {
                decimal totalFine = fineRepo.GetTotalUnpaidFine(currentReader.Id);
                lblTotalFineAmount.Text = totalFine.ToString("0.00") + " руб.";

                if (totalFine > 0)
                {
                    lblTotalFineAmount.ForeColor = System.Drawing.Color.DodgerBlue;
                }
                else
                {
                    lblTotalFineAmount.ForeColor = System.Drawing.Color.Green;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке штрафов: " + ex.Message);
            }
        }

        private void ClearCard()
        {
            lblFullNameValue.Text = "";
            lblStudentIdValue.Text = "";
            lblPhoneValue.Text = "";
            lblEmailValue.Text = "";
            dgvLoans.DataSource = null;
            lblTotalFineAmount.Text = "0.00 руб.";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSearch.Text))
            {
                LoadReaders();
            }
            else
            {
                dgvReaders.DataSource = readerRepo.Search(txtSearch.Text);
                dgvReaders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (dgvReaders.Columns.Contains("Id"))
                    dgvReaders.Columns["Id"].Visible = false;
                if (dgvReaders.Columns.Contains("RegistrationDate"))
                    dgvReaders.Columns["RegistrationDate"].Visible = false;

                ClearCard();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ReaderEditForm frm = new ReaderEditForm();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadReaders();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvReaders.CurrentRow == null)
            {
                MessageBox.Show("Выберите читателя для редактирования");
                return;
            }

            int id = (int)dgvReaders.CurrentRow.Cells["Id"].Value;
            Reader reader = readerRepo.GetById(id);
            ReaderEditForm frm = new ReaderEditForm(reader);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadReaders();
                if (currentReader != null && currentReader.Id == id)
                {
                    LoadReaderCard();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvReaders.CurrentRow == null)
            {
                MessageBox.Show("Выберите читателя для удаления");
                return;
            }

            int id = (int)dgvReaders.CurrentRow.Cells["Id"].Value;

            DialogResult result = MessageBox.Show("Удалить выбранного читателя?", "", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                try
                {
                    readerRepo.Delete(id);
                    LoadReaders();
                    MessageBox.Show("Читатель удалён");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message);
                }
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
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

        private void btnBooksMenu_Click(object sender, EventArgs e)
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
            FinesForm finesForm = new FinesForm();
            finesForm.Show();
        }
    }
}