using System;
using System.Windows.Forms;

namespace MVC_Calculator.Views
{
    /// <summary>
    /// VIEW layer.
    ///
    /// Only responsibility: render the UI and forward raw user actions
    /// to the Controller through events. It contains NO arithmetic and
    /// NO knowledge of the Model.
    /// </summary>
    public partial class CalculatorForm : Form, ICalculatorView
    {
        public CalculatorForm()
        {
            InitializeComponent();

            // Re-publish WinForms button clicks as the abstract
            // events declared on ICalculatorView.
            btnAdd.Click      += (s, e) => AddClicked?.Invoke(this, EventArgs.Empty);
            btnSubtract.Click += (s, e) => SubtractClicked?.Invoke(this, EventArgs.Empty);
            btnMultiply.Click += (s, e) => MultiplyClicked?.Invoke(this, EventArgs.Empty);
            btnDivide.Click   += (s, e) => DivideClicked?.Invoke(this, EventArgs.Empty);
        }

        // ---- ICalculatorView ----------------------------------------------------

        public string Number1Text => txtNumber1.Text;
        public string Number2Text => txtNumber2.Text;

        public void ShowResult(double result)
        {
            lblResult.ForeColor = System.Drawing.Color.Black;
            lblResult.Text      = $"Result: {result}";
        }

        public void ShowError(string message)
        {
            lblResult.ForeColor = System.Drawing.Color.Firebrick;
            lblResult.Text      = $"Error: {message}";
        }

        public event EventHandler? AddClicked;
        public event EventHandler? SubtractClicked;
        public event EventHandler? MultiplyClicked;
        public event EventHandler? DivideClicked;
    }
}
