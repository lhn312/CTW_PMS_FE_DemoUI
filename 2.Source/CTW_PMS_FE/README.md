# Warehouse Management System (WMS)

## Overview
A modern Blazor Server-based Warehouse Management System that handles material management, stock in/out operations with QR code scanning capabilities.

## Features
- **Authentication & Authorization**
  - JWT-based authentication
  - Protected routes
  - Role-based access control

- **Material Management**
  - CRUD operations for materials
  - QR code generation for materials
  - Material grouping
  - Unit of measure management
  - Stock level tracking (min/max)

- **Stock Operations**
  - Stock In management
  - Stock Out management
  - QR code scanning for materials
  - Document-based transactions
  - Real-time validation

## Technical Stack
- **Frontend Framework**: Blazor Server
- **UI Framework**: Bootstrap 5
- **API Communication**: Refit
- **Validation**: FluentValidation
- **Authentication**: JWT
- **QR Code**: BlazorBarcodeScanner.ZXing

## Project Structure
```
CTW_PMS_FE/
├── Components/               # Shared Blazor components
├── Models/                  # Data models and DTOs
├── Pages/                   # Blazor pages
├── Services/                # Business logic and API services
│   ├── Interfaces/         # Service interfaces
│   └── Implementations/    # Service implementations
├── Validators/             # FluentValidation validators
└── wwwroot/                # Static files
```

## Key Components

### Authentication
- `AuthStateProvider`: Manages authentication state
- `AuthService`: Handles login/logout operations
- `TokenInterceptor`: Adds JWT tokens to API requests

### Services
- `MaterialService`: Material CRUD operations
- `StockInService`: Stock in document management
- `StockOutService`: Stock out document management

### Validators
- `LoginModelValidator`: Login form validation
- `MaterialValidator`: Material form validation
- `StockInValidator`: Stock in document validation
- `StockOutValidator`: Stock out document validation

### API Integration
- `IApiEndpoint`: Unified API interface using Refit
- Centralized HTTP client configuration
- Automatic request/response handling

## Clean Code Practices
1. **SOLID Principles**
   - Single Responsibility Principle
   - Interface Segregation
   - Dependency Injection

2. **Code Organization**
   - Clear folder structure
   - Consistent naming conventions
   - Separation of concerns

3. **Validation**
   - Centralized validation rules
   - Real-time form validation
   - Business rule validation

4. **Error Handling**
   - Global error handling
   - User-friendly error messages
   - Proper exception management

5. **Security**
   - JWT authentication
   - Protected routes
   - Secure API communication

## Getting Started

### Prerequisites
- .NET 7.0 or later
- Visual Studio 2022 or later

### Configuration
1. Update `appsettings.json` with your API settings:
```json
{
  "ApiSettings": {
    "BaseUrl": "your-api-url",
    "TimeoutSeconds": 30,
    "EnableRetry": true,
    "MaxRetries": 3
  }
}
```

2. Install required NuGet packages:
```xml
<PackageReference Include="Refit" Version="6.x.x" />
<PackageReference Include="FluentValidation" Version="11.x.x" />
<PackageReference Include="BlazorBarcodeScanner.ZXing" Version="1.x.x" />
```

### Running the Application
1. Open the solution in Visual Studio
2. Restore NuGet packages
3. Build the solution
4. Run the application

## Best Practices
1. **API Calls**
   - Use Refit for type-safe API calls
   - Implement proper error handling
   - Use cancellation tokens for long-running operations

2. **Form Handling**
   - Use FluentValidation for validation
   - Implement real-time validation
   - Show clear error messages

3. **State Management**
   - Use cascading parameters when appropriate
   - Implement proper component lifecycle methods
   - Handle component state efficiently

4. **Performance**
   - Implement lazy loading where appropriate
   - Use async/await properly
   - Optimize component rendering

## Security Considerations
1. Always use HTTPS
2. Implement proper token management
3. Validate all user inputs
4. Implement proper CORS policies
5. Use secure password handling

## Future Improvements
1. Implement real-time notifications
2. Add reporting functionality
3. Implement batch operations
4. Add audit logging
5. Enhance QR code scanning capabilities 
