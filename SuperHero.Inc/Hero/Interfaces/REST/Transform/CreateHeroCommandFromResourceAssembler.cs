using SuperHero.Inc.Hero.Domain.Model.Commands;
using SuperHero.Inc.Hero.Interfaces.REST.Resources;

namespace SuperHero.Inc.Hero.Interfaces.REST.Transform;

/// <summary>
/// Assembler to map resource and URL path parameter to the Command.
/// </summary>
/// <remarks>Author: Tu Nombre y Apellidos</remarks>
public static class CreateHeroCommandFromResourceAssembler
{
    public static CreateHeroCommand ToCommandFromResource(long heroId, CreateHeroResource resource)
    {
        return new CreateHeroCommand(
            heroId,
            resource.RegisterEmailAddress,
            resource.HeroPlace,
            resource.HeroCountry,
            resource.HeroContinent,
            resource.HeroAbility
        );
    }
}