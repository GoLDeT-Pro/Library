using System;
using System.Windows.Forms;
using LibrarySystem.DataAccess;
using LibrarySystem.Models;

namespace LibrarySystem.Forms
{
    public partial class BookEditForm : Form
    {
        private BookRepository bookRepo = new BookRepository();
        private Book editingBook = null;
        private bool isEditMode = false;

        public BookEditForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
            isEditMode = false;
        }

        public BookEditForm(Book book)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
            editingBook = book;
            isEditMode = true;
            LoadBookData();
        }

        private void LoadBookData()
        {
            if (editingBook != null)
            {
                txtTitle.Text = editingBook.Title;
                txtAuthor.Text = editingBook.Author;
                txtISBN.Text = editingBook.ISBN;
                txtYear.Text = editingBook.Year.ToString();
                txtTotalCopies.Text = editingBook.TotalCopies.ToString();
                lblHeader.Text = "Редактирование книги";
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                if (isEditMode && editingBook != null)
                {
                    UpdateBook();
                }
                else
                {
                    AddNewBook();
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название книги");
                txtTitle.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Введите автора книги");
                txtAuthor.Focus();
                return false;
            }

            int year;
            if (!int.TryParse(txtYear.Text, out year) || year < 1000 || year > DateTime.Now.Year)
            {
                MessageBox.Show("Введите корректный год издания");
                txtYear.Focus();
                return false;
            }

            int totalCopies;
            if (!int.TryParse(txtTotalCopies.Text, out totalCopies) || totalCopies < 1)
            {
                MessageBox.Show("Введите корректное количество экземпляров (минимум 1)");
                txtTotalCopies.Focus();
                return false;
            }

            return true;
        }

        private void AddNewBook()
        {
            Book newBook = new Book
            {
                Title = txtTitle.Text.Trim(),
                Author = txtAuthor.Text.Trim(),
                ISBN = txtISBN.Text.Trim(),
                Year = int.Parse(txtYear.Text),
                TotalCopies = int.Parse(txtTotalCopies.Text),
                AvailableCopies = int.Parse(txtTotalCopies.Text)
            };

            bookRepo.Add(newBook);
            MessageBox.Show("Книга успешно добавлена");
        }

        private void UpdateBook()
        {
            editingBook.Title = txtTitle.Text.Trim();
            editingBook.Author = txtAuthor.Text.Trim();
            editingBook.ISBN = txtISBN.Text.Trim();
            editingBook.Year = int.Parse(txtYear.Text);

            int oldTotalCopies = editingBook.TotalCopies;
            int newTotalCopies = int.Parse(txtTotalCopies.Text);

            editingBook.TotalCopies = newTotalCopies;

            int diff = newTotalCopies - oldTotalCopies;
            editingBook.AvailableCopies += diff;

            if (editingBook.AvailableCopies < 0)
                editingBook.AvailableCopies = 0;

            bookRepo.Update(editingBook);
            MessageBox.Show("Книга успешно обновлена");
        }
    }
}