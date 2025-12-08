using NanoKids.Core.Entities;

namespace NanoKids.Application.Landing.Queries;

public interface ILandingContentRepository
{
    Task<LandingHero?> GetHeroAsync();
    Task<List<LandingFeature>> GetFeaturesAsync();
    Task<List<LandingTestimonial>> GetTestimonialsAsync();
    Task<List<LandingFaq>> GetFaqsAsync();
    Task<List<LandingStatistic>> GetStatisticsAsync();
    Task<LandingCta?> GetCtaAsync(string section = "default");
    Task<LandingSeo?> GetSeoAsync();
}

public class GetLandingContentQueryHandler
{
    private readonly ILandingContentRepository _repository;

    public GetLandingContentQueryHandler(ILandingContentRepository repository)
    {
        _repository = repository;
    }

    public async Task<LandingHero?> GetHero()
    {
        return await _repository.GetHeroAsync();
    }

    public async Task<List<LandingFeature>> GetFeatures()
    {
        return await _repository.GetFeaturesAsync();
    }

    public async Task<List<LandingTestimonial>> GetTestimonials()
    {
        return await _repository.GetTestimonialsAsync();
    }

    public async Task<List<LandingFaq>> GetFaqs()
    {
        return await _repository.GetFaqsAsync();
    }

    public async Task<List<LandingStatistic>> GetStatistics()
    {
        return await _repository.GetStatisticsAsync();
    }

    public async Task<LandingCta?> GetCta(string section = "default")
    {
        return await _repository.GetCtaAsync(section);
    }

    public async Task<LandingSeo?> GetSeo()
    {
        return await _repository.GetSeoAsync();
    }

    public async Task<LandingContentViewModel> GetAll()
    {
        return new LandingContentViewModel
        {
            Hero = await GetHero(),
            Features = await GetFeatures(),
            Testimonials = await GetTestimonials(),
            Faqs = await GetFaqs(),
            Statistics = await GetStatistics(),
            Cta = await GetCta(),
            Seo = await GetSeo()
        };
    }
}

public record LandingContentViewModel
{
    public LandingHero? Hero { get; init; }
    public List<LandingFeature> Features { get; init; } = new();
    public List<LandingTestimonial> Testimonials { get; init; } = new();
    public List<LandingFaq> Faqs { get; init; } = new();
    public List<LandingStatistic> Statistics { get; init; } = new();
    public LandingCta? Cta { get; init; }
    public LandingSeo? Seo { get; init; }
}
