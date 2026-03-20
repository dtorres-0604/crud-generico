using CrudGenerico.Api.Application.Common;
using CrudGenerico.Api.Application.Mapping;
using CrudGenerico.Api.Domain.Entities;
using CrudGenerico.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CrudGenerico.Api.Application.Services;

public class GenericCrudService(AppDbContext dbContext, IObjectMapper mapper) : IGenericCrudService
{
    public async Task<OperationResult<IEnumerable<TDto>>> GetAllAsync<TDto, TEntity>()
        where TDto : new()
        where TEntity : BaseEntity
    {
        var entities = await dbContext.Set<TEntity>()
            .AsNoTracking()
            .Where(x => x.Activo)
            .ToListAsync();

        var mapped = entities.Select(entity => mapper.Map<TDto>(entity));
        return OperationResult<IEnumerable<TDto>>.Success(mapped);
    }

    public async Task<OperationResult<TDto>> GetByIdAsync<TDto, TEntity>(int id)
        where TDto : new()
        where TEntity : BaseEntity
    {
        var entity = await dbContext.Set<TEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.Activo);

        if (entity is null)
        {
            return OperationResult<TDto>.Failure("Registro no encontrado.", "NOT_FOUND");
        }

        return OperationResult<TDto>.Success(mapper.Map<TDto>(entity));
    }

    public async Task<OperationResult<TReadDto>> AddAsync<TCreateDto, TReadDto, TEntity>(TCreateDto dto)
        where TReadDto : new()
        where TEntity : BaseEntity, new()
    {
        var entity = mapper.Map<TEntity>(dto!);
        await dbContext.Set<TEntity>().AddAsync(entity);
        await dbContext.SaveChangesAsync();

        var readDto = mapper.Map<TReadDto>(entity);
        return OperationResult<TReadDto>.Success(readDto, "Registro creado.");
    }

    public async Task<OperationResult> UpdateAsync<TUpdateDto, TEntity>(int id, TUpdateDto dto)
        where TEntity : BaseEntity
    {
        var set = dbContext.Set<TEntity>();
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id && x.Activo);

        if (entity is null)
        {
            return OperationResult.Failure("Registro no encontrado.", "NOT_FOUND");
        }

        var entry = dbContext.Entry(entity);
        ApplyConcurrencyToken(dto, entry);

        mapper.ApplyNonNull(dto!, entity);

        try
        {
            await dbContext.SaveChangesAsync();
            return OperationResult.Success("Registro actualizado.");
        }
        catch (DbUpdateConcurrencyException)
        {
            return OperationResult.Failure(
                "Concurrencia detectada. El registro fue modificado por otro proceso.",
                "CONCURRENCY_CONFLICT");
        }
    }

    public async Task<OperationResult> DeleteAsync<TEntity>(int id, byte[]? rowVersion = null)
        where TEntity : BaseEntity
    {
        var set = dbContext.Set<TEntity>();
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);

        if (entity is null)
        {
            return OperationResult.Failure("Registro no encontrado.", "NOT_FOUND");
        }

        if (!entity.Activo)
        {
            return OperationResult.Success("Registro ya estaba desactivado.");
        }

        if (rowVersion is not null && rowVersion.Length > 0)
        {
            dbContext.Entry(entity).Property(nameof(BaseEntity.RowVersion)).OriginalValue = rowVersion;
        }

        entity.Activo = false;

        try
        {
            await dbContext.SaveChangesAsync();
            return OperationResult.Success("Registro desactivado.");
        }
        catch (DbUpdateConcurrencyException)
        {
            return OperationResult.Failure(
                "Concurrencia detectada. El registro fue modificado por otro proceso.",
                "CONCURRENCY_CONFLICT");
        }
    }

    private static void ApplyConcurrencyToken<TUpdateDto>(TUpdateDto dto, Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry)
    {
        var tokenProperty = dto?.GetType().GetProperty("RowVersion");
        if (tokenProperty?.GetValue(dto) is byte[] token && token.Length > 0)
        {
            entry.Property(nameof(BaseEntity.RowVersion)).OriginalValue = token;
        }
    }
}
