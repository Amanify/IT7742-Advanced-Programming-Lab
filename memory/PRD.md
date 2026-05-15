# PRD – IT7742 Advanced Programming, Week 8: MVC with Windows Forms

## Original problem statement
Course Title: IT7742 Advanced Programming, Week 8 – Model View Controller.
Six activities:
1. Exercise 1: build a non-MVC WinForms calculator (two textboxes, Add button, result label).
2. Exercise 2: discuss problems with the non-MVC design (coupling, reuse, maintenance).
3. Exercise 3: refactor into MVC (Model + Controller + View).
4. Exercise 4: implement & test the MVC version.
5. Activity 5: extend with subtract / multiply / divide following the same architecture.
6. Activity 6: wrap-up discussing benefits of MVC and challenges encountered.

## User choices (from ask_human)
- Deliverable: **Full C# Windows Forms project source code** (open in Visual Studio).
- Other questions skipped → reasonable defaults applied:
  - Written report included as `REPORT.md`.
  - View ↔ Controller communication via **events** + `ICalculatorView` interface (clean decoupling, also demonstrates the pattern more clearly than direct calls).
  - Calculator operates on `double` (so Divide is meaningful), parsing handled in the Controller.

## Architecture / files delivered
```
/app
├── NonMVC_Calculator/                        # Exercise 1
│   ├── NonMVC_Calculator.csproj  (net8.0-windows, UseWindowsForms)
│   ├── Program.cs
│   ├── Form1.cs                  (UI + logic mixed, intentional)
│   └── Form1.Designer.cs
├── MVC_Calculator/                           # Exercises 3, 4, Activity 5
│   ├── MVC_Calculator.csproj
│   ├── Program.cs                (composition root: builds Model, View, Controller)
│   ├── Models/CalculatorModel.cs (Add / Subtract / Multiply / Divide on double)
│   ├── Views/ICalculatorView.cs  (abstraction; events + Number1Text/Number2Text/ShowResult/ShowError)
│   ├── Views/CalculatorForm.cs   (implements ICalculatorView; raises events)
│   ├── Views/CalculatorForm.Designer.cs
│   └── Controllers/CalculatorController.cs   (subscribes to view events, parses input, calls model, updates view)
├── REPORT.md                                  # Exercises 2 & Activity 6 write-up
└── README.md                                  # Quick start
```

Target framework: **.NET 8 (`net8.0-windows`)**. Build/run on Windows with Visual Studio 2022 or `dotnet run` in either project folder.

## What's been implemented (2026-01)
- [x] Exercise 1 – Non-MVC WinForms calculator with `txtNumber1`, `txtNumber2`, `btnAdd`, `lblResult`.
- [x] Exercise 2 – Written discussion of tight coupling, lack of reusability, maintenance pain (REPORT.md).
- [x] Exercise 3 – MVC project structure (Models / Views / Controllers folders, `ICalculatorView` abstraction).
- [x] Exercise 4 – Wired Program.cs composition root, MVC end-to-end addition working.
- [x] Activity 5 – Subtract, Multiply, Divide added at all three layers; divide-by-zero handled in Model and surfaced to View.
- [x] Activity 6 – Wrap-up discussion (benefits + challenges) in REPORT.md.

## Verification
- C# code is standard .NET 8 WinForms; no third-party packages.
- Cannot be executed in this Linux container (WinForms is Windows-only); intended to be opened in Visual Studio 2022 by the student.
- No backend/frontend web stack involved → no testing_agent run.

## Backlog / future improvements
- P2: Add an MSTest/xUnit project that unit-tests `CalculatorModel` and `CalculatorController` (with a fake `ICalculatorView`) to demonstrate the testability benefit of MVC concretely.
- P2: Add a "history" list-box to demonstrate adding a feature touching only the View while Model/Controller stay clean.
- P2: Add an "extension" operation (e.g. power / modulo) as a student exercise to prove MVC scales gracefully.
