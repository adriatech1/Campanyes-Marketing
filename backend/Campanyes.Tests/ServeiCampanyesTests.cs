using Campanyes.Api.Models;
using Campanyes.Api.Serveis;
using Microsoft.EntityFrameworkCore;

namespace Campanyes.Tests;

public class ServeiCampanyesTests
{
    private readonly ServeiCampanyes servei = new(
        new DbContextOptionsBuilder<BaseDades>()
            .UseSqlite($"Data Source={Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".db")}")
            .Options);

    private readonly DateTimeOffset ara = DateTimeOffset.UtcNow;

    private Campanya CrearActiva()
    {
        var c = servei.Crear("Prova", 100, ara.AddDays(-1), ara.AddDays(1));
        return servei.CanviarEstat(c.Id, EstatCampanya.ACTIVA);
    }

    [Fact]
    public void EsCreaEnEsborrany()
    {
        var c = servei.Crear("Prova", 100, ara, ara.AddDays(1));
        Assert.Equal(EstatCampanya.ESBORRANY, c.Estat);
        Assert.Equal(0, c.PressupostConsumit);
    }

    [Theory]
    [InlineData("ab", 100, 1)]
    [InlineData("Prova", 0, 1)]
    [InlineData("Prova", 100, 0)]
    [InlineData("Prova", 100, -1)]
    public void NoEsCreaAmbDadesInvalides(string nom, int pressupost, int dies)
    {
        Assert.Throws<ArgumentException>(() => servei.Crear(nom, pressupost, ara, ara.AddDays(dies)));
    }

    [Fact]
    public void NoSactivaSiHaCaducat()
    {
        var c = servei.Crear("Prova", 100, ara.AddDays(-2), ara.AddDays(-1));
        Assert.Throws<InvalidOperationException>(() => servei.CanviarEstat(c.Id, EstatCampanya.ACTIVA));
    }

    [Theory]
    [InlineData(EstatCampanya.ESBORRANY)]
    [InlineData(EstatCampanya.FINALITZADA)]
    public void NomesEsPotCanviarAActivaOPausada(EstatCampanya estat)
    {
        var c = CrearActiva();
        Assert.Throws<ArgumentException>(() => servei.CanviarEstat(c.Id, estat));
    }

    [Fact]
    public void NoEsConsumeixEnEsborrany()
    {
        var c = servei.Crear("Prova", 100, ara.AddDays(-1), ara.AddDays(1));
        Assert.Throws<InvalidOperationException>(() => servei.Consumir(c.Id, 10));
    }

    [Fact]
    public void NoEsConsumeixEnPausa()
    {
        var c = CrearActiva();
        servei.CanviarEstat(c.Id, EstatCampanya.PAUSADA);
        Assert.Throws<InvalidOperationException>(() => servei.Consumir(c.Id, 10));
    }

    [Theory]
    [InlineData(1, 2)]
    [InlineData(-2, -1)]
    public void NoEsConsumeixForaDeDates(int inici, int fi)
    {
        var c = servei.Crear("Prova", 100, ara.AddDays(inici), ara.AddDays(fi));
        if (fi > 0) servei.CanviarEstat(c.Id, EstatCampanya.ACTIVA);
        Assert.Throws<InvalidOperationException>(() => servei.Consumir(c.Id, 10));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void NoEsConsumeixUnImportInvalid(int import)
    {
        var c = CrearActiva();
        Assert.Throws<ArgumentException>(() => servei.Consumir(c.Id, import));
    }

    [Fact]
    public void NoEsPotSuperarElPressupost()
    {
        var c = CrearActiva();
        Assert.Throws<InvalidOperationException>(() => servei.Consumir(c.Id, 101));
    }

    [Fact]
    public void EsFinalitzaEnEsgotarElPressupost()
    {
        var c = CrearActiva();
        Assert.Equal(EstatCampanya.FINALITZADA, servei.Consumir(c.Id, 100).Estat);
    }

    [Fact]
    public void UnaFinalitzadaNoCanviaDestat()
    {
        var c = CrearActiva();
        servei.Consumir(c.Id, 100);
        Assert.Throws<InvalidOperationException>(() => servei.CanviarEstat(c.Id, EstatCampanya.ACTIVA));
    }

    [Fact]
    public void EsFiltraPerEstat()
    {
        CrearActiva();
        servei.Crear("Esborrany", 100, ara, ara.AddDays(1));
        Assert.Single(servei.Llistar(EstatCampanya.ACTIVA));
        Assert.Equal(2, servei.Llistar(null).Count);
    }
}