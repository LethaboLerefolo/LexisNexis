using CMM.Data.Entities;

namespace CMM.Data.Data;

public static class SeedData
{
    public static void Seed(DataContext db)
    {
        if (db.ContentItems.Any())
        {
            return; // already seeded
        }

        db.ContentItems.AddRange(
            new ContentItem
            {
                Id = Guid.NewGuid(),
                ExternalId = "ext-001",
                Title = "Understanding GDPR Basics",
                Language = "en",
                Status = "published",
                Tags = new List<string> { "privacy", "gdpr", "compliance" },
                PublishedAt = DateTime.UtcNow.AddDays(-30),
                Body = "GDPR sets out rules for how organisations must handle personal data..."
            },
            new ContentItem
            {
                Id = Guid.NewGuid(),
                ExternalId = "ext-002",
                Title = "Introduction à la protection des données",
                Language = "fr",
                Status = "published",
                Tags = new List<string> { "confidentialite", "rgpd" },
                PublishedAt = DateTime.UtcNow.AddDays(-20),
                Body = "Le RGPD encadre la collecte et le traitement des données personnelles..."
            },
            new ContentItem
            {
                Id = Guid.NewGuid(),
                ExternalId = "ext-003",
                Title = "Contract Law Fundamentals",
                Language = "en",
                Status = "draft",
                Tags = new List<string> { "contracts", "law-101" },
                PublishedAt = null,
                Body = "A contract is a legally binding agreement between two or more parties..."
            },
            new ContentItem
            {
                Id = Guid.NewGuid(),
                ExternalId = "ext-004",
                Title = "Les bases du droit des contrats",
                Language = "fr",
                Status = "draft",
                Tags = new List<string> { "contrats" },
                PublishedAt = null,
                Body = "Un contrat est un accord juridiquement contraignant entre deux parties..."
            },
            new ContentItem
            {
                Id = Guid.NewGuid(),
                ExternalId = "ext-005",
                Title = "Legacy Compliance Bulletin 2022",
                Language = "en",
                Status = "archived",
                Tags = new List<string> { "compliance", "outdated" },
                PublishedAt = DateTime.UtcNow.AddYears(-2),
                Body = "This bulletin has been superseded by newer guidance..."
            },
            new ContentItem
            {
                Id = Guid.NewGuid(),
                ExternalId = "ext-006",
                Title = "Employment Law Overview",
                Language = "en",
                Status = "published",
                Tags = new List<string> { "employment", "hr" },
                PublishedAt = DateTime.UtcNow.AddDays(-5),
                Body = "Employment law governs the relationship between employers and employees..."
            }
        );

        db.SaveChanges();
    }
}
