# Service Layer Convention

## Interface Definition

```csharp
namespace MyApp.Application.Interfaces;

public interface IUserService
{
    Task<PagedResponse<UserResponse>> GetAllAsync(
        GetUsersRequest request,
        CancellationToken cancellationToken = default);
    Task<UserResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
    Task<UserResponse> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
```

## Service Implementation

```csharp
namespace MyApp.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<UserService> _logger;

    public UserService(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<UserResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Lấy thông tin người dùng {UserId}", id);

        var user = await _userRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(User), id);

        return _mapper.Map<UserResponse>(user);
    }

    public async Task<UserResponse> CreateAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Tạo người dùng mới với email {Email}", request.Email);

        // Business validation
        var existingUser = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (existingUser is not null)
        {
            throw new ConflictException($"Email '{request.Email}' đã được sử dụng.");
        }

        var user = _mapper.Map<User>(request);
        _userRepository.Add(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Đã tạo người dùng {UserId}", user.Id);
        return _mapper.Map<UserResponse>(user);
    }

    public async Task<UserResponse> UpdateAsync(
        Guid id,
        UpdateUserRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Cập nhật người dùng {UserId}", id);

        var user = await _userRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(User), id);

        _mapper.Map(request, user);
        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<UserResponse>(user);
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Xóa người dùng {UserId}", id);

        var user = await _userRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(User), id);

        // Soft delete
        user.IsDeleted = true;
        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
```

## Quy tắc Service Layer

1. **Tất cả business logic** PHẢI nằm trong Service layer
2. **LUÔN dùng Interface** cho Service (DI friendly)
3. **LUÔN dùng async/await** với CancellationToken
4. **LUÔN dùng AutoMapper** để chuyển đổi Entity ↔ DTO
5. **Throw domain exceptions** khi validation thất bại
6. **KHÔNG trả về Entity** - luôn map sang Response DTO
7. **Dùng UnitOfWork** để quản lý transaction
8. **Inject dependencies** qua constructor
