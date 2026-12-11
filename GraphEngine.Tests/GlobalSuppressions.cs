// MIT License, Copyright 2020 Samu Lang

[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "This is test method namig convention.")]
[assembly: SuppressMessage("Design", "CA1062:Validate arguments of public methods", Justification = "Arguments are for data-driven tests.")]

// TODO: Remove when MSTest ships the CA1515 suppressor for test classes (MSTEST0091, microsoft/testfx#12538).
[assembly: SuppressMessage("Maintainability", "CA1515:Consider making public types internal", Justification = "MSTest discovers only public test classes.")]
