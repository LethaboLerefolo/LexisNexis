using CMM.Domain.Models.Requests;
using CMM.Domain.Models.Responses;

namespace CMM.Domain.Services;

public interface IContentItemService
{
    Task<IReadOnlyList<ContentItemResponse>> GetAllAsync(string? language, string? status);
    Task<ContentItemResponse?> GetByIdAsync(Guid id);
    Task<ContentItemResponse> CreateAsync(CreateContentItemRequest request);
    Task<ContentItemResponse?> UpdateAsync(Guid id, UpdateContentItemRequest request);
    Task<bool> DeleteAsync(Guid id);
}