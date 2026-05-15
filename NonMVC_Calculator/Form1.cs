using System;
using System.Windows.Forms;

namespace NonMVC_Calculator
{
    /// <summary>
    /// Exercise 1 - A simple calculator form WITHOUT MVC.
    ///
    /// Notice that this single class is responsible for:
    ///   1. Building / handling the UI (View concern)
    ///   2. Reading and validating user input (Controller concern)
    ///   3. Performing the actual addition (Model / business-logic concern)
    ///
    /// This tight coupling is exactly the problem MVC is designed to solve
    /// (see Exercise 2 in REPORT.md).
    /// </summary>
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // UI + validation + business logic all mixed together
            if (!int.TryParse(txtNumber1.Text, out int num1) ||
                !int.TryParse(txtNumber2.Text, out int num2))
            {
                lblResult.Text = "Result: please enter valid integers";
                return;
            }

            int sum = num1 + num2;                // <-- business logic embedded in the View
            lblResult.Text = $"Result: {sum}";
        }
    }
}
