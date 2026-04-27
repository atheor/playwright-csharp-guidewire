# Playwright C# Guidewire — Framework Documentation

This documentation covers the architecture, design decisions, configuration, and extension patterns for the `playwright-csharp-guidewire` test automation framework.

---

## Contents

### Fundamentals
| Document | Description |
|---|---|
| [Architecture](architecture.md) | Layer diagram, dependency graph, data flow end-to-end |
| [Getting Started](getting-started.md) | Prerequisites, installation, running tests |
| [Configuration](configuration.md) | appsettings, environment variables, multi-environment |

### Layers
| Document | Description |
|---|---|
| [Infrastructure Layer](layers/infrastructure.md) | Domain models, builders, mothers, helpers |
| [Pages Layer](layers/pages.md) | BasePage, BaseStepPage, wizard steps, components |
| [Services Layer](layers/services.md) | D365 SOAP service, interface contract |
| [Workflows Layer](layers/workflows.md) | WorkflowFactory, ClaimWorkflow, PolicyWorkflow |
| [Tests Layer](layers/tests.md) | AppFixture, BaseTest, test categories |

### Design Patterns
| Document | Description |
|---|---|
| [Page Object Model](patterns/page-object-model.md) | How POM is applied across the framework |
| [Step Page Pattern](patterns/step-page-pattern.md) | Chained wizard steps for Guidewire form flows |
| [Builder Pattern](patterns/builder-pattern.md) | Fluent test data construction |
| [Object Mother](patterns/object-mother.md) | Named canonical data presets |
| [Dependency Injection](patterns/dependency-injection.md) | AppFixture, DI container, service lifetimes |

### Extending the Framework
| Document | Description |
|---|---|
| [Adding a Page Object](extending/adding-a-page.md) | How to add a new Guidewire screen |
| [Adding a Workflow](extending/adding-a-workflow.md) | How to add a new workflow |
| [Adding a Test](extending/adding-a-test.md) | How to add tests following framework conventions |
| [Adding a SOAP Operation](extending/adding-soap-operation.md) | How to extend the D365 service layer |

---

## Quick Overview

```
playwright-csharp-guidewire.sln
│
├── src/PlaywrightGuidewire.Infrastructure   ← Domain models, test data, helpers
├── src/PlaywrightGuidewire.Pages            ← UI page objects and step pages
├── src/PlaywrightGuidewire.Services         ← D365 SOAP client
├── src/PlaywrightGuidewire.Workflows        ← Scenario orchestration
└── src/PlaywrightGuidewire.Tests            ← NUnit test classes
```

The framework targets **Guidewire ClaimCenter** and its **Microsoft D365 integration** over SOAP. Tests are written as declarative, high-level assertions — all UI navigation and API calls are hidden behind workflows and page objects.

---

## Technology Stack

| Technology | Version | Role |
|---|---|---|
| .NET | 8.0 | Runtime |
| Playwright for .NET | 1.44 | Browser automation |
| NUnit | 4.1 | Test framework |
| Microsoft.Playwright.NUnit | 1.44 | Playwright/NUnit integration |
| Microsoft.Extensions.DependencyInjection | 8.0 | DI container |
| System.ServiceModel.Http | 6.2 | SOAP client foundation |
