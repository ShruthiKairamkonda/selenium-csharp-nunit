# Selenium C# NUnit Framework Demo
Selenium WebDriver + C# + NUnit framework with Page Object Model, by Shruthi Kairamkonda. Clean-room, public demo targets only.
## Design
- Page Objects with explicit waits (WebDriverWait, no Thread.Sleep)
- NUnit categories (Smoke/Regression), parallelizable fixtures
- Screenshot on failure, headless Chrome for CI (Azure DevOps / GitHub Actions)
Run: dotnet test
