namespace SuperHero.Inc.Hero.Domain.Model.Commands;

/// <summary>
/// Command to create a new Hero.
/// </summary>
/// <remarks>Author: Tu Nombre y Apellidos</remarks>
public record CreateHeroCommand(
    long HeroId, 
    string RegisterEmailAddress, 
    string HeroPlace, 
    string HeroCountry, 
    string HeroContinent, 
    string HeroAbility
);