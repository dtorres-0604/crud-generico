using CrudGenerico.Api.Application.Common;
using CrudGenerico.Api.Domain.Entities;

namespace CrudGenerico.Api.Application.Services;

public interface IGenericCrudService
{
    Task<OperationResult<IEnumerable<TDto>>> GetAllAsync<TDto, TEntity>()
        where TDto : new()
        where TEntity : BaseEntity;

    Task<OperationResult<TDto>> GetByIdAsync<TDto, TEntity>(int id)
        where TDto : new()
        where TEntity : BaseEntity;

    Task<OperationResult<TReadDto>> AddAsync<TCreateDto, TReadDto, TEntity>(TCreateDto dto)
        where TReadDto : new()
        where TEntity : BaseEntity, new();

    Task<OperationResult> UpdateAsync<TUpdateDto, TEntity>(int id, TUpdateDto dto)
        where TEntity : BaseEntity;

    Task<OperationResult> DeleteAsync<TEntity>(int id, byte[]? rowVersion = null)
        where TEntity : BaseEntity;
}
