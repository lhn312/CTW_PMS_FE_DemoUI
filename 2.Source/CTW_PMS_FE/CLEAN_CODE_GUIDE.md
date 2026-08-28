# Clean Code Guide - WMS Project

## Code Style Guidelines

### 1. Naming Conventions
```csharp
// Classes - PascalCase
public class MaterialService { }

// Interfaces - I prefix + PascalCase
public interface IMaterialService { }

// Methods - PascalCase
public async Task<Material> GetByIdAsync(int id) { }

// Variables - camelCase
private readonly IApiEndpoint _api;

// Constants - UPPER_CASE
private const string TOKEN_KEY = "auth_token";

// Properties - PascalCase
public string DocumentNo { get; set; }
```

### 2. File Organization
```csharp
// Order of elements in a class
public class ExampleClass
{
    // 1. Constants
    private const string SOME_CONSTANT = "value";

    // 2. Fields
    private readonly IService _service;

    // 3. Properties
    public string Property { get; set; }

    // 4. Constructor
    public ExampleClass(IService service)
    {
        _service = service;
    }

    // 5. Public methods
    public async Task DoSomethingAsync() { }

    // 6. Private methods
    private void HelperMethod() { }
}
```

### 3. SOLID Principles Examples

#### Single Responsibility
```csharp
// Good - Each service has a single responsibility
public class MaterialService : IMaterialService { }
public class StockInService : IStockInService { }

// Bad - Don't mix responsibilities
public class MaterialAndStockService { } // Avoid this
```

#### Interface Segregation
```csharp
// Good - Specific interfaces
public interface IMaterialService
{
    Task<List<Material>> GetAllAsync();
    Task<Material> GetByIdAsync(int id);
}

// Bad - Don't create large interfaces
public interface IEverythingService { } // Avoid this
```

### 4. Validation Best Practices
```csharp
public class MaterialValidator : AbstractValidator<Material>
{
    public MaterialValidator()
    {
        // Group related validations
        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(50);

        // Use descriptive error messages
        RuleFor(x => x.MinimumStock)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Minimum stock must be 0 or greater");
    }
}
```

### 5. Error Handling
```csharp
public async Task<ActionResult> HandleOperation()
{
    try
    {
        // Operation logic
    }
    catch (ValidationException ex)
    {
        // Handle validation errors
        return HandleValidationError(ex);
    }
    catch (Exception ex)
    {
        // Log unexpected errors
        _logger.LogError(ex, "An unexpected error occurred");
        return HandleUnexpectedError();
    }
}
```

### 6. Async/Await Best Practices
```csharp
// Good - Proper async naming and implementation
public async Task<Material> GetByIdAsync(int id)
{
    return await _api.GetMaterialByIdAsync(id);
}

// Bad - Avoid async void
public async void SomeEventHandler() { } // Only use for event handlers
```

### 7. Dependency Injection
```csharp
// Good - Constructor injection
public class MaterialService
{
    private readonly IApiEndpoint _api;

    public MaterialService(IApiEndpoint api)
    {
        _api = api ?? throw new ArgumentNullException(nameof(api));
    }
}
```

### 8. Component Design
```razor
@* Good - Clear component structure *@
<EditForm Model="@model" OnValidSubmit="HandleSubmit">
    <FluentValidationValidator />
    <ValidationSummary />
    
    @* Group related fields *@
    <div class="form-group">
        <InputText @bind-Value="model.Property" />
        <ValidationMessage For="@(() => model.Property)" />
    </div>
</EditForm>
```

### 9. Comments and Documentation
```csharp
/// <summary>
/// Retrieves a material by its unique identifier.
/// </summary>
/// <param name="id">The material ID.</param>
/// <returns>The material if found, null otherwise.</returns>
public async Task<Material> GetByIdAsync(int id)
{
    // Only comment complex business logic
    var material = await _api.GetMaterialByIdAsync(id);
    return material;
}
```

### 10. Testing Guidelines
```csharp
public class MaterialServiceTests
{
    // Arrange - Act - Assert pattern
    [Fact]
    public async Task GetById_ExistingMaterial_ReturnsCorrectMaterial()
    {
        // Arrange
        var service = CreateService();
        
        // Act
        var result = await service.GetByIdAsync(1);
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
    }
}
```

## Code Review Checklist

### General
- [ ] Code follows naming conventions
- [ ] Methods are small and focused
- [ ] No duplicate code
- [ ] Proper error handling implemented
- [ ] Async/await used correctly

### Security
- [ ] Input validation implemented
- [ ] Authentication/authorization checked
- [ ] Sensitive data protected
- [ ] HTTPS enforced
- [ ] Proper token handling

### Performance
- [ ] Efficient database queries
- [ ] Proper use of async/await
- [ ] Resources properly disposed
- [ ] Caching implemented where appropriate
- [ ] No unnecessary object creation

### Testing
- [ ] Unit tests written
- [ ] Edge cases covered
- [ ] Mocks used appropriately
- [ ] Tests are readable
- [ ] Tests are maintainable 