using System;
using MVC_Calculator.Models;
using MVC_Calculator.Views;

namespace MVC_Calculator.Controllers
{
    /// <summary>
    /// CONTROLLER layer.
    ///
    /// Mediates between View and Model:
    ///   * subscribes to user-action events raised by the View,
    ///   * pulls the raw input values out of the View,
    ///   * validates / parses them,
    ///   * asks the Model to perform the business operation,
    ///   * pushes the result (or an error) back to the View.
    ///
    /// The Controller never touches WinForms types directly and the
    /// Model never touches the View – the dependency arrows all flow
    /// inward toward this class.
    /// </summary>
    public class CalculatorController
    {
        private readonly ICalculatorView _view;
        private readonly CalculatorModel _model;

        public CalculatorController(ICalculatorView view, CalculatorModel model)
        {
            _view  = view  ?? throw new ArgumentNullException(nameof(view));
            _model = model ?? throw new ArgumentNullException(nameof(model));

            // Wire UI events -> controller handlers
            _view.AddClicked      += (_, _) => Execute(_model.Add);
            _view.SubtractClicked += (_, _) => Execute(_model.Subtract);
            _view.MultiplyClicked += (_, _) => Execute(_model.Multiply);
            _view.DivideClicked   += (_, _) => Execute(_model.Divide);
        }

        /// <summary>
        /// Shared pipeline: parse -> call model operation -> render result.
        /// </summary>
        private void Execute(Func<double, double, double> operation)
        {
            if (!TryParseInputs(out double num1, out double num2))
            {
                _view.ShowError("please enter valid numbers in both fields.");
                return;
            }

            try
            {
                double result = operation(num1, num2);
                _view.ShowResult(result);
            }
            catch (DivideByZeroException ex)
            {
                _view.ShowError(ex.Message);
            }
        }

        private bool TryParseInputs(out double num1, out double num2)
        {
            bool ok1 = double.TryParse(_view.Number1Text, out num1);
            bool ok2 = double.TryParse(_view.Number2Text, out num2);
            return ok1 && ok2;
        }
    }
}
