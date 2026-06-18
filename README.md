# FinCalc

## A High-Performance Client-Side Blazor WebAssembly Financial Calculator Suite

FinCalc is a specialized financial calculator application built for university course CSCB532. It solves a common problem. Many online loan calculators hide real costs. They obfuscate complex Bulgarian banking fees, promotional interest periods, grace periods, and real APR calculations. FinCalc calculates everything in the user's browser. It uses Blazor WebAssembly. This means zero server load and complete privacy. Calculations run on the client side.

Potential employers can inspect this codebase to see clean software engineering practices. We separated presentation pages from math engines. We wrote extensive xUnit tests. We used numerical methods for real financial indicators.

![FinCalc Demo](path/to/demo.png)

## Core Features

- **Credit Calculator**: Computes monthly payments, total amount repaid, and annual percentage rate (APR/ГПР) for both annuity (equal) and reducing payments. Supports grace periods and promotional interest periods. Custom initial, yearly, or monthly fees can be specified as absolute values or percentages.
- **Leasing Calculator**: Computes leasing APR and total amount paid with processing fees. It uses stock price with VAT and monthly payments.
- **Refinance Calculator**: Helps users decide if refinancing is worth the fees. Computes savings, break-even period, and lifetime net benefits.

## Technical Architecture

The architecture is simple and clean. The frontend uses Blazor WebAssembly components. Business math lives in separate service classes under `./Financial_Calculator_CSCB532/Classes/`.

- **Internal Rate of Return (IRR) with Newton-Raphson**: To calculate the exact APR (ГПР) in [CreditCalculatorEngineService.cs](./Financial_Calculator_CSCB532/Classes/CreditCalculatorEngineService.cs), the engine builds a net cash flow array. The first element is the loan amount. The rest are negative repayments. We find the root of the Net Present Value (NPV) function. The code runs the Newton-Raphson method with 100 maximum iterations.
- **Leasing APR via Binary Search**: In [LeasingCalculatorService.cs](./Financial_Calculator_CSCB532/Classes/LeasingCalculatorService.cs), leasing APR is solved using binary search. It finds the interest rate that discounts future monthly payments back to the stock price.
- **Tailwind-like Custom Styling**: Styled using Bootstrap 5.3.8 and custom Sass stylesheets compiled from [styles.scss](./Financial_Calculator_CSCB532/wwwroot/scss/styles.scss).

## Getting Started (For Users)

If you want to run the application locally, you need the .NET 10 SDK.

1. Open your terminal.
2. Run the application:
   ```bash
   dotnet run --project ./Financial_Calculator_CSCB532/Financial_Calculator_CSCB532.csproj
   ```
3. Open `http://localhost:5000` or the URI printed in your terminal.

## Installation & Setup (For Contributors)

To set up the development environment, clone this repository and follow these steps.

### Prerequisites
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js](https://nodejs.org/) (for compiling Sass styles)

### Setup Steps
1. Clone the repository:
   ```bash
   git clone https://github.com/your-username/Financial_Calculator_CSCB532.git
   cd Financial_Calculator_CSCB532
   ```
2. Restore .NET dependencies:
   ```bash
   dotnet restore
   ```
3. Install Node.js packages for Sass compiler:
   ```bash
   cd Financial_Calculator_CSCB532
   npm install
   cd ..
   ```
4. Build the Sass files:
   ```bash
   cd Financial_Calculator_CSCB532
   npm run build:sass
   cd ..
   ```

## Running Tests

We wrote extensive unit tests to cover math logic, boundary inputs, and validation rules. The tests use xUnit.
To run the tests:
```bash
dotnet test ./Financial_Calculator_CSCB532_Test/Financial_Calculator_CSCB532_Test.csproj
```
Key test suites:
- [LeasingUnitTests.cs](./Financial_Calculator_CSCB532_Test/LeasingUnitTests.cs): Assures binary search and fee calculations work correctly.
- [CreditCalculatorEngineServiceTests.cs](./Financial_Calculator_CSCB532_Test/CreditCalculatorEngineServiceTests.cs): Validates annuity and reducing payments calculations under different fee structures.
- [RefinanceCalculatorServiceTests.cs](./Financial_Calculator_CSCB532_Test/RefinanceCalculatorServiceTests.cs): Verifies refinance savings and break-even month predictions.

## Git Contributors

This project was built as a collaborative effort. The following people are the main contributors to this project: 

- **Alexander Pavlov**
- **Angelina Ivanova**
- **Yuksel Karaimin**

## Known Issues

- **Newton-Raphson Convergence**: In very rare cases with anomalous cash flows (e.g. extremely high upfront fees exceeding the loan value), the derivative in `NPVDerivative` can approach zero. The algorithm stops to prevent division by zero.
- **Sass Dependency**: If you run `dotnet run` without compiling Sass, the app UI might load without custom styling. Always run `npm run build:sass` first.
