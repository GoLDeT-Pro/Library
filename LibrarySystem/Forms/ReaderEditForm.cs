using System;
using System.Windows.Forms;
using LibrarySystem.DataAccess;
using LibrarySystem.Models;

namespace LibrarySystem.Forms
{
    public partial class ReaderEditForm : Form
    {
        private ReaderRepository readerRepo = new ReaderRepository();
        private Reader editingReader = null;
        private bool isEditMode = false;

        public ReaderEditForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
            isEditMode = false;
        }

        public ReaderEditForm(Reader reader)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
            editingReader = reader;
            isEditMode = true;
            LoadReaderData();
        }

        private void LoadReaderData()
        {
            if (editingReader != null)
            {
                txtFullName.Text = editingReader.FullName;
                txtStudentId.Text = editingReader.StudentId;
                txtPhone.Text = editingReader.Phone;
                txtEmail.Text = editingReader.Email;

                if (isEditMode)
                {
                    lblHeader.Text = "Редактирование читателя";
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                if (isEditMode && editingReader != null)
                {
                    UpdateReader();
                }
                else
                {
                    AddNewReader();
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
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО читателя");
                txtFullName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtStudentId.Text))
            {
                MessageBox.Show("Введите номер студенческого билета");
                txtStudentId.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введите номер телефона");
                txtPhone.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Введите email");
                txtEmail.Focus();
                return false;
            }

            return true;
        }

        private void AddNewReader()
        {
            Reader newReader = new Reader
            {
                FullName = txtFullName.Text.Trim(),
                StudentId = txtStudentId.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                RegistrationDate = DateTime.Now
            };

            readerRepo.Add(newReader);
            MessageBox.Show("Читатель успешно добавлен");
        }

        private void UpdateReader()
        {
            editingReader.FullName = txtFullName.Text.Trim();
            editingReader.StudentId = txtStudentId.Text.Trim();
            editingReader.Phone = txtPhone.Text.Trim();
            editingReader.Email = txtEmail.Text.Trim();

            readerRepo.Update(editingReader);
            MessageBox.Show("Читатель успешно обновлён");
        }
    }
}