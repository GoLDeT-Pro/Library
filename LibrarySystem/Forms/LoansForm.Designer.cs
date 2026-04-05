namespace LibrarySystem.Forms
{
    partial class LoansForm
    {

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnMenu = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabIssue = new System.Windows.Forms.TabPage();
            this.lblReaderInfo = new System.Windows.Forms.Label();
            this.lblBookInfo = new System.Windows.Forms.Label();
            this.lblReader = new System.Windows.Forms.Label();
            this.cmbReader = new System.Windows.Forms.ComboBox();
            this.lblBook = new System.Windows.Forms.Label();
            this.cmbBook = new System.Windows.Forms.ComboBox();
            this.lblDueDate = new System.Windows.Forms.Label();
            this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
            this.btnIssue = new System.Windows.Forms.Button();
            this.tabReturn = new System.Windows.Forms.TabPage();
            this.lblReturnReader = new System.Windows.Forms.Label();
            this.cmbReturnReader = new System.Windows.Forms.ComboBox();
            this.dgvActiveLoans = new System.Windows.Forms.DataGridView();
            this.btnReturn = new System.Windows.Forms.Button();
            this.sideMenuPanel = new System.Windows.Forms.Panel();
            this.btnCloseMenu = new System.Windows.Forms.Button();
            this.lblMenuTitle = new System.Windows.Forms.Label();
            this.btnFinesMenu = new System.Windows.Forms.Button();
            this.btnReadersMenu = new System.Windows.Forms.Button();
            this.btnBooksMenu = new System.Windows.Forms.Button();
            this.menuTimer = new System.Windows.Forms.Timer(this.components);
            this.panelHeader.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabIssue.SuspendLayout();
            this.tabReturn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveLoans)).BeginInit();
            this.sideMenuPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.DodgerBlue;
            this.panelHeader.Controls.Add(this.btnMenu);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1100, 70);
            this.panelHeader.TabIndex = 0;
            // 
            // btnMenu
            // 
            this.btnMenu.BackColor = System.Drawing.Color.Transparent;
            this.btnMenu.BackgroundImage = global::LibrarySystem.Properties.Resources.letter;
            this.btnMenu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMenu.FlatAppearance.BorderSize = 0;
            this.btnMenu.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnMenu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenu.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.btnMenu.ForeColor = System.Drawing.Color.White;
            this.btnMenu.Location = new System.Drawing.Point(1039, 15);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(46, 40);
            this.btnMenu.TabIndex = 1;
            this.btnMenu.UseVisualStyleBackColor = false;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(25, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(323, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Выдача и возврат книг";
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabIssue);
            this.tabControl.Controls.Add(this.tabReturn);
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.tabControl.Location = new System.Drawing.Point(25, 85);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1050, 580);
            this.tabControl.TabIndex = 1;
            // 
            // tabIssue
            // 
            this.tabIssue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabIssue.Controls.Add(this.lblReaderInfo);
            this.tabIssue.Controls.Add(this.lblBookInfo);
            this.tabIssue.Controls.Add(this.lblReader);
            this.tabIssue.Controls.Add(this.cmbReader);
            this.tabIssue.Controls.Add(this.lblBook);
            this.tabIssue.Controls.Add(this.cmbBook);
            this.tabIssue.Controls.Add(this.lblDueDate);
            this.tabIssue.Controls.Add(this.dtpDueDate);
            this.tabIssue.Controls.Add(this.btnIssue);
            this.tabIssue.Location = new System.Drawing.Point(4, 29);
            this.tabIssue.Name = "tabIssue";
            this.tabIssue.Padding = new System.Windows.Forms.Padding(3);
            this.tabIssue.Size = new System.Drawing.Size(1042, 547);
            this.tabIssue.TabIndex = 0;
            this.tabIssue.Text = "  Выдача книги  ";
            // 
            // lblReaderInfo
            // 
            this.lblReaderInfo.AutoSize = true;
            this.lblReaderInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblReaderInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(130)))));
            this.lblReaderInfo.Location = new System.Drawing.Point(94, 175);
            this.lblReaderInfo.Name = "lblReaderInfo";
            this.lblReaderInfo.Size = new System.Drawing.Size(0, 19);
            this.lblReaderInfo.TabIndex = 2;
            // 
            // lblBookInfo
            // 
            this.lblBookInfo.AutoSize = true;
            this.lblBookInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBookInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(130)))));
            this.lblBookInfo.Location = new System.Drawing.Point(574, 175);
            this.lblBookInfo.Name = "lblBookInfo";
            this.lblBookInfo.Size = new System.Drawing.Size(0, 19);
            this.lblBookInfo.TabIndex = 5;
            // 
            // lblReader
            // 
            this.lblReader.AutoSize = true;
            this.lblReader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblReader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblReader.Location = new System.Drawing.Point(90, 110);
            this.lblReader.Name = "lblReader";
            this.lblReader.Size = new System.Drawing.Size(167, 21);
            this.lblReader.TabIndex = 0;
            this.lblReader.Text = "Выберите читателя:";
            // 
            // cmbReader
            // 
            this.cmbReader.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReader.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbReader.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbReader.FormattingEnabled = true;
            this.cmbReader.Location = new System.Drawing.Point(94, 140);
            this.cmbReader.Name = "cmbReader";
            this.cmbReader.Size = new System.Drawing.Size(400, 29);
            this.cmbReader.TabIndex = 1;
            // 
            // lblBook
            // 
            this.lblBook.AutoSize = true;
            this.lblBook.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBook.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblBook.Location = new System.Drawing.Point(570, 110);
            this.lblBook.Name = "lblBook";
            this.lblBook.Size = new System.Drawing.Size(141, 21);
            this.lblBook.TabIndex = 3;
            this.lblBook.Text = "Выберите книгу:";
            // 
            // cmbBook
            // 
            this.cmbBook.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbBook.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbBook.FormattingEnabled = true;
            this.cmbBook.Location = new System.Drawing.Point(574, 140);
            this.cmbBook.Name = "cmbBook";
            this.cmbBook.Size = new System.Drawing.Size(400, 29);
            this.cmbBook.TabIndex = 4;
            // 
            // lblDueDate
            // 
            this.lblDueDate.AutoSize = true;
            this.lblDueDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDueDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblDueDate.Location = new System.Drawing.Point(394, 239);
            this.lblDueDate.Name = "lblDueDate";
            this.lblDueDate.Size = new System.Drawing.Size(126, 21);
            this.lblDueDate.TabIndex = 6;
            this.lblDueDate.Text = "Дата возврата:";
            // 
            // dtpDueDate
            // 
            this.dtpDueDate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.dtpDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDueDate.Location = new System.Drawing.Point(544, 236);
            this.dtpDueDate.Name = "dtpDueDate";
            this.dtpDueDate.Size = new System.Drawing.Size(150, 29);
            this.dtpDueDate.TabIndex = 7;
            // 
            // btnIssue
            // 
            this.btnIssue.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnIssue.FlatAppearance.BorderSize = 0;
            this.btnIssue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIssue.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnIssue.ForeColor = System.Drawing.Color.White;
            this.btnIssue.Location = new System.Drawing.Point(398, 301);
            this.btnIssue.Name = "btnIssue";
            this.btnIssue.Size = new System.Drawing.Size(296, 53);
            this.btnIssue.TabIndex = 8;
            this.btnIssue.Text = "Выдать книгу";
            this.btnIssue.UseVisualStyleBackColor = false;
            this.btnIssue.Click += new System.EventHandler(this.btnIssue_Click);
            // 
            // tabReturn
            // 
            this.tabReturn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabReturn.Controls.Add(this.lblReturnReader);
            this.tabReturn.Controls.Add(this.cmbReturnReader);
            this.tabReturn.Controls.Add(this.dgvActiveLoans);
            this.tabReturn.Controls.Add(this.btnReturn);
            this.tabReturn.Location = new System.Drawing.Point(4, 29);
            this.tabReturn.Name = "tabReturn";
            this.tabReturn.Padding = new System.Windows.Forms.Padding(3);
            this.tabReturn.Size = new System.Drawing.Size(1042, 547);
            this.tabReturn.TabIndex = 1;
            this.tabReturn.Text = "  Возврат книги  ";
            // 
            // lblReturnReader
            // 
            this.lblReturnReader.AutoSize = true;
            this.lblReturnReader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblReturnReader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblReturnReader.Location = new System.Drawing.Point(50, 30);
            this.lblReturnReader.Name = "lblReturnReader";
            this.lblReturnReader.Size = new System.Drawing.Size(167, 21);
            this.lblReturnReader.TabIndex = 0;
            this.lblReturnReader.Text = "Выберите читателя:";
            // 
            // cmbReturnReader
            // 
            this.cmbReturnReader.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReturnReader.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbReturnReader.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbReturnReader.FormattingEnabled = true;
            this.cmbReturnReader.Location = new System.Drawing.Point(54, 60);
            this.cmbReturnReader.Name = "cmbReturnReader";
            this.cmbReturnReader.Size = new System.Drawing.Size(930, 29);
            this.cmbReturnReader.TabIndex = 1;
            this.cmbReturnReader.SelectedIndexChanged += new System.EventHandler(this.cmbReturnReader_SelectedIndexChanged);
            // 
            // dgvActiveLoans
            // 
            this.dgvActiveLoans.AllowUserToAddRows = false;
            this.dgvActiveLoans.AllowUserToDeleteRows = false;
            this.dgvActiveLoans.BackgroundColor = System.Drawing.Color.White;
            this.dgvActiveLoans.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvActiveLoans.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvActiveLoans.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvActiveLoans.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvActiveLoans.ColumnHeadersHeight = 45;
            this.dgvActiveLoans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvActiveLoans.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvActiveLoans.EnableHeadersVisualStyles = false;
            this.dgvActiveLoans.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.dgvActiveLoans.Location = new System.Drawing.Point(54, 110);
            this.dgvActiveLoans.Name = "dgvActiveLoans";
            this.dgvActiveLoans.ReadOnly = true;
            this.dgvActiveLoans.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvActiveLoans.RowHeadersVisible = false;
            this.dgvActiveLoans.RowTemplate.Height = 50;
            this.dgvActiveLoans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvActiveLoans.Size = new System.Drawing.Size(930, 350);
            this.dgvActiveLoans.TabIndex = 2;
            // 
            // btnReturn
            // 
            this.btnReturn.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnReturn.FlatAppearance.BorderSize = 0;
            this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturn.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnReturn.ForeColor = System.Drawing.Color.White;
            this.btnReturn.Location = new System.Drawing.Point(419, 481);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(229, 55);
            this.btnReturn.TabIndex = 3;
            this.btnReturn.Text = "Вернуть книгу";
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // sideMenuPanel
            // 
            this.sideMenuPanel.BackColor = System.Drawing.Color.White;
            this.sideMenuPanel.Controls.Add(this.btnCloseMenu);
            this.sideMenuPanel.Controls.Add(this.lblMenuTitle);
            this.sideMenuPanel.Controls.Add(this.btnFinesMenu);
            this.sideMenuPanel.Controls.Add(this.btnReadersMenu);
            this.sideMenuPanel.Controls.Add(this.btnBooksMenu);
            this.sideMenuPanel.Location = new System.Drawing.Point(1100, 0);
            this.sideMenuPanel.Name = "sideMenuPanel";
            this.sideMenuPanel.Size = new System.Drawing.Size(260, 680);
            this.sideMenuPanel.TabIndex = 2;
            // 
            // btnCloseMenu
            // 
            this.btnCloseMenu.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnCloseMenu.FlatAppearance.BorderSize = 0;
            this.btnCloseMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseMenu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCloseMenu.ForeColor = System.Drawing.Color.White;
            this.btnCloseMenu.Location = new System.Drawing.Point(25, 610);
            this.btnCloseMenu.Name = "btnCloseMenu";
            this.btnCloseMenu.Size = new System.Drawing.Size(40, 40);
            this.btnCloseMenu.TabIndex = 4;
            this.btnCloseMenu.Text = "✕";
            this.btnCloseMenu.UseVisualStyleBackColor = false;
            this.btnCloseMenu.Click += new System.EventHandler(this.btnCloseMenu_Click);
            // 
            // lblMenuTitle
            // 
            this.lblMenuTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblMenuTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblMenuTitle.Location = new System.Drawing.Point(20, 20);
            this.lblMenuTitle.Name = "lblMenuTitle";
            this.lblMenuTitle.Size = new System.Drawing.Size(200, 30);
            this.lblMenuTitle.TabIndex = 0;
            this.lblMenuTitle.Text = "Меню";
            // 
            // btnFinesMenu
            // 
            this.btnFinesMenu.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnFinesMenu.FlatAppearance.BorderSize = 0;
            this.btnFinesMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFinesMenu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnFinesMenu.ForeColor = System.Drawing.Color.White;
            this.btnFinesMenu.Location = new System.Drawing.Point(25, 200);
            this.btnFinesMenu.Name = "btnFinesMenu";
            this.btnFinesMenu.Size = new System.Drawing.Size(200, 50);
            this.btnFinesMenu.TabIndex = 3;
            this.btnFinesMenu.Text = "Штрафы";
            this.btnFinesMenu.UseVisualStyleBackColor = false;
            this.btnFinesMenu.Click += new System.EventHandler(this.btnFinesMenu_Click);
            // 
            // btnReadersMenu
            // 
            this.btnReadersMenu.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnReadersMenu.FlatAppearance.BorderSize = 0;
            this.btnReadersMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReadersMenu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnReadersMenu.ForeColor = System.Drawing.Color.White;
            this.btnReadersMenu.Location = new System.Drawing.Point(25, 135);
            this.btnReadersMenu.Name = "btnReadersMenu";
            this.btnReadersMenu.Size = new System.Drawing.Size(200, 50);
            this.btnReadersMenu.TabIndex = 2;
            this.btnReadersMenu.Text = "Читатели";
            this.btnReadersMenu.UseVisualStyleBackColor = false;
            this.btnReadersMenu.Click += new System.EventHandler(this.btnReadersMenu_Click);
            // 
            // btnBooksMenu
            // 
            this.btnBooksMenu.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnBooksMenu.FlatAppearance.BorderSize = 0;
            this.btnBooksMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBooksMenu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnBooksMenu.ForeColor = System.Drawing.Color.White;
            this.btnBooksMenu.Location = new System.Drawing.Point(25, 70);
            this.btnBooksMenu.Name = "btnBooksMenu";
            this.btnBooksMenu.Size = new System.Drawing.Size(200, 50);
            this.btnBooksMenu.TabIndex = 1;
            this.btnBooksMenu.Text = "Книги";
            this.btnBooksMenu.UseVisualStyleBackColor = false;
            this.btnBooksMenu.Click += new System.EventHandler(this.btnBooksMenu_Click);
            // 
            // menuTimer
            // 
            this.menuTimer.Interval = 5;
            this.menuTimer.Tick += new System.EventHandler(this.menuTimer_Tick);
            // 
            // LoansForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 710);
            this.Controls.Add(this.sideMenuPanel);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoansForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Выдача и возврат книг";
            this.Load += new System.EventHandler(this.LoansForm_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.tabIssue.ResumeLayout(false);
            this.tabIssue.PerformLayout();
            this.tabReturn.ResumeLayout(false);
            this.tabReturn.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveLoans)).EndInit();
            this.sideMenuPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabIssue;
        private System.Windows.Forms.TabPage tabReturn;

        // Элементы вкладки выдачи
        private System.Windows.Forms.Label lblReader;
        private System.Windows.Forms.ComboBox cmbReader;
        private System.Windows.Forms.Label lblBook;
        private System.Windows.Forms.ComboBox cmbBook;
        private System.Windows.Forms.Label lblDueDate;
        private System.Windows.Forms.DateTimePicker dtpDueDate;
        private System.Windows.Forms.Button btnIssue;
        private System.Windows.Forms.Label lblReaderInfo;
        private System.Windows.Forms.Label lblBookInfo;

        // Элементы вкладки возврата
        private System.Windows.Forms.Label lblReturnReader;
        private System.Windows.Forms.ComboBox cmbReturnReader;
        private System.Windows.Forms.DataGridView dgvActiveLoans;
        private System.Windows.Forms.Button btnReturn;

        // Боковое меню
        private System.Windows.Forms.Panel sideMenuPanel;
        private System.Windows.Forms.Label lblMenuTitle;
        private System.Windows.Forms.Button btnBooksMenu;
        private System.Windows.Forms.Button btnReadersMenu;
        private System.Windows.Forms.Button btnFinesMenu;
        private System.Windows.Forms.Button btnCloseMenu;
        private System.Windows.Forms.Timer menuTimer;
        private System.ComponentModel.IContainer components;
    }
}