using AutoMapper;
using Microsoft.Extensions.Logging;
using {{Namespace}}.Application.DTOs.Requests;
using {{Namespace}}.Application.DTOs.Responses;
using {{Namespace}}.Application.Interfaces;
using {{Namespace}}.Domain.Entities;
using {{Namespace}}.Domain.Exceptions;
using {{Namespace}}.Domain.Interfaces;

namespace {{Namespace}}.Application.Services;

/// <summary>
/// Service xử lý logic nghiệp vụ cho {{EntityName}}
/// </summary>
public class {{EntityName}}Service : I{{EntityName}}Service
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly I{{EntityName}}Repository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<{{EntityName}}Service> _logger;

    public {{EntityName}}Service(
        IUnitOfWork unitOfWork,
        I{{EntityName}}Repository repository,
        IMapper mapper,
        ILogger<{{EntityName}}Service> logger)
    {
        _unitOfWork = unitOfWork;
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task<PagedResponse<{{EntityName}}Response>> GetAllAsync(
        int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await _repository.GetPagedAsync(page, pageSize, cancellationToken);
        var responses = _mapper.Map<List<{{EntityName}}Response>>(items);

        return new PagedResponse<{{EntityName}}Response>
        {
            Items = responses,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    /// <inheritdoc/>
    public async Task<{{EntityName}}Response> GetByIdAsync(
        Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof({{EntityName}}), id);

        return _mapper.Map<{{EntityName}}Response>(entity);
    }

    /// <inheritdoc/>
    public async Task<{{EntityName}}Response> CreateAsync(
        Create{{EntityName}}Request request, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<{{EntityName}}>(request);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Đã tạo {{EntityName}} mới với ID: {Id}", entity.Id);
        return _mapper.Map<{{EntityName}}Response>(entity);
    }

    /// <inheritdoc/>
    public async Task<{{EntityName}}Response> UpdateAsync(
        Guid id, Update{{EntityName}}Request request, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof({{EntityName}}), id);

        _mapper.Map(request, entity);
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Đã cập nhật {{EntityName}} ID: {Id}", id);
        return _mapper.Map<{{EntityName}}Response>(entity);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(
        Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof({{EntityName}}), id);

        _repository.Delete(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Đã xóa {{EntityName}} ID: {Id}", id);
    }
}
