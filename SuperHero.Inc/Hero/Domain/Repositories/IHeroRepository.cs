using SuperHero.Inc.Hero.Domain.Model.ValueObjects;
using SuperHero.Inc.Shared.Domain.Repositories;

using HeroEntity = SuperHero.Inc.Hero.Domain.Model.Aggregates.Hero;

namespace SuperHero.Inc.Hero.Domain.Repositories;

public interface IHeroRepository : IBaseRepository<HeroEntity>
{
    Task<bool> ExistsByHeroIdAndPlaceAndCountryAndContinentAsync(
        HeroIdentifier heroId, string place, string country, EContinents continent);
}