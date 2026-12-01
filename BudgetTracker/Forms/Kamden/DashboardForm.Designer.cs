namespace BudgetTracker
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbTitle = new System.Windows.Forms.Label();
            this.lbMonth = new System.Windows.Forms.Label();
            this.lbYear = new System.Windows.Forms.Label();
            this.cmbMonth = new System.Windows.Forms.ComboBox();
            this.cmbYear = new System.Windows.Forms.ComboBox();
            this.grpIncome = new System.Windows.Forms.GroupBox();
            this.grpExpenses = new System.Windows.Forms.GroupBox();
            this.grpRemaining = new System.Windows.Forms.GroupBox();
            this.lbIncome = new System.Windows.Forms.Label();
            this.lbExpenses = new System.Windows.Forms.Label();
            this.lbRemaining = new System.Windows.Forms.Label();
            this.lbWarning = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lbBudgetUsed = new System.Windows.Forms.Label();
            this.lbBudget = new System.Windows.Forms.Label();
            this.dgvTransactions = new System.Windows.Forms.DataGridView();
            this.lbHistory = new System.Windows.Forms.Label();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btRefresh = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpIncome.SuspendLayout();
            this.grpExpenses.SuspendLayout();
            this.grpRemaining.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).BeginInit();
            this.SuspendLayout();
            // 
            // lbTitle
            // 
            this.lbTitle.AutoSize = true;
            this.lbTitle.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTitle.Location = new System.Drawing.Point(12, 9);
            this.lbTitle.Name = "lbTitle";
            this.lbTitle.Size = new System.Drawing.Size(373, 37);
            this.lbTitle.TabIndex = 1;
            this.lbTitle.Text = "Monthly Budget Dashboard";
            // 
            // lbMonth
            // 
            this.lbMonth.AutoSize = true;
            this.lbMonth.Location = new System.Drawing.Point(16, 63);
            this.lbMonth.Name = "lbMonth";
            this.lbMonth.Size = new System.Drawing.Size(49, 17);
            this.lbMonth.TabIndex = 2;
            this.lbMonth.Text = "Month:";
            // 
            // lbYear
            // 
            this.lbYear.AutoSize = true;
            this.lbYear.Location = new System.Drawing.Point(203, 63);
            this.lbYear.Name = "lbYear";
            this.lbYear.Size = new System.Drawing.Size(36, 17);
            this.lbYear.TabIndex = 3;
            this.lbYear.Text = "Year:";
            // 
            // cmbMonth
            // 
            this.cmbMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMonth.FormattingEnabled = true;
            this.cmbMonth.Items.AddRange(new object[] {
            "January",
            "",
            "February",
            "",
            "March",
            "",
            "April",
            "",
            "May",
            "",
            "June",
            "",
            "July",
            "",
            "August",
            "",
            "September",
            "",
            "October",
            "",
            "November",
            "",
            "December"});
            this.cmbMonth.Location = new System.Drawing.Point(71, 60);
            this.cmbMonth.Name = "cmbMonth";
            this.cmbMonth.Size = new System.Drawing.Size(121, 25);
            this.cmbMonth.TabIndex = 4;
            // 
            // cmbYear
            // 
            this.cmbYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYear.FormattingEnabled = true;
            this.cmbYear.Items.AddRange(new object[] {
            "2025",
            "",
            "2026",
            "",
            "2027",
            "",
            "2028",
            "",
            "2029",
            "2030"});
            this.cmbYear.Location = new System.Drawing.Point(245, 60);
            this.cmbYear.Name = "cmbYear";
            this.cmbYear.Size = new System.Drawing.Size(121, 25);
            this.cmbYear.TabIndex = 5;
            // 
            // grpIncome
            // 
            this.grpIncome.Controls.Add(this.lbIncome);
            this.grpIncome.Location = new System.Drawing.Point(20, 100);
            this.grpIncome.Name = "grpIncome";
            this.grpIncome.Size = new System.Drawing.Size(240, 90);
            this.grpIncome.TabIndex = 6;
            this.grpIncome.TabStop = false;
            this.grpIncome.Text = "Income";
            // 
            // grpExpenses
            // 
            this.grpExpenses.Controls.Add(this.lbExpenses);
            this.grpExpenses.Location = new System.Drawing.Point(270, 100);
            this.grpExpenses.Name = "grpExpenses";
            this.grpExpenses.Size = new System.Drawing.Size(240, 90);
            this.grpExpenses.TabIndex = 7;
            this.grpExpenses.TabStop = false;
            this.grpExpenses.Text = "Expenses";
            // 
            // grpRemaining
            // 
            this.grpRemaining.Controls.Add(this.lbRemaining);
            this.grpRemaining.Location = new System.Drawing.Point(520, 100);
            this.grpRemaining.Name = "grpRemaining";
            this.grpRemaining.Size = new System.Drawing.Size(240, 90);
            this.grpRemaining.TabIndex = 8;
            this.grpRemaining.TabStop = false;
            this.grpRemaining.Text = "Remaining";
            // 
            // lbIncome
            // 
            this.lbIncome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbIncome.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbIncome.ForeColor = System.Drawing.Color.Green;
            this.lbIncome.Location = new System.Drawing.Point(3, 21);
            this.lbIncome.Name = "lbIncome";
            this.lbIncome.Size = new System.Drawing.Size(234, 66);
            this.lbIncome.TabIndex = 0;
            this.lbIncome.Text = "$0.00";
            this.lbIncome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbExpenses
            // 
            this.lbExpenses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbExpenses.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbExpenses.ForeColor = System.Drawing.Color.Red;
            this.lbExpenses.Location = new System.Drawing.Point(3, 21);
            this.lbExpenses.Name = "lbExpenses";
            this.lbExpenses.Size = new System.Drawing.Size(234, 66);
            this.lbExpenses.TabIndex = 0;
            this.lbExpenses.Text = "$0.00";
            this.lbExpenses.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbExpenses.Click += new System.EventHandler(this.lbExpenses_Click);
            // 
            // lbRemaining
            // 
            this.lbRemaining.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbRemaining.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRemaining.ForeColor = System.Drawing.Color.Green;
            this.lbRemaining.Location = new System.Drawing.Point(3, 21);
            this.lbRemaining.Name = "lbRemaining";
            this.lbRemaining.Size = new System.Drawing.Size(234, 66);
            this.lbRemaining.TabIndex = 0;
            this.lbRemaining.Text = "$0.00";
            this.lbRemaining.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbWarning
            // 
            this.lbWarning.AutoSize = true;
            this.lbWarning.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbWarning.Location = new System.Drawing.Point(17, 304);
            this.lbWarning.Name = "lbWarning";
            this.lbWarning.Size = new System.Drawing.Size(86, 17);
            this.lbWarning.TabIndex = 9;
            this.lbWarning.Text = "No warnings";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(20, 232);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(740, 23);
            this.progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBar1.TabIndex = 10;
            // 
            // lbBudgetUsed
            // 
            this.lbBudgetUsed.AutoSize = true;
            this.lbBudgetUsed.Location = new System.Drawing.Point(17, 268);
            this.lbBudgetUsed.Name = "lbBudgetUsed";
            this.lbBudgetUsed.Size = new System.Drawing.Size(108, 17);
            this.lbBudgetUsed.TabIndex = 11;
            this.lbBudgetUsed.Text = "Budget Used: 0%";
            // 
            // lbBudget
            // 
            this.lbBudget.AutoSize = true;
            this.lbBudget.Location = new System.Drawing.Point(16, 203);
            this.lbBudget.Name = "lbBudget";
            this.lbBudget.Size = new System.Drawing.Size(138, 17);
            this.lbBudget.TabIndex = 12;
            this.lbBudget.Text = "Monthly Budget: $0.00";
            this.lbBudget.Click += new System.EventHandler(this.lbBudget_Click);
            // 
            // dgvTransactions
            // 
            this.dgvTransactions.AllowUserToAddRows = false;
            this.dgvTransactions.AllowUserToDeleteRows = false;
            this.dgvTransactions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTransactions.BackgroundColor = System.Drawing.Color.White;
            this.dgvTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTransactions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDate,
            this.colDescription,
            this.colCategory,
            this.colType,
            this.colAmount});
            this.dgvTransactions.Location = new System.Drawing.Point(20, 382);
            this.dgvTransactions.MultiSelect = false;
            this.dgvTransactions.Name = "dgvTransactions";
            this.dgvTransactions.ReadOnly = true;
            this.dgvTransactions.RowHeadersVisible = false;
            this.dgvTransactions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTransactions.Size = new System.Drawing.Size(740, 180);
            this.dgvTransactions.TabIndex = 13;
            // 
            // lbHistory
            // 
            this.lbHistory.AutoSize = true;
            this.lbHistory.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbHistory.Location = new System.Drawing.Point(12, 338);
            this.lbHistory.Name = "lbHistory";
            this.lbHistory.Size = new System.Drawing.Size(186, 25);
            this.lbHistory.TabIndex = 14;
            this.lbHistory.Text = "Transaction History";
            // 
            // colDate
            // 
            this.colDate.HeaderText = "Date";
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // colDescription
            // 
            this.colDescription.HeaderText = "Description";
            this.colDescription.Name = "colDescription";
            this.colDescription.ReadOnly = true;
            // 
            // colCategory
            // 
            this.colCategory.HeaderText = "Category";
            this.colCategory.Name = "colCategory";
            this.colCategory.ReadOnly = true;
            // 
            // colType
            // 
            this.colType.HeaderText = "Type";
            this.colType.Name = "colType";
            this.colType.ReadOnly = true;
            // 
            // colAmount
            // 
            this.colAmount.HeaderText = "Amount";
            this.colAmount.Name = "colAmount";
            this.colAmount.ReadOnly = true;
            // 
            // btRefresh
            // 
            this.btRefresh.Location = new System.Drawing.Point(17, 625);
            this.btRefresh.Name = "btRefresh";
            this.btRefresh.Size = new System.Drawing.Size(120, 35);
            this.btRefresh.TabIndex = 15;
            this.btRefresh.Text = "Refresh";
            this.btRefresh.UseVisualStyleBackColor = true;
            this.btRefresh.Click += new System.EventHandler(this.btRefresh_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(219, 625);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 35);
            this.btnClose.TabIndex = 16;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(915, 799);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btRefresh);
            this.Controls.Add(this.lbHistory);
            this.Controls.Add(this.dgvTransactions);
            this.Controls.Add(this.lbBudget);
            this.Controls.Add(this.lbBudgetUsed);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.lbWarning);
            this.Controls.Add(this.grpRemaining);
            this.Controls.Add(this.grpExpenses);
            this.Controls.Add(this.grpIncome);
            this.Controls.Add(this.cmbYear);
            this.Controls.Add(this.cmbMonth);
            this.Controls.Add(this.lbYear);
            this.Controls.Add(this.lbMonth);
            this.Controls.Add(this.lbTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "DashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Monthly Budget Dashboard";
            this.grpIncome.ResumeLayout(false);
            this.grpExpenses.ResumeLayout(false);
            this.grpRemaining.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbTitle;
        private System.Windows.Forms.Label lbMonth;
        private System.Windows.Forms.Label lbYear;
        private System.Windows.Forms.ComboBox cmbMonth;
        private System.Windows.Forms.ComboBox cmbYear;
        private System.Windows.Forms.GroupBox grpIncome;
        private System.Windows.Forms.Label lbIncome;
        private System.Windows.Forms.GroupBox grpExpenses;
        private System.Windows.Forms.Label lbExpenses;
        private System.Windows.Forms.GroupBox grpRemaining;
        private System.Windows.Forms.Label lbRemaining;
        private System.Windows.Forms.Label lbWarning;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lbBudgetUsed;
        private System.Windows.Forms.Label lbBudget;
        private System.Windows.Forms.DataGridView dgvTransactions;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private System.Windows.Forms.Label lbHistory;
        private System.Windows.Forms.Button btRefresh;
        private System.Windows.Forms.Button btnClose;
    }
}
