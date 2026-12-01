using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace BudgetTracker
{
    partial class DashboardForm : Form
    {
        private BudgetCalculator calculator;

        public DashboardForm()
        {
            InitializeComponent();

            List<Transaction> transactions = DataStorage.LoadTransactions();
            List<MonthlyBudget> budgets = DataStorage.LoadBudgets();

            calculator = new BudgetCalculator(transactions, budgets);
        }

        private void btRefresh_Click(object sender, EventArgs e)
        {

        }

        private void btClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lbBudget_Click(object sender, EventArgs e)
        {
        }

        private void lbExpenses_Click(object sender, EventArgs e)
        {
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}