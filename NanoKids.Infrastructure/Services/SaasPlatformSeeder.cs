using Microsoft.EntityFrameworkCore;
using NanoKids.Core.Entities;
using NanoKids.Infrastructure.TenantStore;

namespace NanoKids.Infrastructure.Services;

public class SaasPlatformSeeder
{
    private readonly TenantStoreDbContext _context;

    public SaasPlatformSeeder(TenantStoreDbContext context)
    {
        _context = context;
    }

    public async Task SeedAsync()
    {
        await SeedPlansAsync();
        await SeedLandingContentAsync();
    }

    private async Task SeedPlansAsync()
    {
        if (await _context.Plans.AnyAsync())
            return; // Already seeded

        var plans = new List<Plan>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Starter",
                Description = "Perfect for small nurseries just getting started",
                StudentLimit = 30,
                BranchLimit = 1,
                TeacherLimit = 5,
                ClassLimit = 3,
                RegularPrice = 29.99m,
                SalePrice = null,
                Currency = "USD",
                IsFeatured = false,
                HasFreeTrial = true,
                FreeTrialPeriodDays = 14,
                IsActive = true,
                DisplayOrder = 1,
                BadgeText = null,
                Features = @"[""Up to 30 students"",""1 branch"",""Up to 5 teachers"",""3 classes"",""Basic reporting"",""Email support""]",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Professional",
                Description = "Ideal for growing kindergartens with multiple classes",
                StudentLimit = 100,
                BranchLimit = 3,
                TeacherLimit = 15,
                ClassLimit = 10,
                RegularPrice = 79.99m,
                SalePrice = 69.99m,
                Currency = "USD",
                IsFeatured = true,
                HasFreeTrial = true,
                FreeTrialPeriodDays = 14,
                IsActive = true,
                DisplayOrder = 2,
                BadgeText = "Most Popular",
                Features = @"[""Up to 100 students"",""3 branches"",""Up to 15 teachers"",""10 classes"",""Advanced reporting"",""Priority support"",""Custom branding"",""Mobile app access""]",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Enterprise",
                Description = "For large organizations with multiple locations",
                StudentLimit = 500,
                BranchLimit = 10,
                TeacherLimit = 50,
                ClassLimit = 50,
                RegularPrice = 199.99m,
                SalePrice = null,
                Currency = "USD",
                IsFeatured = false,
                HasFreeTrial = false,
                FreeTrialPeriodDays = 0,
                IsActive = true,
                DisplayOrder = 3,
                BadgeText = "Best Value",
                Features = @"[""Up to 500 students"",""10 branches"",""Up to 50 teachers"",""50 classes"",""Advanced analytics"",""24/7 phone support"",""Custom integrations"",""Dedicated account manager"",""API access"",""White-label option""]",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        _context.Plans.AddRange(plans);
        await _context.SaveChangesAsync();
    }

    private async Task SeedLandingContentAsync()
    {
        // Seed Hero
        if (!await _context.LandingHeroes.AnyAsync())
        {
            _context.LandingHeroes.Add(new LandingHero
            {
                Id = Guid.NewGuid(),
                Heading = "Simplify Kindergarten Management",
                Subheading = "All-in-one platform to manage students, staff, and operations with ease",
                Description = "Trusted by hundreds of kindergartens worldwide",
                PrimaryButtonText = "Start Free Trial",
                PrimaryButtonLink = "/signup",
                SecondaryButtonText = "View Demo",
                SecondaryButtonLink = "/demo",
                BackgroundImageUrl = "/images/hero-bg.jpg",
                IsActive = true,
                UpdatedAt = DateTime.UtcNow
            });
        }

        // Seed Features
        if (!await _context.LandingFeatures.AnyAsync())
        {
            var features = new List<LandingFeature>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Student Management",
                    Description = "Track enrollment, attendance, and progress with comprehensive student profiles",
                    IconUrl = "/icons/students.svg",
                    IsActive = true,
                    DisplayOrder = 1,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Staff Scheduling",
                    Description = "Efficiently manage teacher schedules and class assignments",
                    IconUrl = "/icons/calendar.svg",
                    IsActive = true,
                    DisplayOrder = 2,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Parent Communication",
                    Description = "Keep parents informed with automated updates and messaging",
                    IconUrl = "/icons/chat.svg",
                    IsActive = true,
                    DisplayOrder = 3,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Multi-Branch Support",
                    Description = "Manage multiple locations from a single dashboard",
                    IconUrl = "/icons/branches.svg",
                    IsActive = true,
                    DisplayOrder = 4,
                    CreatedAt = DateTime.UtcNow
                }
            };
            _context.LandingFeatures.AddRange(features);
        }

        // Seed Testimonials
        if (!await _context.LandingTestimonials.AnyAsync())
        {
            var testimonials = new List<LandingTestimonial>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    CustomerName = "Sarah Johnson",
                    CustomerTitle = "Director",
                    CustomerCompany = "Sunshine Kindergarten",
                    Content = "NanoKids has transformed how we manage our kindergarten. Everything is organized in one place!",
                    Rating = 5,
                    CustomerAvatarUrl = "/avatars/sarah.jpg",
                    IsActive = true,
                    DisplayOrder = 1,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    CustomerName = "Michael Chen",
                    CustomerTitle = "Owner",
                    CustomerCompany = "Happy Kids Academy",
                    Content = "The parent communication features have significantly improved our engagement. Highly recommend!",
                    Rating = 5,
                    CustomerAvatarUrl = "/avatars/michael.jpg",
                    IsActive = true,
                    DisplayOrder = 2,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    CustomerName = "Emily Rodriguez",
                    CustomerTitle = "Administrator",
                    CustomerCompany = "Little Learners Center",
                    Content = "Managing 5 branches was a nightmare before NanoKids. Now it's effortless!",
                    Rating = 5,
                    CustomerAvatarUrl = "/avatars/emily.jpg",
                    IsActive = true,
                    DisplayOrder = 3,
                    CreatedAt = DateTime.UtcNow
                }
            };
            _context.LandingTestimonials.AddRange(testimonials);
        }

        // Seed FAQs
        if (!await _context.LandingFaqs.AnyAsync())
        {
            var faqs = new List<LandingFaq>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Question = "How long is the free trial?",
                    Answer = "We offer a 14-day free trial on our Starter and Professional plans. No credit card required!",
                    Category = "Pricing",
                    IsActive = true,
                    DisplayOrder = 1,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Question = "Can I upgrade my plan later?",
                    Answer = "Yes! You can upgrade or downgrade your plan at any time. Changes take effect immediately.",
                    Category = "Pricing",
                    IsActive = true,
                    DisplayOrder = 2,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Question = "Is my data secure?",
                    Answer = "Absolutely! We use enterprise-grade encryption and regular backups to keep your data safe.",
                    Category = "Security",
                    IsActive = true,
                    DisplayOrder = 3,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Question = "Do you offer training?",
                    Answer = "Yes! We provide video tutorials, documentation, and live onboarding sessions for Enterprise customers.",
                    Category = "Support",
                    IsActive = true,
                    DisplayOrder = 4,
                    CreatedAt = DateTime.UtcNow
                }
            };
            _context.LandingFaqs.AddRange(faqs);
        }

        // Seed Statistics
        if (!await _context.LandingStatistics.AnyAsync())
        {
            var statistics = new List<LandingStatistic>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Label = "Active Students",
                    Value = "10,000+",
                    IconName = "users",
                    IsActive = true,
                    DisplayOrder = 1
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Label = "Kindergartens",
                    Value = "500+",
                    IconName = "school",
                    IsActive = true,
                    DisplayOrder = 2
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Label = "Customer Satisfaction",
                    Value = "98%",
                    IconName = "heart",
                    IsActive = true,
                    DisplayOrder = 3
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Label = "Countries",
                    Value = "25+",
                    IconName = "globe",
                    IsActive = true,
                    DisplayOrder = 4
                }
            };
            _context.LandingStatistics.AddRange(statistics);
        }

        // Seed CTA
        if (!await _context.LandingCtas.AnyAsync())
        {
            _context.LandingCtas.Add(new LandingCta
            {
                Id = Guid.NewGuid(),
                Heading = "Ready to Transform Your Kindergarten?",
                Description = "Join hundreds of happy kindergartens using NanoKids to streamline operations",
                ButtonText = "Start Your Free Trial",
                ButtonLink = "/signup",
                Section = "footer",
                IsActive = true
            });
        }

        // Seed SEO
        if (!await _context.LandingSeo.AnyAsync())
        {
            _context.LandingSeo.Add(new LandingSeo
            {
                Id = Guid.NewGuid(),
                PageTitle = "NanoKids - Kindergarten Management Software",
                MetaDescription = "All-in-one platform to manage students, staff, and operations for kindergartens and nurseries. Start your free trial today!",
                MetaKeywords = "kindergarten management, nursery software, student management, childcare software, preschool management",
                OgTitle = "NanoKids - Simplify Kindergarten Management",
                OgDescription = "Manage students, staff, and operations with ease. Trusted by 500+ kindergartens worldwide.",
                OgImageUrl = "/images/og-image.jpg",
                TwitterCard = "summary_large_image",
                UpdatedAt = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync();
    }
}
