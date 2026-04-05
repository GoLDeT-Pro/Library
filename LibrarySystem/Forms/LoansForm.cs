using System;
using System.Windows.Forms;
using LibrarySystem.DataAccess;
using LibrarySystem.Models;

namespace LibrarySystem.Forms
{
    public partial class LoansForm : Form
    {
        private BookRepository bookRepo = new BookRepository();
        private ReaderRepository readerRepo = new ReaderRepository();
        private LoanRepository loanRepo = new LoanRepository();
        private int preselectedReaderId = -1;
        private bool isLoaded = false;
        private bool isMenuOpen = false;
        private int menuPanelWidth = 250;

        public LoansForm()
        {
            InitializeComponent();
        }

        public LoansForm(int readerId)
        {
            InitializeComponent();
            preselectedReaderId = readerId;
        }

        private void LoansForm_Load(object sender, EventArgs e)
        {
            LoadData();
            isLoaded = true;
        }

        private void LoadData()
        {
            var readers = readerRepo.GetAll();
            cmbReader.DataSource = readers;
            cmbReader.DisplayMember = "FullName";
            cmbReader.ValueMember = "Id";

            cmbReturnReader.DataSource = readers;
            cmbReturnReader.DisplayMember = "FullName";
            cmbReturnReader.ValueMember = "Id";

            if (preselectedReaderId > 0)
            {
                cmbReader.SelectedValue = preselectedReaderId;
                cmbReturnReader.SelectedValue = preselectedReaderId;
            }

            LoadBooks();
        }

        private void LoadBooks()
        {
            cmbBook.DataSource = null;
            cmbBook.DataSource = bookRepo.GetAll();
            cmbBook.DisplayMember = "Title";
            cmbBook.ValueMember = "Id";
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (cmbReader.SelectedValue == null || cmbBook.SelectedValue == null)
            {
                MessageBox.Show("Выберите читателя и книгу");
                return;
            }

            int readerId;
            int bookId;

            if (!int.TryParse(cmbReader.SelectedValue.ToString(), out readerId))
                return;

            if (!int.TryParse(cmbBook.SelectedValue.ToString(), out bookId))
                return;

            try
            {
                Loan loan = new Loan
                {
                    ReaderId = readerId,
                    BookId = bookId,
                    LoanDate = DateTime.Now,
                    DueDate = dtpDueDate.Value
                };

                bool result = loanRepo.IssueBook(loan);

                if (!result)
                {
                    MessageBox.Show("Нет доступных экземпляров");
                    return;
                }

                MessageBox.Show("Книга выдана");
                LoadBooks();
                cmbReturnReader_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbReturnReader_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoaded) return;
            if (cmbReturnReader.SelectedValue == null) return;

            int readerId;

            if (!int.TryParse(cmbReturnReader.SelectedValue.ToString(), out readerId))
                return;

            dgvActiveLoans.DataSource = null;
            dgvActiveLoans.DataSource = loanRepo.GetActiveLoansByReader(readerId);
            dgvActiveLoans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvActiveLoans.Columns.Contains("Id"))
                dgvActiveLoans.Columns["Id"].Visible = false;
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvActiveLoans.CurrentRow == null)
            {
                MessageBox.Show("Выберите книгу");
                return;
            }

            int loanId = Convert.ToInt32(dgvActiveLoans.CurrentRow.Cells["Id"].Value);

            try
            {
                loanRepo.ReturnBookWithFine(loanId);
                MessageBox.Show("Книга возвращена");
                cmbReturnReader_SelectedIndexChanged(null, null);
                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при возврате: " + ex.Message);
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

        private void btnReadersMenu_Click(object sender, EventArgs e)
        {
            this.Close();
            ReadersForm readersForm = new ReadersForm();
            readersForm.Show();
        }

        private void btnFinesMenu_Click(object sender, EventArgs e)
        {
            this.Close();
            FinesForm finesForm = new FinesForm();
            finesForm.Show();
        }
    }
}