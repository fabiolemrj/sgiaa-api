namespace SGIAA.Domain.Common;

/// <summary>Base para entidades com chave primária inteira autoincrementada.</summary>
public abstract class BaseEntity
{
    public int Id { get; protected set; }
}
