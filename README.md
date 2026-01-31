# Api Template

**Template general case of web api.**

## Table of Contents

- [Getting Started](#getting-started)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Using .NET in Visual Studio Code](#using-net-in-visual-studio-code)
- [Running in Development/Production](#running-in-developmentproduction)

## Getting Started

This project is built using .NET 8 and serves as a [short description of functionality]. Below are the steps to get started with the project.

## Prerequisites

Before you begin, ensure you have met the following requirements:

- **Operating System:** [Windows/Linux/macOS]
- **.NET SDK:** .NET 8 ([Download here](https://dotnet.microsoft.com/download))
- **IDE (optional):** Visual Studio, Visual Studio Code, or Rider

## Installation

1. Clone the repository:

   ```bash
   git clone https://gitlab.meta.com.br/meta/smart/dotnet/net-9/templates/api-template.git
   cd project-name
   ```

2. Restore the project dependencies:

   ```bash
   dotnet restore
   dotnet tool restore
   ```

3. Build the project:

   ```bash
   dotnet build
   ```

4. Run the application:

   ```bash
   dotnet run ./source/ApiTemplate.Api/ApiTemplate.Api.csproj
   ```

## Running

- Once the application is running, open your browser and navigate to `https://localhost:7123/scalar/v1` to explore and test the API endpoints.

## Using .NET in Visual Studio Code

1. **Install Visual Studio Code:**
   Download and install Visual Studio Code from [this link](https://code.visualstudio.com/).

2. **Install the C# Extension:**
   - Launch Visual Studio Code.
   - Click on the Extensions icon in the sidebar or press `Ctrl+Shift+X`.
   - Search for "C#" and install the extension provided by Microsoft.
   - Search for "C#" and install the extension provided by Microsoft.

3. **Open the Project:**
   - Open the folder containing the project using `File > Open Folder` or by running `code .` in the terminal within the project directory.

4. **Debugging:**
   - Set breakpoints in the `.cs` files.
   - Press `F5` to start debugging.
   - Use the debug toolbar to step through code.

## Testing

1. **Unit Testing**

- Add test methods decorated with `[Fact]` for individual test cases.
- Use `[Theory]` with `[InlineData]` for parameterized tests.

  Example:

  ```csharp
  using Xunit;

  public class ExampleTests
  {
      [Fact]
      public void Test1()
      {
         Assert.Equal(4, 2 + 2);
      }

      [Theory]
      [InlineData(2, 2, 4)]
      [InlineData(3, 3, 6)]
      public void TestAddition(int a, int b, int expected)
      {
         Assert.Equal(expected, a + b);
      }
  }
  ```

- **Run Tests:** Use the following command to execute xUnit tests:

  ```bash
  dotnet test
  ```

- **Viewing Results:** Test results will be displayed in the terminal. You can also integrate with CI/CD pipelines to generate detailed reports.

## Running in Development/Production

1. **Development Environment:**
   - Ensure you have the correct settings in `appsettings.Development.json`.
   - Run the application using:

     ```bash
     dotnet run --environment Development
     ```

2. **Production Environment:**
   - Configure `appsettings.Production.json` with the required production settings.
   - Publish the project and deploy it using:

     ```bash
     dotnet publish -c Release
     ```
