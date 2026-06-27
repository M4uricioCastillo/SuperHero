namespace SuperHero.Inc.Hero.Domain.Model.ValueObjects;

public record HeroIdentifier
{
    public long Value { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="HeroIdentifier"/> record.
    /// </summary>
    /// <param name="value">The raw long identifier value.</param>
    /// <exception cref="ArgumentException">Thrown when value is less than or equal to zero.</exception>
    public HeroIdentifier(long value)
    {
        if (value <= 0)
            throw new ArgumentException("Hero ID must be greater than zero.");

        Value = value;
    }

    /// <summary>
    /// Empty constructor for Entity Framework core serialization compatibility.
    /// </summary>
    protected HeroIdentifier() { }
}