using Microsoft.EntityFrameworkCore;
using SuperHero.Inc.Hero.Domain.Model.Aggregates; 
using SuperHero.Inc.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;
using SuperHero.Inc.Shared.Infrastructure.Persistence.EFC.Interceptors;

namespace SuperHero.Inc.Shared.Infrastructure.Persistence.EFC.Configuration;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        builder.AddInterceptors(new AuditableEntityInterceptor());
        base.OnConfiguring(builder);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Hero.Domain.Model.Aggregates.Hero>().ToTable("Heroes");
        builder.Entity<Hero.Domain.Model.Aggregates.Hero>().HasKey(h => h.Id);
        builder.Entity<Hero.Domain.Model.Aggregates.Hero>().Property(h => h.Id).IsRequired().ValueGeneratedOnAdd();

        builder.Entity<Hero.Domain.Model.Aggregates.Hero>().Property(h => h.HeroPlace).IsRequired().HasMaxLength(50);
        builder.Entity<Hero.Domain.Model.Aggregates.Hero>().Property(h => h.HeroCountry).IsRequired().HasMaxLength(250);
        builder.Entity<Hero.Domain.Model.Aggregates.Hero>().Property(h => h.HeroAbility).IsRequired().HasMaxLength(50);
        builder.Entity<Hero.Domain.Model.Aggregates.Hero>().Property(h => h.RegisterDateAt).IsRequired();

        builder.Entity<Hero.Domain.Model.Aggregates.Hero>()
            .Property(h => h.HeroContinent)
            .HasConversion<int>()
            .IsRequired();

        // Mapeo seguro de Value Objects
        builder.Entity<Hero.Domain.Model.Aggregates.Hero>().OwnsOne(h => h.HeroId, id =>
        {
            id.WithOwner().HasForeignKey("Id");
            id.Property(p => p.Value).HasColumnName("hero_id").IsRequired();
        });

        builder.Entity<Hero.Domain.Model.Aggregates.Hero>().OwnsOne(h => h.RegisterEmailAddress, email =>
        {
            email.WithOwner().HasForeignKey("Id");
            email.Property(p => p.Address).HasColumnName("register_email_address").HasMaxLength(50).IsRequired();
        });

        // Apply naming convention LAST
        builder.UseSnakeCaseNamingConvention();
    }
}