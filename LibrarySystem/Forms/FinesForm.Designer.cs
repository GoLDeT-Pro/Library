namespace LibrarySystem.Forms
{
    partial class FinesForm
    {
        private System.ComponentModel.IContainer components = null;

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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.lblHeader = new System.Windows.Forms.Label();
            this.dgvFines = new System.Windows.Forms.DataGridView();
            this.btnPay = new System.Windows.Forms.Button();
            this.filterContainer = new System.Windows.Forms.Panel();
            this.cmbReaderFilter = new System.Windows.Forms.ComboBox();
            this.lblReaderFilter = new System.Windows.Forms.Label();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.lblStatusFilter = new System.Windows.Forms.Label();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.lblFilters = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.sideMenuPanel = new System.Windows.Forms.Panel();
            this.btnCloseMenu = new System.Windows.Forms.Button();
            this.lblMenuTitle = new System.Windows.Forms.Label();
            this.btnFinesMenu = new System.Windows.Forms.Button();
            this.btnLoansMenu = new System.Windows.Forms.Button();
            this.btnReadersMenu = new System.Windows.Forms.Button();
            this.menuTimer = new System.Windows.Forms.Timer(this.components);
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFines)).BeginInit();
            this.filterContainer.SuspendLayout();
            this.sideMenuPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.DodgerBlue;
            this.panelHeader.Controls.Add(this.button1);
            this.panelHeader.Controls.Add(this.lblHeader);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1100, 70);
            this.panelHeader.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.BackgroundImage = global::LibrarySystem.Properties.Resources.letter;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(1048, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(40, 46);
            this.button1.TabIndex = 6;
            this.button1.UseMnemonic = false;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(24, 17);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(116, 32);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Штрафы";
            // 
            // dgvFines
            // 
            this.dgvFines.AllowUserToAddRows = false;
            this.dgvFines.AllowUserToDeleteRows = false;
            this.dgvFines.BackgroundColor = System.Drawing.Color.White;
            this.dgvFines.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFines.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvFines.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvFines.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvFines.ColumnHeadersHeight = 50;
            this.dgvFines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvFines.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvFines.EnableHeadersVisualStyles = false;
            this.dgvFines.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.dgvFines.Location = new System.Drawing.Point(30, 197);
            this.dgvFines.Name = "dgvFines";
            this.dgvFines.ReadOnly = true;
            this.dgvFines.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvFines.RowHeadersVisible = false;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.dgvFines.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvFines.RowTemplate.Height = 45;
            this.dgvFines.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvFines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFines.Size = new System.Drawing.Size(1040, 389);
            this.dgvFines.TabIndex = 2;
            // 
            // btnPay
            // 
            this.btnPay.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnPay.FlatAppearance.BorderSize = 0;
            this.btnPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPay.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnPay.ForeColor = System.Drawing.Color.White;
            this.btnPay.Location = new System.Drawing.Point(426, 599);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(255, 50);
            this.btnPay.TabIndex = 0;
            this.btnPay.Text = "Оплатить штраф";
            this.btnPay.UseVisualStyleBackColor = false;
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            // 
            // filterContainer
            // 
            this.filterContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.filterContainer.Controls.Add(this.cmbReaderFilter);
            this.filterContainer.Controls.Add(this.lblReaderFilter);
            this.filterContainer.Controls.Add(this.cmbStatusFilter);
            this.filterContainer.Controls.Add(this.lblStatusFilter);
            this.filterContainer.Controls.Add(this.btnClearFilter);
            this.filterContainer.Location = new System.Drawing.Point(30, 122);
            this.filterContainer.Name = "filterContainer";
            this.filterContainer.Size = new System.Drawing.Size(800, 50);
            this.filterContainer.TabIndex = 4;
            // 
            // cmbReaderFilter
            // 
            this.cmbReaderFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReaderFilter.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbReaderFilter.FormattingEnabled = true;
            this.cmbReaderFilter.Location = new System.Drawing.Point(100, 12);
            this.cmbReaderFilter.Name = "cmbReaderFilter";
            this.cmbReaderFilter.Size = new System.Drawing.Size(200, 28);
            this.cmbReaderFilter.TabIndex = 4;
            this.cmbReaderFilter.SelectedIndexChanged += new System.EventHandler(this.cmbReaderFilter_SelectedIndexChanged);
            // 
            // lblReaderFilter
            // 
            this.lblReaderFilter.AutoSize = true;
            this.lblReaderFilter.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblReaderFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblReaderFilter.Location = new System.Drawing.Point(20, 15);
            this.lblReaderFilter.Name = "lblReaderFilter";
            this.lblReaderFilter.Size = new System.Drawing.Size(72, 20);
            this.lblReaderFilter.TabIndex = 3;
            this.lblReaderFilter.Text = "Читатель";
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbStatusFilter.FormattingEnabled = true;
            this.cmbStatusFilter.Items.AddRange(new object[] {
            "Все",
            "Неоплаченные",
            "Оплаченные"});
            this.cmbStatusFilter.Location = new System.Drawing.Point(430, 12);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(150, 28);
            this.cmbStatusFilter.TabIndex = 2;
            this.cmbStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cmbStatusFilter_SelectedIndexChanged);
            // 
            // lblStatusFilter
            // 
            this.lblStatusFilter.AutoSize = true;
            this.lblStatusFilter.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblStatusFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblStatusFilter.Location = new System.Drawing.Point(350, 15);
            this.lblStatusFilter.Name = "lblStatusFilter";
            this.lblStatusFilter.Size = new System.Drawing.Size(52, 20);
            this.lblStatusFilter.TabIndex = 1;
            this.lblStatusFilter.Text = "Статус";
            // 
            // btnClearFilter
            // 
            this.btnClearFilter.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnClearFilter.FlatAppearance.BorderSize = 0;
            this.btnClearFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearFilter.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnClearFilter.ForeColor = System.Drawing.Color.White;
            this.btnClearFilter.Location = new System.Drawing.Point(631, 8);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(151, 35);
            this.btnClearFilter.TabIndex = 0;
            this.btnClearFilter.Text = "Сбросить";
            this.btnClearFilter.UseVisualStyleBackColor = false;
            this.btnClearFilter.Click += new System.EventHandler(this.btnClearFilter_Click);
            // 
            // lblFilters
            // 
            this.lblFilters.AutoSize = true;
            this.lblFilters.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFilters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lblFilters.Location = new System.Drawing.Point(30, 92);
            this.lblFilters.Name = "lblFilters";
            this.lblFilters.Size = new System.Drawing.Size(126, 19);
            this.lblFilters.TabIndex = 3;
            this.lblFilters.Text = "Фильтры штрафов";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotal.Location = new System.Drawing.Point(30, 599);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(0, 21);
            this.lblTotal.TabIndex = 5;
            // 
            // sideMenuPanel
            // 
            this.sideMenuPanel.BackColor = System.Drawing.Color.White;
            this.sideMenuPanel.Controls.Add(this.btnCloseMenu);
            this.sideMenuPanel.Controls.Add(this.lblMenuTitle);
            this.sideMenuPanel.Controls.Add(this.btnFinesMenu);
            this.sideMenuPanel.Controls.Add(this.btnLoansMenu);
            this.sideMenuPanel.Controls.Add(this.btnReadersMenu);
            this.sideMenuPanel.Location = new System.Drawing.Point(1100, 0);
            this.sideMenuPanel.Name = "sideMenuPanel";
            this.sideMenuPanel.Size = new System.Drawing.Size(260, 710);
            this.sideMenuPanel.TabIndex = 7;
            // 
            // btnCloseMenu
            // 
            this.btnCloseMenu.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnCloseMenu.FlatAppearance.BorderSize = 0;
            this.btnCloseMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseMenu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCloseMenu.ForeColor = System.Drawing.Color.White;
            this.btnCloseMenu.Location = new System.Drawing.Point(23, 640);
            this.btnCloseMenu.Name = "btnCloseMenu";
            this.btnCloseMenu.Size = new System.Drawing.Size(40, 40);
            this.btnCloseMenu.TabIndex = 4;
            this.btnCloseMenu.Text = "✕";
            this.btnCloseMenu.UseVisualStyleBackColor = false;
            this.btnCloseMenu.Click += new System.EventHandler(this.btnCloseMenu_Click);
            // 
            // lblMenuTitle
            // 
            this.lblMenuTitle.AutoSize = true;
            this.lblMenuTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblMenuTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblMenuTitle.Location = new System.Drawing.Point(18, 20);
            this.lblMenuTitle.Name = "lblMenuTitle";
            this.lblMenuTitle.Size = new System.Drawing.Size(69, 25);
            this.lblMenuTitle.TabIndex = 3;
            this.lblMenuTitle.Text = "Меню";
            // 
            // btnFinesMenu
            // 
            this.btnFinesMenu.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnFinesMenu.FlatAppearance.BorderSize = 0;
            this.btnFinesMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFinesMenu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnFinesMenu.ForeColor = System.Drawing.Color.White;
            this.btnFinesMenu.Location = new System.Drawing.Point(23, 220);
            this.btnFinesMenu.Name = "btnFinesMenu";
            this.btnFinesMenu.Size = new System.Drawing.Size(200, 50);
            this.btnFinesMenu.TabIndex = 2;
            this.btnFinesMenu.Text = "Читатели";
            this.btnFinesMenu.UseVisualStyleBackColor = false;
            this.btnFinesMenu.Click += new System.EventHandler(this.btnFinesMenu_Click);
            // 
            // btnLoansMenu
            // 
            this.btnLoansMenu.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnLoansMenu.FlatAppearance.BorderSize = 0;
            this.btnLoansMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoansMenu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLoansMenu.ForeColor = System.Drawing.Color.White;
            this.btnLoansMenu.Location = new System.Drawing.Point(23, 150);
            this.btnLoansMenu.Name = "btnLoansMenu";
            this.btnLoansMenu.Size = new System.Drawing.Size(200, 50);
            this.btnLoansMenu.TabIndex = 1;
            this.btnLoansMenu.Text = "Выдачи/Возврат";
            this.btnLoansMenu.UseVisualStyleBackColor = false;
            this.btnLoansMenu.Click += new System.EventHandler(this.btnLoansMenu_Click);
            // 
            // btnReadersMenu
            // 
            this.btnReadersMenu.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnReadersMenu.FlatAppearance.BorderSize = 0;
            this.btnReadersMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReadersMenu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnReadersMenu.ForeColor = System.Drawing.Color.White;
            this.btnReadersMenu.Location = new System.Drawing.Point(23, 80);
            this.btnReadersMenu.Name = "btnReadersMenu";
            this.btnReadersMenu.Size = new System.Drawing.Size(200, 50);
            this.btnReadersMenu.TabIndex = 0;
            this.btnReadersMenu.Text = "Книги";
            this.btnReadersMenu.UseVisualStyleBackColor = false;
            this.btnReadersMenu.Click += new System.EventHandler(this.btnReadersMenu_Click);
            // 
            // menuTimer
            // 
            this.menuTimer.Interval = 5;
            this.menuTimer.Tick += new System.EventHandler(this.menuTimer_Tick);
            // 
            // FinesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 710);
            this.Controls.Add(this.sideMenuPanel);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.filterContainer);
            this.Controls.Add(this.lblFilters);
            this.Controls.Add(this.dgvFines);
            this.Controls.Add(this.btnPay);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FinesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Учёт штрафов";
            this.Load += new System.EventHandler(this.FinesForm_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFines)).EndInit();
            this.filterContainer.ResumeLayout(false);
            this.filterContainer.PerformLayout();
            this.sideMenuPanel.ResumeLayout(false);
            this.sideMenuPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.DataGridView dgvFines;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.Panel filterContainer;
        private System.Windows.Forms.ComboBox cmbReaderFilter;
        private System.Windows.Forms.Label lblReaderFilter;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.Label lblStatusFilter;
        private System.Windows.Forms.Button btnClearFilter;
        private System.Windows.Forms.Label lblFilters;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button button1;

        private System.Windows.Forms.Panel sideMenuPanel;
        private System.Windows.Forms.Button btnReadersMenu;
        private System.Windows.Forms.Button btnLoansMenu;
        private System.Windows.Forms.Button btnFinesMenu;
        private System.Windows.Forms.Button btnCloseMenu;
        private System.Windows.Forms.Label lblMenuTitle;
        private System.Windows.Forms.Timer menuTimer;
    }
}