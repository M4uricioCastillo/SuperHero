using Microsoft.EntityFrameworkCore;
using SuperHero.Inc.Hero.Domain.Model.ValueObjects;
using SuperHero.Inc.Hero.Domain.Repositories;
using SuperHero.Inc.Shared.Infrastructure.Persistence.EFC.Configuration;
using SuperHero.Inc.Shared.Infrastructure.Persistence.EFC.Repositories;

// ESTE ES EL TRUCO: Le damos un apodo a la clase para que no choque con la carpeta 'Hero'
using HeroEntity = SuperHero.Inc.Hero.Domain.Model.Aggregates.Hero;

namespace SuperHero.Inc.Hero.Infrastructure.Persistence.EFC.Repositories;

public class HeroRepository(AppDbContext context) : BaseRepository<HeroEntity>(context), IHeroRepository
{
    public async Task<bool> ExistsByHeroIdAndPlaceAndCountryAndContinentAsync(
        HeroIdentifier heroId, string place, string country, EContinents continent)
    {
        return await Context.Set<HeroEntity>()
            .AnyAsync(h => h.HeroId.Value == heroId.Value 
                           && h.HeroPlace == place 
                           && h.HeroCountry == country 
                           && h.HeroContinent == continent);
    }
}