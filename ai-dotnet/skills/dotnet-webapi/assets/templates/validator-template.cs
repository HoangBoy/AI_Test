using FluentValidation;
using {{Namespace}}.Application.DTOs.Requests;

namespace {{Namespace}}.Application.Validators;

/// <summary>
/// Validator cho Create{{EntityName}}Request
/// Sử dụng FluentValidation với message tiếng Việt
/// </summary>
public class Create{{EntityName}}RequestValidator : AbstractValidator<Create{{EntityName}}Request>
{
    public Create{{EntityName}}RequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên là bắt buộc")
            .MaximumLength(200).WithMessage("Tên không được vượt quá {MaxLength} ký tự")
            .Matches(@"^[a-zA-ZÀ-ỹ0-9\s\-_]+$")
            .WithMessage("Tên chỉ được chứa chữ cái, số, khoảng trắng, dấu gạch ngang và gạch dưới");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Mô tả không được vượt quá {MaxLength} ký tự")
            .When(x => !string.IsNullOrEmpty(x.Description));

        // TODO: Thêm các validation rules cần thiết
    }
}

/// <summary>
/// Validator cho Update{{EntityName}}Request
/// </summary>
public class Update{{EntityName}}RequestValidator : AbstractValidator<Update{{EntityName}}Request>
{
    public Update{{EntityName}}RequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên là bắt buộc")
            .MaximumLength(200).WithMessage("Tên không được vượt quá {MaxLength} ký tự")
            .Matches(@"^[a-zA-ZÀ-ỹ0-9\s\-_]+$")
            .WithMessage("Tên chỉ được chứa chữ cái, số, khoảng trắng, dấu gạch ngang và gạch dưới");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Mô tả không được vượt quá {MaxLength} ký tự")
            .When(x => !string.IsNullOrEmpty(x.Description));

        // TODO: Thêm các validation rules cần thiết
    }
}

// ============================================================
// ValidationFilter (đặt trong Api/Filters/)
// ============================================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using FluentValidation;

namespace {{Namespace}}.Api.Filters;

/// <summary>
/// Action Filter tự động validate request bằng FluentValidation
/// </summary>
public class ValidationFilter : IAsyncActionFilter
{
    private readonly IServiceProvider _serviceProvider;

    public ValidationFilter(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument is null) continue;

            var argumentType = argument.GetType();
            var validatorType = typeof(IValidator<>).MakeGenericType(argumentType);
            var validator = _serviceProvider.GetService(validatorType) as IValidator;

            if (validator is null) continue;

            var validationContext = new ValidationContext<object>(argument);
            var validationResult = await validator.ValidateAsync(validationContext);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    );

                context.Result = new BadRequestObjectResult(
                    new ValidationProblemDetails(errors)
                    {
                        Title = "Lỗi xác thực dữ liệu",
                        Status = StatusCodes.Status400BadRequest,
                        Instance = context.HttpContext.Request.Path
                    });

                return;
            }
        }

        await next();
    }
}
