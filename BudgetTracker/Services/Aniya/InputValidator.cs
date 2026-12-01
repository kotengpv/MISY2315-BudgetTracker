using System;

namespace BudgetTracker
{
    internal class InputValidator
    {
        // Checks whether an input is empty
        public static bool IsNotEmpty(string input)
        {
            return !string.IsNullOrWhiteSpace(input);
        }

        // Checks whether the amount is a positive number
        public static bool IsValidAmount(string input)
        {
            decimal amount;

            return decimal.TryParse(input, out amount)
                && amount > 0;
        }

        // Checks whether the date is valid
        public static bool IsValidDate(string input)
        {
            DateTime date;

            return DateTime.TryParse(input, out date);
        }

        // Checks whether a category was entered
        public static bool IsValidCategory(string category)
        {
            return !string.IsNullOrWhiteSpace(category);
        }

        // Checks whether the transaction is Income or Expense
        public static bool IsValidTransactionType(string type)
        {
            return type == "Income" || type == "Expense";
        }

        // Checks whether a description was entered
        public static bool IsValidDescription(string description)
        {
            return !string.IsNullOrWhiteSpace(description);
        }

        // Checks whether the selected month is valid
        public static bool IsValidMonth(int month)
        {
            return month >= 0 && month <= 11;
        }

        // Checks whether the selected year is valid
        public static bool IsValidYear(int year)
        {
            return year >= 1 && year <= 9999;
        }
    }
}
