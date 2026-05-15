using System;
using System.Windows.Forms;
using MVC_Calculator.Controllers;
using MVC_Calculator.Models;
using MVC_Calculator.Views;

namespace MVC_Calculator
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the MVC application.
        ///  This is where the three layers are wired together
        ///  (a tiny "composition root").
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // 1. Build the Model
            var model = new CalculatorModel();

            // 2. Build the View
            var view = new CalculatorForm();

            // 3. Build the Controller and inject the other two
            var controller = new CalculatorController(view, model);

            // 4. Run the application using the View created above
            Application.Run(view);
        }
    }
}
