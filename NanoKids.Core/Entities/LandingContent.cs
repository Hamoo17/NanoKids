namespace NanoKids.Core.Entities;

/// <summary>
/// Landing page hero section content
/// </summary>
public class LandingHero
{
    public Guid Id { get; set; }
    public string Heading { get; set; } = null!;
    public string Subheading { get; set; } = null!;
    public string? Description { get; set; }
    public string PrimaryButtonText { get; set; } = null!;
    public string PrimaryButtonLink { get; set; } = null!;
    public string? SecondaryButtonText { get; set; }
    public string? SecondaryButtonLink { get; set; }
    public string? BackgroundImageUrl { get; set; }
    public string? VideoUrl { get; set; }
    public bool IsActive { get; set; }
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// Landing page feature items
/// </summary>
public class LandingFeature
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string? IconName { get; set; } // lucide-react icon name
    public string? IconUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Landing page testimonials
/// </summary>
public class LandingTestimonial
{
    public Guid Id { get; set; }
    public string CustomerName { get; set; } = null!;
    public string? CustomerTitle { get; set; }
    public string? CustomerCompany { get; set; }
    public string? CustomerAvatarUrl { get; set; }
    public string Content { get; set; } = null!;
    public int Rating { get; set; } // 1-5 stars
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Landing page FAQ items
/// </summary>
public class LandingFaq
{
    public Guid Id { get; set; }
    public string Question { get; set; } = null!;
    public string Answer { get; set; } = null!;
    public string? Category { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Landing page statistics/counters
/// </summary>
public class LandingStatistic
{
    public Guid Id { get; set; }
    public string Label { get; set; } = null!;
    public string Value { get; set; } = null!; // e.g., "10,000+", "99%"
    public string? IconName { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// Call-to-action sections
/// </summary>
public class LandingCta
{
    public Guid Id { get; set; }
    public string Heading { get; set; } = null!;
    public string? Description { get; set; }
    public string ButtonText { get; set; } = null!;
    public string ButtonLink { get; set; } = null!;
    public string? BackgroundColor { get; set; }
    public string Section { get; set; } = "default"; // e.g., "pricing", "features", "footer"
    public bool IsActive { get; set; }
}

/// <summary>
/// SEO and meta information
/// </summary>
public class LandingSeo
{
    public Guid Id { get; set; }
    public string PageTitle { get; set; } = null!;
    public string MetaDescription { get; set; } = null!;
    public string? MetaKeywords { get; set; }
    public string? OgTitle { get; set; }
    public string? OgDescription { get; set; }
    public string? OgImageUrl { get; set; }
    public string? TwitterCard { get; set; }
    public DateTime UpdatedAt { get; set; }
}
