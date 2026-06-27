using SuperHero.Inc.Hero.Domain.Model.ValueObjects;
using SuperHero.Inc.Shared.Domain.Model;

namespace SuperHero.Inc.Hero.Domain.Model.Aggregates;

/// <summary>
/// Aggregate Root representing a Hero.
/// </summary>
/// <remarks>
/// Author: Tu Nombre y Apellidos
/// </remarks>
public class Hero : IAuditableEntity
{
    // Propiedades mapeadas según los requerimientos del documento
    public long Id { get; private set; }
    public HeroIdentifier HeroId { get; private set; }
    public EmailAddress RegisterEmailAddress { get; private set; }
    public string HeroPlace { get; private set; }
    public string HeroCountry { get; private set; }
    public EContinents HeroContinent { get; private set; }
    public string HeroAbility { get; private set; }
    public DateTime RegisterDateAt { get; private set; }

    // Propiedades de auditoría requeridas por IAuditableEntity
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>
    /// Constructor protegido para EF Core
    /// </summary>
    protected Hero()
    {
        HeroPlace = string.Empty;
        HeroCountry = string.Empty;
        HeroAbility = string.Empty;
    }

    /// <summary>
    /// Constructor principal para crear un nuevo Hero
    /// </summary>
    public Hero(HeroIdentifier heroId, EmailAddress registerEmailAddress, string heroPlace, string heroCountry, EContinents heroContinent, string heroAbility)
    {
        HeroId = heroId;
        RegisterEmailAddress = registerEmailAddress;
        HeroPlace = heroPlace;
        HeroCountry = heroCountry;
        HeroContinent = heroContinent;
        HeroAbility = heroAbility;
        
        // Regla de negocio: El sistema asigna automáticamente la fecha de registro
        RegisterDateAt = DateTime.UtcNow; 
    }
}