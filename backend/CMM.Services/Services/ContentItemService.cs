using AutoMapper;
using CMM.Data;
using CMM.Data.Entities;
using CMM.Domain.Models.Requests;
using CMM.Domain.Models.Responses;
using Microsoft.EntityFrameworkCore;

namespace CMM.Domain.Services;

public class ContentItemService : IContentItemService
{
    private readonly DataContext _db;
    private readonly IMapper mapper;

    public ContentItemService(DataContext db, IMapper mapper)
    {
        _db = db;
        this.mapper = mapper;
    }

    public async Task<IReadOnlyList<ContentItemResponse>> GetAllAsync(string? language, string? status)
    {
        var query = _db.ContentItems.AsQueryable();

        if (!string.IsNullOrWhiteSpace(language))
        {
            query = query.Where(c => c.Language == language);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(c => c.Status == status);
        }

        var items = await query
            .OrderByDescending(c => c.PublishedAt)
            .ThenBy(c => c.Title)
            .ToListAsync();

        return items.Select(mapper.Map<ContentItemResponse>).ToList();
    }

    public async Task<ContentItemResponse?> GetByIdAsync(Guid id)
    {
        var item = await _db.ContentItems.FindAsync(id);
        return item is null ? null : mapper.Map<ContentItemResponse>(item);
    }

    public async Task<ContentItemResponse> CreateAsync(CreateContentItemRequest request)
    {
        var entity = new ContentItem
        {
            Id = Guid.NewGuid(),
            ExternalId = request.ExternalId,
            Title = request.Title,
            Language = request.Language,
            Status = string.IsNullOrWhiteSpace(request.Status) ? "draft" : request.Status,
            Tags = request.Tags ?? new List<string>(),
            PublishedAt = request.PublishedAt,
            Body = request.Body
        };

        _db.ContentItems.Add(entity);
        await _db.SaveChangesAsync();

        return mapper.Map<ContentItemResponse>(entity);
    }

    public async Task<ContentItemResponse?> UpdateAsync(Guid id, UpdateContentItemRequest request)
    {
        var entity = await _db.ContentItems.FindAsync(id);
        if (entity is null)
        {
            return null;
        }

        //entity.ExternalId = request.ExternalId;
        //entity.Title = request.Title;
        //entity.Language = request.Language;
        //entity.Status = request.Status;
        //entity.Tags = request.Tags ?? new List<string>();
        //entity.PublishedAt = request.PublishedAt;
        //entity.Body = request.Body;

        mapper.Map(request, entity);

        await _db.SaveChangesAsync();
        return mapper.Map<ContentItemResponse>(entity);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _db.ContentItems.FindAsync(id);
        if (entity is null)
        {
            return false;
        }

        _db.ContentItems.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }
}