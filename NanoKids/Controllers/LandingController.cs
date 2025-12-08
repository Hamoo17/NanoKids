using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NanoKids.Application.Common.Models;
using NanoKids.Application.Landing.Queries;

namespace NanoKids.Controllers;

[ApiController]
[Route("api/landing")]
public class LandingController : ControllerBase
{
    private readonly GetLandingContentQueryHandler _handler;

    public LandingController(GetLandingContentQueryHandler handler)
    {
        _handler = handler;
    }

    /// <summary>
    /// Get all landing page content (public endpoint)
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Result<LandingContentViewModel>), 200)]
    public async Task<ActionResult<Result<LandingContentViewModel>>> GetAll()
    {
        var content = await _handler.GetAll();
        return Ok(Result<LandingContentViewModel>.Ok(content));
    }

    /// <summary>
    /// Get landing page hero section
    /// </summary>
    [HttpGet("hero")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Result<Core.Entities.LandingHero>), 200)]
    public async Task<ActionResult<Result<Core.Entities.LandingHero>>> GetHero()
    {
        var hero = await _handler.GetHero();
        if (hero == null)
            return NotFound(Result<Core.Entities.LandingHero>.Fail("Hero section not found"));

        return Ok(Result<Core.Entities.LandingHero>.Ok(hero));
    }

    /// <summary>
    /// Get landing page features
    /// </summary>
    [HttpGet("features")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Result<List<Core.Entities.LandingFeature>>), 200)]
    public async Task<ActionResult<Result<List<Core.Entities.LandingFeature>>>> GetFeatures()
    {
        var features = await _handler.GetFeatures();
        return Ok(Result<List<Core.Entities.LandingFeature>>.Ok(features));
    }

    /// <summary>
    /// Get landing page testimonials
    /// </summary>
    [HttpGet("testimonials")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Result<List<Core.Entities.LandingTestimonial>>), 200)]
    public async Task<ActionResult<Result<List<Core.Entities.LandingTestimonial>>>> GetTestimonials()
    {
        var testimonials = await _handler.GetTestimonials();
        return Ok(Result<List<Core.Entities.LandingTestimonial>>.Ok(testimonials));
    }

    /// <summary>
    /// Get landing page FAQs
    /// </summary>
    [HttpGet("faqs")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Result<List<Core.Entities.LandingFaq>>), 200)]
    public async Task<ActionResult<Result<List<Core.Entities.LandingFaq>>>> GetFaqs()
    {
        var faqs = await _handler.GetFaqs();
        return Ok(Result<List<Core.Entities.LandingFaq>>.Ok(faqs));
    }

    /// <summary>
    /// Get landing page statistics
    /// </summary>
    [HttpGet("statistics")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Result<List<Core.Entities.LandingStatistic>>), 200)]
    public async Task<ActionResult<Result<List<Core.Entities.LandingStatistic>>>> GetStatistics()
    {
        var statistics = await _handler.GetStatistics();
        return Ok(Result<List<Core.Entities.LandingStatistic>>.Ok(statistics));
    }

    /// <summary>
    /// Get landing page CTA by section
    /// </summary>
    [HttpGet("cta")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Result<Core.Entities.LandingCta>), 200)]
    public async Task<ActionResult<Result<Core.Entities.LandingCta>>> GetCta([FromQuery] string section = "default")
    {
        var cta = await _handler.GetCta(section);
        if (cta == null)
            return NotFound(Result<Core.Entities.LandingCta>.Fail($"CTA section '{section}' not found"));

        return Ok(Result<Core.Entities.LandingCta>.Ok(cta));
    }

    /// <summary>
    /// Get landing page SEO metadata
    /// </summary>
    [HttpGet("seo")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Result<Core.Entities.LandingSeo>), 200)]
    public async Task<ActionResult<Result<Core.Entities.LandingSeo>>> GetSeo()
    {
        var seo = await _handler.GetSeo();
        if (seo == null)
            return NotFound(Result<Core.Entities.LandingSeo>.Fail("SEO metadata not found"));

        return Ok(Result<Core.Entities.LandingSeo>.Ok(seo));
    }
}
