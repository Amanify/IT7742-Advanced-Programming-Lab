# IT7742 Advanced Programming – Week 8

## Model–View–Controller (MVC) with Windows Forms

This deliverable contains **two** Visual Studio projects plus this written
report. Together they cover Exercises 1 – 6 of the Week 8 lab.

```
/app
├── NonMVC_Calculator/      <-- Exercise 1  (everything in one Form)
├── MVC_Calculator/         <-- Exercises 3, 4, 5  (refactored to MVC)
└── REPORT.md               <-- Exercises 2 & 6  (discussion)
```

---

## Exercise 1 – Simple Windows Forms Calculator (Non-MVC)

Project: `NonMVC_Calculator/`

Controls on `Form1`:

| Control  | Name        | Purpose               |
| -------- | ----------- | --------------------- |
| TextBox  | `txtNumber1`| First operand input   |
| TextBox  | `txtNumber2`| Second operand input  |
| Button   | `btnAdd`    | Triggers the addition |
| Label    | `lblResult` | Shows the result      |

The click handler (`btnAdd_Click` in `Form1.cs`) reads both textboxes,
parses them as `int`, adds them and writes the sum into `lblResult`.

**Run it**

```bash
cd NonMVC_Calculator
dotnet run
```

---

## Exercise 2 – Problems With the Non-MVC Implementation

Reflecting on `Form1.cs`, three concrete issues appear:

1. **Tight code coupling.**
   `Form1` simultaneously plays three roles:
   * View (it draws the textboxes / label),
   * Controller (it reads the input and decides what to do on click),
   * Model (it actually performs `num1 + num2`).
   Any change to one role risks breaking the other two.

2. **Lack of reusability.**
   The addition rule lives *inside* an event handler of a WinForms
   class. We can't reuse it from a unit test, a console app, a web API,
   or a different UI without copy-pasting the line `int sum = num1 + num2;`.

3. **Difficulty in maintenance.**
   As features grow (subtract, multiply, divide, history, themes,
   localization …) `Form1` becomes a "god class": hundreds of lines
   where UI code and business rules are interleaved. Finding a bug or
   adding a feature becomes slow and error-prone.

These three pains motivate the MVC refactor in Exercise 3.

---

## Exercise 3 – Refactor to MVC (Design)

Project: `MVC_Calculator/`

```
MVC_Calculator/
├── Models/
│   └── CalculatorModel.cs          <-- pure business logic
├── Views/
│   ├── ICalculatorView.cs          <-- abstraction the controller uses
│   ├── CalculatorForm.cs           <-- WinForms implementation
│   └── CalculatorForm.Designer.cs  <-- designer-generated UI
├── Controllers/
│   └── CalculatorController.cs     <-- mediator: view <-> model
└── Program.cs                      <-- composition root (wires it all)
```

Dependency direction:

```
   View  ───events──▶  Controller  ───calls──▶  Model
   ▲                                              │
   └──────── ShowResult / ShowError ──────────────┘
```

* The **Model** knows nothing about WinForms.
* The **View** knows nothing about arithmetic.
* The **Controller** is the only place that knows about both, and it
  only depends on the `ICalculatorView` *interface*, not the concrete
  form class – so the controller could be reused with a different UI.

---

## Exercise 4 – Implement & Test the MVC Solution

* **`CalculatorModel.Add(double, double)`** performs the addition.
* **`CalculatorForm`** raises `AddClicked` when the user presses the
  button; it exposes `Number1Text` / `Number2Text` and the
  `ShowResult` / `ShowError` methods.
* **`CalculatorController`** subscribes to `AddClicked`, parses the
  inputs through `ICalculatorView`, calls `model.Add(...)`, and pushes
  the result back via `view.ShowResult(...)`.

**Run it**

```bash
cd MVC_Calculator
dotnet run
```

Try `12 + 30` → label shows `Result: 42`.
Try `abc + 5` → label shows `Error: please enter valid numbers in both fields.`

---

## Activity 5 – Adding More Operations

Adding subtract / multiply / divide is now a localized change:

| Layer         | What changed                                                |
| ------------- | ----------------------------------------------------------- |
| **Model**     | Added `Subtract`, `Multiply`, `Divide` methods.             |
| **View**      | Added three buttons + three new events on `ICalculatorView`.|
| **Controller**| One extra event subscription per operation – the shared `Execute(Func<double,double,double>)` helper handles parsing, error reporting and rendering for every operation. |

Divide-by-zero is enforced inside the **Model** (where the rule belongs)
and surfaced to the user via `ICalculatorView.ShowError`.

---

## Activity 6 – Wrap-Up & Discussion

### Benefits of MVC observed in this lab

* **Separation of concerns.** UI code, mediation code and business
  rules live in different files with a single responsibility each.
* **Testability.** `CalculatorModel` can be unit-tested without
  spinning up any UI. The controller can be tested against a fake
  `ICalculatorView`.
* **Reusability.** `CalculatorModel` is plain C#; it could be reused
  in a WPF app, a Blazor page, a Web API, or a console tool with zero
  changes.
* **Maintainability / scalability.** Adding "power", "modulo" or
  "history" only touches the relevant layer. The View doesn't get
  polluted with math, and the Model doesn't get polluted with
  `MessageBox.Show`.
* **Parallel development.** One developer can iterate on the form
  layout while another evolves the math rules, because both program
  against the `ICalculatorView` contract.

### Challenges encountered during the refactor

* **More files, more ceremony.** For a 1-operation calculator MVC
  looks like over-engineering. The pay-off only appears when features
  start piling up (Activity 5 demonstrates this).
* **Choosing how View ↔ Controller communicate.** We used C# events
  (`AddClicked`, `SubtractClicked`, …) plus an `ICalculatorView`
  interface. A simpler alternative is to let the View hold a reference
  to a concrete controller and call `controller.OnAdd()` directly,
  but that re-introduces a hard coupling from View to Controller.
* **Where does validation live?** Input *parsing* lives in the
  Controller (it's a UI-input concern), while domain rules like
  "cannot divide by zero" live in the Model. Drawing that line
  consistently takes discipline.
* **Wiring everything up.** `Program.cs` becomes a small "composition
  root" that instantiates Model, View and Controller and connects
  them. This is new for students used to dropping logic straight into
  `Form1_Load`.

---

## How to Open the Projects in Visual Studio

1. Open Visual Studio 2022 (any edition with the **.NET desktop
   development** workload installed).
2. **File → Open → Project/Solution…** and pick either
   `NonMVC_Calculator/NonMVC_Calculator.csproj` or
   `MVC_Calculator/MVC_Calculator.csproj`.
3. Press **F5** to build and run.

> Target framework is `net8.0-windows`. If you only have the .NET 6 or
> .NET 7 SDK installed, change `<TargetFramework>` in the `.csproj`
> file accordingly (`net6.0-windows` / `net7.0-windows`).

## How to Build/Run from the Command Line

```bash
# Non-MVC version
cd NonMVC_Calculator
dotnet build
dotnet run

# MVC version
cd ../MVC_Calculator
dotnet build
dotnet run
```

> Windows Forms apps can only be executed on **Windows**. `dotnet
> build` works on any OS, but `dotnet run` requires Windows because
> WinForms relies on Win32.
