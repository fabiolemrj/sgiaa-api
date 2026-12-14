using SGIAA.Domain.Agenda;

namespace SGIAA.Domain.Tests;

public class IntervaloTempoTests
{
    [Fact]
    public void Sobrepoe_Totalmente_DeveRetornarTrue()
    {
        var a = IntervaloTempo.De(new DateOnly(2026, 12, 14), new TimeOnly(19, 0), new TimeOnly(22, 0));
        var b = IntervaloTempo.De(new DateOnly(2026, 12, 14), new TimeOnly(20, 0), new TimeOnly(21, 0));

        Assert.True(a.Sobrepoe(b));
    }

    [Fact]
    public void Sobrepoe_Parcial_DeveRetornarTrue()
    {
        var a = IntervaloTempo.De(new DateOnly(2026, 12, 14), new TimeOnly(19, 0), new TimeOnly(21, 0));
        var b = IntervaloTempo.De(new DateOnly(2026, 12, 14), new TimeOnly(20, 0), new TimeOnly(22, 0));

        Assert.True(a.Sobrepoe(b));
    }

    [Fact]
    public void Sobrepoe_Consecutivos_DeveRetornarFalse()
    {
        var a = IntervaloTempo.De(new DateOnly(2026, 12, 14), new TimeOnly(19, 0), new TimeOnly(21, 0));
        var b = IntervaloTempo.De(new DateOnly(2026, 12, 14), new TimeOnly(21, 0), new TimeOnly(22, 0));

        Assert.False(a.Sobrepoe(b));
    }
}
