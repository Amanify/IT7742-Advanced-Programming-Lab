using System;

namespace MVC_Calculator.Views
{
    /// <summary>
    /// View abstraction the Controller programs against.
    ///
    /// Defining an interface (instead of having the Controller
    /// reference the concrete <see cref="CalculatorForm"/>) keeps
    /// the Controller decoupled from Windows Forms entirely – it
    /// could be reused with a different UI technology.
    /// </summary>
    public interface ICalculatorView
    {
        /// <summary>Raw text the user typed into the first textbox.</summary>
        string Number1Text { get; }

        /// <summary>Raw text the user typed into the second textbox.</summary>
        string Number2Text { get; }

        /// <summary>Show a successful calculation result.</summary>
        void ShowResult(double result);

        /// <summary>Show an error message to the user.</summary>
        void ShowError(string message);

        /// <summary>Fired when the user presses the Add button.</summary>
        event EventHandler AddClicked;

        /// <summary>Fired when the user presses the Subtract button.</summary>
        event EventHandler SubtractClicked;

        /// <summary>Fired when the user presses the Multiply button.</summary>
        event EventHandler MultiplyClicked;

        /// <summary>Fired when the user presses the Divide button.</summary>
        event EventHandler DivideClicked;
    }
}
