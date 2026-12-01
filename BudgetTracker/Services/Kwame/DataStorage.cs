/*
 * Name: Kwame Oteng-Manka
 * Program: Budget Tracker
 * Course Number: MISY 2315
 * Semester: Fall 2026
 * Description: Saves and loads user transactions
 *              and monthly budget settings.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Xml.Linq;

namespace BudgetTracker
{
    internal class DataStorage
    {
        // Establishes the folder where data is stored
        private static readonly string folderPath = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "BudgetTracker");

        // Establishes the file paths for saved data
        private static readonly string transactionPath =
            Path.Combine(folderPath, "transactions.xml");

        private static readonly string budgetPath =
            Path.Combine(folderPath, "budgets.xml");

        // Saves all transactions to an XML file
        public static void SaveTransactions(List<Transaction> transactions)
        {
            XElement root = new XElement("Transactions");

            foreach (Transaction transaction in transactions)
            {
                root.Add(new XElement("Transaction",
                    new XElement("Description", transaction.Description),
                    new XElement("Amount", transaction.Amount),
                    new XElement("Type", transaction.Type.ToString()),
                    new XElement("Category", transaction.Category),
                    new XElement("Date", transaction.Date)));
            }

            Directory.CreateDirectory(folderPath);
            root.Save(transactionPath);
        }

        // Loads previously saved transactions
        public static List<Transaction> LoadTransactions()
        {
            List<Transaction> transactions = new List<Transaction>();

            if (!File.Exists(transactionPath))
            {
                return transactions;
            }

            XElement root = XElement.Load(transactionPath);

            foreach (XElement item in root.Elements("Transaction"))
            {
                string description = (string)item.Element("Description");
                decimal amount = (decimal)item.Element("Amount");

                TransactionType type = (TransactionType)Enum.Parse(
                    typeof(TransactionType),
                    (string)item.Element("Type"));

                string category = (string)item.Element("Category");
                DateTime date = (DateTime)item.Element("Date");

                transactions.Add(new Transaction
                {
                    Description = description,
                    Amount = amount,
                    Type = type,
                    Category = category,
                    Date = date
                });
            }

            return transactions;
        }

        // Saves all monthly budget settings to an XML file
        public static void SaveBudgets(List<MonthlyBudget> budgets)
        {
            XElement root = new XElement("Budgets");

            foreach (MonthlyBudget budget in budgets)
            {
                root.Add(new XElement("Budget",
                    new XElement("Month", budget.Month),
                    new XElement("Year", budget.Year),
                    new XElement("Category", budget.Category),
                    new XElement("SpendingLimit", budget.SpendingLimit)));
            }

            Directory.CreateDirectory(folderPath);
            root.Save(budgetPath);
        }

        // Loads previously saved monthly budget settings
        public static List<MonthlyBudget> LoadBudgets()
        {
            List<MonthlyBudget> budgets = new List<MonthlyBudget>();

            if (!File.Exists(budgetPath))
            {
                return budgets;
            }

            XElement root = XElement.Load(budgetPath);

            foreach (XElement item in root.Elements("Budget"))
            {
                int month = (int)item.Element("Month");
                int year = (int)item.Element("Year");
                string category = (string)item.Element("Category");

                double spendingLimit =
                    (double)item.Element("SpendingLimit");

                budgets.Add(new MonthlyBudget(
                    month, year, category, spendingLimit));
            }

            return budgets;
        }
    }
}
