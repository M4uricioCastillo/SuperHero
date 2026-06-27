using Microsoft.AspNetCore.Mvc;
using SuperHero.Inc.Hero.Application.Services;
using SuperHero.Inc.Hero.Interfaces.REST.Resources;
using SuperHero.Inc.Hero.Interfaces.REST.Transform;

namespace SuperHero.Inc.Hero.Interfaces.REST.Controllers;

/// <summary>
/// Controller for managing Heros.
/// </summary>
/// <remarks>Author: Tu Nombre y Apellidos</remarks>
[ApiController]
[Route("api/v1/heros")]
public class HerosController(IHeroCommandService heroCommandService) : ControllerBase
{
    /// <summary>
    /// Creates a new Hero.
    /// </summary>
    /// <param name="heroId">The Hero ID provided in the path.</param>
    /// <param name="resource">The Hero data provided in the body.</param>
    /// <returns>HTTP 201 Created with the generated Hero, or HTTP 400 Bad Request.</returns>
    /// <remarks>Author: Tu Nombre y Apellidos</remarks>
    [HttpPost("{heroId:long}")]
    public async Task<IActionResult> CreateHero(long heroId, [FromBody] CreateHeroResource resource)
    {
        try
        {
            var command = CreateHeroCommandFromResourceAssembler.ToCommandFromResource(heroId, resource);
            var hero = await heroCommandService.Handle(command);

            if (hero is null) return BadRequest(new { message = "Failed to create the hero." });

            var heroResource = HeroResourceFromEntityAssembler.ToResourceFromEntity(hero);

            return StatusCode(StatusCodes.Status201Created, heroResource); // [cite: 61]
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message }); // [cite: 62]
        }
    }
}