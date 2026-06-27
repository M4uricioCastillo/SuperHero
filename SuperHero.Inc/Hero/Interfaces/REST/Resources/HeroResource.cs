namespace SuperHero.Inc.Hero.Interfaces.REST.Resources;

/// <summary>
/// Resource representing a created Hero.
/// </summary>
/// <remarks>Author: Tu Nombre y Apellidos</remarks>
public record HeroResource(
    long Id,
    long HeroId,
    string RegisterEmailAddress,
    string HeroPlace,
    string HeroCountry,
    string HeroContinent,
    string HeroAbility,
    DateTime RegisterDateAt
);