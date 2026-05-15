using System;

namespace MVC_Calculator.Models
{
    /// <summary>
    /// MODEL layer.
    ///
    /// Holds the application's business logic. It knows NOTHING about
    /// Windows Forms, buttons, text boxes, or the user. It can be unit
    /// tested in isolation and reused from any UI (WinForms, WPF,
    /// console, web API, ...).
    /// </summary>
    public class CalculatorModel
    {
        /// <summary>Addition – Exercise 3/4.</summary>
        public double Add(double num1, double num2) => num1 + num2;

        /// <summary>Subtraction – Activity 5.</summary>
        public double Subtract(double num1, double num2) => num1 - num2;

        /// <summary>Multiplication – Activity 5.</summary>
        public double Multiply(double num1, double num2) => num1 * num2;

        /// <summary>
        /// Division – Activity 5.
        /// Guards against divide-by-zero at the Model layer so the
        /// rule lives with the business logic, not in the UI.
        /// </summary>
        public double Divide(double num1, double num2)
        {
            if (num2 == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero.");
            }
            return num1 / num2;
        }
    }
}
