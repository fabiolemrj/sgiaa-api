using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace SGIAA.Infrastructure.Persistence;

/// <summary>
/// Converte TimeOnly para TimeSpan na persistência. Necessário porque o
/// provedor MySql.EntityFrameworkCore lê colunas TIME como TimeSpan.
/// </summary>
public sealed class TimeOnlyConverter : ValueConverter<TimeOnly, TimeSpan>
{
    public TimeOnlyConverter()
        : base(v => v.ToTimeSpan(), v => TimeOnly.FromTimeSpan(v))
    {
    }
}

/// <summary>Variante anulável de <see cref="TimeOnlyConverter"/>.</summary>
public sealed class NullableTimeOnlyConverter : ValueConverter<TimeOnly?, TimeSpan?>
{
    public NullableTimeOnlyConverter()
        : base(
            v => v.HasValue ? v.Value.ToTimeSpan() : default,
            v => v.HasValue ? TimeOnly.FromTimeSpan(v.Value) : default)
    {
    }
}
