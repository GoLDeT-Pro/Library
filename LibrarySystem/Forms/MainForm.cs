using System;
using System.Windows.Forms;
using LibrarySystem.DataAccess;
using LibrarySystem.Forms;
using LibrarySystem.Models;

namespace LibrarySystem
{
    public partial class MainForm : Form
    {
        private BookRepository bookRepo = new BookRepository();
        private bool isMenuOpen = false;
        private int menuPanelWidth = 250;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private void LoadBooks()
        {
            dgvBooks.DataSource = bookRepo.GetAll();
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvBooks.Columns.Contains("Id"))
                dgvBooks.Columns["Id"].Visible = false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                LoadBooks();
            }
            else
            {
                dgvBooks.DataSource = bookRepo.Search(txtSearch.Text);
                dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            BookEditForm editForm = new BookEditForm();
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadBooks();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null)
            {
                MessageBox.Show("Выберите книгу для редактирования");
                return;
            }

            int id = (int)dgvBooks.CurrentRow.Cells["Id"].Value;
            Book book = bookRepo.GetById(id);

            BookEditForm editForm = new BookEditForm(book);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadBooks();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null)
            {
                MessageBox.Show("Выберите книгу для удаления");
                return;
            }

            int id = (int)dgvBooks.CurrentRow.Cells["Id"].Value;

            DialogResult result = MessageBox.Show("Удалить выбранную книгу?", "", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                try
                {
                    bookRepo.Delete(id);
                    LoadBooks();
                    MessageBox.Show("Книга удалена");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message);
                }
            }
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
            this.Visible = false;
            ReadersForm readersForm = new ReadersForm();
            readersForm.Show();
        }

        private void btnLoansMenu_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            LoansForm loansForm = new LoansForm();
            loansForm.Show();
        }

        private void btnFinesMenu_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            FinesForm finesForm = new FinesForm();
            finesForm.Show();
        }
    }
}