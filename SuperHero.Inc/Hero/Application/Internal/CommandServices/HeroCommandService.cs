using SuperHero.Inc.Hero.Application.Services;
using SuperHero.Inc.Hero.Domain.Model.Commands;
using SuperHero.Inc.Hero.Domain.Model.ValueObjects;
using SuperHero.Inc.Hero.Domain.Repositories;
using SuperHero.Inc.Shared.Domain.Repositories;

namespace SuperHero.Inc.Hero.Application.Internal.CommandServices;

/// <summary>
/// Service responsible for executing Hero commands and applying business rules.
/// </summary>
/// <remarks>Author: Tu Nombre y Apellidos</remarks>
public class HeroCommandService(IHeroRepository heroRepository, IUnitOfWork unitOfWork) : IHeroCommandService
{
    public async Task<Domain.Model.Aggregates.Hero?> Handle(CreateHeroCommand command)
    {
        var heroIdentifier = new HeroIdentifier(command.HeroId);
        var emailAddress = new EmailAddress(command.RegisterEmailAddress);

        if (!Enum.TryParse<EContinents>(command.HeroContinent, true, out var parsedContinent))
            throw new ArgumentException("Invalid Continent name provided.");

        var exists = await heroRepository.ExistsByHeroIdAndPlaceAndCountryAndContinentAsync(
            heroIdentifier, command.HeroPlace, command.HeroCountry, parsedContinent);
        
        if (exists)
            throw new ArgumentException("A hero with the same HeroId, Place, Country, and Continent already exists.");

        var hero = new Domain.Model.Aggregates.Hero(
            heroIdentifier, emailAddress, command.HeroPlace, command.HeroCountry, parsedContinent, command.HeroAbility);

        await heroRepository.AddAsync(hero);
        await unitOfWork.CompleteAsync();

        return hero;
    }
}