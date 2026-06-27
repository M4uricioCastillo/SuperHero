using SuperHero.Inc.Hero.Interfaces.REST.Resources;

namespace SuperHero.Inc.Hero.Interfaces.REST.Transform;

/// <summary>
/// Assembler to map a Hero entity to a HeroResource.
/// </summary>
/// <remarks>Author: Tu Nombre y Apellidos</remarks>
public static class HeroResourceFromEntityAssembler
{
    public static HeroResource ToResourceFromEntity(Domain.Model.Aggregates.Hero entity)
    {
        return new HeroResource(
            entity.Id,
            entity.HeroId.Value,
            entity.RegisterEmailAddress.Address,
            entity.HeroPlace,
            entity.HeroCountry,
            entity.HeroContinent.ToString(),
            entity.HeroAbility,
            entity.RegisterDateAt
        );
    }
}