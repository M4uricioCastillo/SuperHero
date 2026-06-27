namespace SuperHero.Inc.Hero.Interfaces.REST.Resources;

/// <summary>
/// Resource for creating a Hero (Body payload).
/// </summary>
/// <remarks>Author: Tu Nombre y Apellidos</remarks>
public record CreateHeroResource(
    string RegisterEmailAddress,
    string HeroPlace,
    string HeroCountry,
    string HeroContinent,
    string HeroAbility
);