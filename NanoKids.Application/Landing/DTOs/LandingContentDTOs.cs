namespace NanoKids.Application.Landing.DTOs;

// Landing Hero DTOs
public record LandingHeroDto
{
    public Guid Id { get; init; }
    public string Heading { get; init; } = null!;
    public string? Subheading { get; init; }
    public string? PrimaryButtonText { get; init; }
    public string? PrimaryButtonUrl { get; init; }
    public string? SecondaryButtonText { get; init; }
    public string? SecondaryButtonUrl { get; init; }
    public string? BackgroundImageUrl { get; init; }
    public string? BackgroundVideoUrl { get; init; }
    public bool IsActive { get; init; }
    public int DisplayOrder { get; init; }
}

public record CreateLandingHeroDto
{
    public string Heading { get; init; } = null!;
    public string? Subheading { get; init; }
    public string? PrimaryButtonText { get; init; }
    public string? PrimaryButtonUrl { get; init; }
    public string? SecondaryButtonText { get; init; }
    public string? SecondaryButtonUrl { get; init; }
    public string? BackgroundImageUrl { get; init; }
    public string? BackgroundVideoUrl { get; init; }
    public bool IsActive { get; init; } = true;
    public int DisplayOrder { get; init; }
}

public record UpdateLandingHeroDto
{
    public string Heading { get; init; } = null!;
    public string? Subheading { get; init; }
    public string? PrimaryButtonText { get; init; }
    public string? PrimaryButtonUrl { get; init; }
    public string? SecondaryButtonText { get; init; }
    public string? SecondaryButtonUrl { get; init; }
    public string? BackgroundImageUrl { get; init; }
    public string? BackgroundVideoUrl { get; init; }
    public bool IsActive { get; init; }
    public int DisplayOrder { get; init; }
}

// Landing Feature DTOs
public record LandingFeatureDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = null!;
    public string Description { get; init; } = null!;
    public string? IconUrl { get; init; }
    public bool IsActive { get; init; }
    public int DisplayOrder { get; init; }
}

public record CreateLandingFeatureDto
{
    public string Title { get; init; } = null!;
    public string Description { get; init; } = null!;
    public string? IconUrl { get; init; }
    public bool IsActive { get; init; } = true;
    public int DisplayOrder { get; init; }
}

public record UpdateLandingFeatureDto
{
    public string Title { get; init; } = null!;
    public string Description { get; init; } = null!;
    public string? IconUrl { get; init; }
    public bool IsActive { get; init; }
    public int DisplayOrder { get; init; }
}

// Landing Testimonial DTOs
public record LandingTestimonialDto
{
    public Guid Id { get; init; }
    public string CustomerName { get; init; } = null!;
    public string? CustomerRole { get; init; }
    public string? CustomerCompany { get; init; }
    public string Content { get; init; } = null!;
    public int Rating { get; init; }
    public string? AvatarUrl { get; init; }
    public bool IsActive { get; init; }
    public int DisplayOrder { get; init; }
}

public record CreateLandingTestimonialDto
{
    public string CustomerName { get; init; } = null!;
    public string? CustomerRole { get; init; }
    public string? CustomerCompany { get; init; }
    public string Content { get; init; } = null!;
    public int Rating { get; init; } = 5;
    public string? AvatarUrl { get; init; }
    public bool IsActive { get; init; } = true;
    public int DisplayOrder { get; init; }
}

public record UpdateLandingTestimonialDto
{
    public string CustomerName { get; init; } = null!;
    public string? CustomerRole { get; init; }
    public string? CustomerCompany { get; init; }
    public string Content { get; init; } = null!;
    public int Rating { get; init; }
    public string? AvatarUrl { get; init; }
    public bool IsActive { get; init; }
    public int DisplayOrder { get; init; }
}

// Landing FAQ DTOs
public record LandingFaqDto
{
    public Guid Id { get; init; }
    public string Question { get; init; } = null!;
    public string Answer { get; init; } = null!;
    public string? Category { get; init; }
    public bool IsActive { get; init; }
    public int DisplayOrder { get; init; }
}

public record CreateLandingFaqDto
{
    public string Question { get; init; } = null!;
    public string Answer { get; init; } = null!;
    public string? Category { get; init; }
    public bool IsActive { get; init; } = true;
    public int DisplayOrder { get; init; }
}

public record UpdateLandingFaqDto
{
    public string Question { get; init; } = null!;
    public string Answer { get; init; } = null!;
    public string? Category { get; init; }
    public bool IsActive { get; init; }
    public int DisplayOrder { get; init; }
}

// Landing Statistic DTOs
public record LandingStatisticDto
{
    public Guid Id { get; init; }
    public string Label { get; init; } = null!;
    public string Value { get; init; } = null!;
    public string? IconUrl { get; init; }
    public bool IsActive { get; init; }
    public int DisplayOrder { get; init; }
}

public record CreateLandingStatisticDto
{
    public string Label { get; init; } = null!;
    public string Value { get; init; } = null!;
    public string? IconUrl { get; init; }
    public bool IsActive { get; init; } = true;
    public int DisplayOrder { get; init; }
}

public record UpdateLandingStatisticDto
{
    public string Label { get; init; } = null!;
    public string Value { get; init; } = null!;
    public string? IconUrl { get; init; }
    public bool IsActive { get; init; }
    public int DisplayOrder { get; init; }
}

// Landing CTA DTOs
public record LandingCtaDto
{
    public Guid Id { get; init; }
    public string Heading { get; init; } = null!;
    public string? Description { get; init; }
    public string? ButtonText { get; init; }
    public string? ButtonUrl { get; init; }
    public string? Section { get; init; }
    public bool IsActive { get; init; }
    public int DisplayOrder { get; init; }
}

public record CreateLandingCtaDto
{
    public string Heading { get; init; } = null!;
    public string? Description { get; init; }
    public string? ButtonText { get; init; }
    public string? ButtonUrl { get; init; }
    public string? Section { get; init; }
    public bool IsActive { get; init; } = true;
    public int DisplayOrder { get; init; }
}

public record UpdateLandingCtaDto
{
    public string Heading { get; init; } = null!;
    public string? Description { get; init; }
    public string? ButtonText { get; init; }
    public string? ButtonUrl { get; init; }
    public string? Section { get; init; }
    public bool IsActive { get; init; }
    public int DisplayOrder { get; init; }
}

// Landing SEO DTOs
public record LandingSeoDto
{
    public Guid Id { get; init; }
    public string PageTitle { get; init; } = null!;
    public string MetaDescription { get; init; } = null!;
    public string? MetaKeywords { get; init; }
    public string? OgTitle { get; init; }
    public string? OgDescription { get; init; }
    public string? OgImageUrl { get; init; }
    public string? TwitterCard { get; init; }
    public string? TwitterTitle { get; init; }
    public string? TwitterDescription { get; init; }
    public string? TwitterImageUrl { get; init; }
    public bool IsActive { get; init; }
}

public record CreateLandingSeoDto
{
    public string PageTitle { get; init; } = null!;
    public string MetaDescription { get; init; } = null!;
    public string? MetaKeywords { get; init; }
    public string? OgTitle { get; init; }
    public string? OgDescription { get; init; }
    public string? OgImageUrl { get; init; }
    public string? TwitterCard { get; init; }
    public string? TwitterTitle { get; init; }
    public string? TwitterDescription { get; init; }
    public string? TwitterImageUrl { get; init; }
    public bool IsActive { get; init; } = true;
}

public record UpdateLandingSeoDto
{
    public string PageTitle { get; init; } = null!;
    public string MetaDescription { get; init; } = null!;
    public string? MetaKeywords { get; init; }
    public string? OgTitle { get; init; }
    public string? OgDescription { get; init; }
    public string? OgImageUrl { get; init; }
    public string? TwitterCard { get; init; }
    public string? TwitterTitle { get; init; }
    public string? TwitterDescription { get; init; }
    public string? TwitterImageUrl { get; init; }
    public bool IsActive { get; init; }
}
