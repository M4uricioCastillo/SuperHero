using SuperHero.Inc.Hero.Domain.Model.Commands;

namespace SuperHero.Inc.Hero.Application.Services;

/// <summary>
/// Contract for handling Hero commands.
/// </summary>
/// <remarks>Author: Tu Nombre y Apellidos</remarks>
public interface IHeroCommandService
{
    Task<Domain.Model.Aggregates.Hero?> Handle(CreateHeroCommand command);
}