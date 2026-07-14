using AutoMapper;
using CMM.Data;
using CMM.Data.Entities;
using CMM.Domain.Models.Requests;
using CMM.Domain.Models.Responses;
using CMM.Domain.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace CMM.Domain.Tests.Services
{
    public class ContentItemServiceTests : IDisposable
    {
        private readonly DataContext _db;
        private readonly IMapper _mapper;
        private readonly ContentItemService _sut;

        public ContentItemServiceTests()
        {
            var options = new DbContextOptionsBuilder<DataContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _db = new DataContext(options);

            // If you already have a real AutoMapper Profile class, swap it in here
            // (cfg.AddProfile<ContentItemProfile>()) so mapping config bugs get caught too.
            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<ContentItem, ContentItemResponse>();
                cfg.CreateMap<UpdateContentItemRequest, ContentItem>();
            }, NullLoggerFactory.Instance);
            _mapper = mapperConfig.CreateMapper();

            _sut = new ContentItemService(_db, _mapper);
        }

        public void Dispose()
        {
            _db.Database.EnsureDeleted();
            _db.Dispose();
        }

        private static ContentItem BuildItem(
            string externalId = "ext-1",
            string title = "Title",
            string language = "en",
            string status = "draft",
            List<string>? tags = null,
            DateTime? publishedAt = null,
            string body = "Body")
        {
            return new ContentItem
            {
                Id = Guid.NewGuid(),
                ExternalId = externalId,
                Title = title,
                Language = language,
                Status = status,
                Tags = tags ?? new List<string>(),
                PublishedAt = publishedAt,
                Body = body
            };
        }

        // ---------- GetAllAsync ----------

        [Fact]
        public async Task GetAllAsync_ReturnsAllItems_WhenNoFiltersProvided()
        {
            _db.ContentItems.AddRange(BuildItem(externalId: "a"), BuildItem(externalId: "b"));
            await _db.SaveChangesAsync();

            var result = await _sut.GetAllAsync(null, null);

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetAllAsync_FiltersByLanguage()
        {
            _db.ContentItems.AddRange(
                BuildItem(externalId: "en-item", language: "en"),
                BuildItem(externalId: "fr-item", language: "fr"));
            await _db.SaveChangesAsync();

            var result = await _sut.GetAllAsync("fr", null);

            var item = Assert.Single(result);
            Assert.Equal("fr-item", item.ExternalId);
        }

        [Fact]
        public async Task GetAllAsync_FiltersByStatus()
        {
            _db.ContentItems.AddRange(
                BuildItem(externalId: "draft-item", status: "draft"),
                BuildItem(externalId: "published-item", status: "published"));
            await _db.SaveChangesAsync();

            var result = await _sut.GetAllAsync(null, "published");

            var item = Assert.Single(result);
            Assert.Equal("published-item", item.ExternalId);
        }

        [Fact]
        public async Task GetAllAsync_FiltersByLanguageAndStatus_Combined()
        {
            _db.ContentItems.AddRange(
                BuildItem(externalId: "match", language: "en", status: "published"),
                BuildItem(externalId: "wrong-lang", language: "fr", status: "published"),
                BuildItem(externalId: "wrong-status", language: "en", status: "draft"));
            await _db.SaveChangesAsync();

            var result = await _sut.GetAllAsync("en", "published");

            var item = Assert.Single(result);
            Assert.Equal("match", item.ExternalId);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public async Task GetAllAsync_IgnoresWhitespaceOrEmptyFilters(string? filter)
        {
            _db.ContentItems.AddRange(
                BuildItem(externalId: "a", language: "en"),
                BuildItem(externalId: "b", language: "fr"));
            await _db.SaveChangesAsync();

            var result = await _sut.GetAllAsync(filter, filter);

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetAllAsync_OrdersByPublishedAtDescending_ThenByTitle()
        {
            var now = DateTime.UtcNow;
            _db.ContentItems.AddRange(
                BuildItem(externalId: "1", title: "Zebra", publishedAt: now.AddDays(-1)),
                BuildItem(externalId: "2", title: "Beta", publishedAt: now),
                BuildItem(externalId: "3", title: "Alpha", publishedAt: now));
            await _db.SaveChangesAsync();

            var result = await _sut.GetAllAsync(null, null);

            Assert.Equal(new[] { "3", "2", "1" }, result.Select(r => r.ExternalId));
        }

        [Fact]
        public async Task GetAllAsync_ReturnsEmptyList_WhenNoItemsExist()
        {
            var result = await _sut.GetAllAsync(null, null);

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllAsync_MapsTagsCorrectly()
        {
            _db.ContentItems.Add(BuildItem(tags: new List<string> { "news", "featured" }));
            await _db.SaveChangesAsync();

            var result = await _sut.GetAllAsync(null, null);

            Assert.Equal(new List<string> { "news", "featured" }, result.Single().Tags);
        }

        // ---------- GetByIdAsync ----------

        [Fact]
        public async Task GetByIdAsync_ReturnsMappedItem_WhenExists()
        {
            var entity = BuildItem(externalId: "found-me");
            _db.ContentItems.Add(entity);
            await _db.SaveChangesAsync();

            var result = await _sut.GetByIdAsync(entity.Id);

            Assert.NotNull(result);
            Assert.Equal(entity.Id, result!.Id);
            Assert.Equal("found-me", result.ExternalId);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
        {
            var result = await _sut.GetByIdAsync(Guid.NewGuid());

            Assert.Null(result);
        }

        // ---------- CreateAsync ----------

        [Fact]
        public async Task CreateAsync_PersistsEntity_AndReturnsMappedResponse()
        {
            var request = new CreateContentItemRequest
            {
                ExternalId = "ext-123",
                Title = "New Item",
                Language = "en",
                Status = "published",
                Tags = new List<string> { "news", "featured" },
                PublishedAt = new DateTime(2026, 1, 1),
                Body = "Some body text"
            };

            var response = await _sut.CreateAsync(request);

            Assert.NotEqual(Guid.Empty, response.Id);
            Assert.Equal("ext-123", response.ExternalId);
            Assert.Equal("published", response.Status);
            Assert.Equal(new List<string> { "news", "featured" }, response.Tags);

            var stored = await _db.ContentItems.FindAsync(response.Id);
            Assert.NotNull(stored);
            Assert.Equal("New Item", stored!.Title);
        }

        [Fact]
        public async Task CreateAsync_DefaultsStatusToDraft_WhenStatusIsWhitespace()
        {
            var request = new CreateContentItemRequest
            {
                ExternalId = "ext-1",
                Title = "Title",
                Language = "en",
                Status = "   ",
                Body = "Body"
            };

            var response = await _sut.CreateAsync(request);

            Assert.Equal("draft", response.Status);
        }

        [Fact]
        public async Task CreateAsync_DefaultsTagsToEmptyList_WhenTagsIsNull()
        {
            var request = new CreateContentItemRequest
            {
                ExternalId = "ext-1",
                Title = "Title",
                Language = "en",
                Tags = null!,
                Body = "Body"
            };

            var response = await _sut.CreateAsync(request);

            Assert.NotNull(response.Tags);
            Assert.Empty(response.Tags);
        }

        [Fact]
        public async Task CreateAsync_GeneratesUniqueIds_ForEachCall()
        {
            var request = new CreateContentItemRequest
            {
                ExternalId = "ext-1",
                Title = "Title",
                Language = "en",
                Body = "Body"
            };

            var first = await _sut.CreateAsync(request);
            var second = await _sut.CreateAsync(request);

            Assert.NotEqual(first.Id, second.Id);
        }

        // ---------- UpdateAsync ----------

        [Fact]
        public async Task UpdateAsync_UpdatesAllFields_WhenEntityExists()
        {
            var entity = BuildItem(
                externalId: "old-ext",
                title: "Old Title",
                language: "en",
                status: "draft",
                tags: new List<string> { "old-tag" },
                body: "Old body");
            _db.ContentItems.Add(entity);
            await _db.SaveChangesAsync();
            _db.ChangeTracker.Clear();

            var request = new UpdateContentItemRequest
            {
                ExternalId = "new-ext",
                Title = "New Title",
                Language = "fr",
                Status = "published",
                Tags = new List<string> { "new-tag" },
                PublishedAt = new DateTime(2026, 5, 1),
                Body = "New body"
            };

            var response = await _sut.UpdateAsync(entity.Id, request);

            Assert.NotNull(response);
            Assert.Equal("new-ext", response!.ExternalId);
            Assert.Equal("New Title", response.Title);
            Assert.Equal("fr", response.Language);
            Assert.Equal("published", response.Status);
            Assert.Equal(new List<string> { "new-tag" }, response.Tags);
            Assert.Equal(new DateTime(2026, 5, 1), response.PublishedAt);
            Assert.Equal("New body", response.Body);

            var stored = await _db.ContentItems.FindAsync(entity.Id);
            Assert.Equal("new-ext", stored!.ExternalId);
        }

        [Fact]
        public async Task UpdateAsync_DefaultsTagsToEmptyList_WhenTagsIsNull()
        {
            var entity = BuildItem(tags: new List<string> { "will-be-cleared" });
            _db.ContentItems.Add(entity);
            await _db.SaveChangesAsync();
            _db.ChangeTracker.Clear();

            var request = new UpdateContentItemRequest
            {
                ExternalId = entity.ExternalId,
                Title = entity.Title,
                Language = entity.Language,
                Status = entity.Status,
                Tags = null!,
                Body = entity.Body
            };

            var response = await _sut.UpdateAsync(entity.Id, request);

            Assert.NotNull(response);
            Assert.Empty(response!.Tags);
        }

        [Fact]
        public async Task UpdateAsync_ReturnsNull_WhenEntityDoesNotExist()
        {
            var request = new UpdateContentItemRequest
            {
                ExternalId = "x",
                Title = "x",
                Language = "en",
                Status = "draft",
                Body = "x"
            };

            var result = await _sut.UpdateAsync(Guid.NewGuid(), request);

            Assert.Null(result);
        }

        // ---------- DeleteAsync ----------

        [Fact]
        public async Task DeleteAsync_RemovesEntity_AndReturnsTrue_WhenExists()
        {
            var entity = BuildItem();
            _db.ContentItems.Add(entity);
            await _db.SaveChangesAsync();

            var result = await _sut.DeleteAsync(entity.Id);

            Assert.True(result);
            Assert.Null(await _db.ContentItems.FindAsync(entity.Id));
        }

        [Fact]
        public async Task DeleteAsync_ReturnsFalse_WhenEntityDoesNotExist()
        {
            var result = await _sut.DeleteAsync(Guid.NewGuid());

            Assert.False(result);
        }
    }
}