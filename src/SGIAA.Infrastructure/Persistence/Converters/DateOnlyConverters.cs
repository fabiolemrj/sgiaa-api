using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace SGIAA.Infrastructure.Persistence;

/// <summary>
/// Converte DateOnly para DateTime (meia-noite) na persistência. Necessário porque o
/// provedor MySql.EntityFrameworkCore lê colunas DATE como DateTime.
/// </summary>
public sealed class DateOnlyConverter : ValueConverter<DateOnly, DateTime>
{
    public DateOnlyConverter()
        : base(v => v.ToDateTime(TimeOnly.MinValue), v => DateOnly.FromDateTime(v))
    {
    }
}

/// <summary>Variante anulável de <see cref="DateOnlyConverter"/>.</summary>
public sealed class NullableDateOnlyConverter : ValueConverter<DateOnly?, DateTime?>
{
    public NullableDateOnlyConverter()
        : base(
            v => v.HasValue ? v.Value.ToDateTime(TimeOnly.MinValue) : default,
            v => v.HasValue ? DateOnly.FromDateTime(v.Value) : default)
    {
    }
}
