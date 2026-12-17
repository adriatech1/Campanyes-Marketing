using Campanyes.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Campanyes.Api.Serveis;

public class ServeiCampanyes
{
    private readonly DbContextOptions<BaseDades> opcions;
    private readonly object pany = new();

    public ServeiCampanyes(DbContextOptions<BaseDades> opcions)
    {
        this.opcions = opcions;
        using var db = new BaseDades(opcions);
        db.Database.EnsureCreated();
    }

    public Campanya Crear(string nom, decimal pressupost, DateTimeOffset inici, DateTimeOffset fi)
    {
        if (string.IsNullOrWhiteSpace(nom) || nom.Trim().Length < 3)
            throw new ArgumentException("El nom ha de tenir mínim 3 caràcters.");
        if (pressupost <= 0)
            throw new ArgumentException("El pressupost ha de ser més gran que 0.");
        if (fi <= inici)
            throw new ArgumentException("La data de fi ha de ser posterior a la d'inici.");

        var campanya = new Campanya { Nom = nom.Trim(), PressupostTotal = pressupost, DataInici = inici, DataFi = fi };

        lock (pany)
        {
            using var db = new BaseDades(opcions);
            db.Campanyes.Add(campanya);
            db.SaveChanges();
        }
        return campanya;
    }

    public List<Campanya> Llistar(EstatCampanya? estat)
    {
        using var db = new BaseDades(opcions);
        return db.Campanyes.Where(c => estat == null || c.Estat == estat).ToList();
    }

    public Campanya CanviarEstat(Guid id, EstatCampanya nouEstat)
    {
        if (nouEstat != EstatCampanya.ACTIVA && nouEstat != EstatCampanya.PAUSADA)
            throw new ArgumentException("Només es pot canviar a ACTIVA o PAUSADA.");

        lock (pany)
        {
            using var db = new BaseDades(opcions);
            var campanya = db.Campanyes.Find(id)
                ?? throw new KeyNotFoundException("La campanya no existeix.");

            if (campanya.Estat == EstatCampanya.FINALITZADA)
                throw new InvalidOperationException("La campanya està finalitzada.");

            if (nouEstat == EstatCampanya.ACTIVA)
            {
                if (campanya.DataFi < DateTimeOffset.UtcNow)
                    throw new InvalidOperationException("La campanya ha caducat.");
                if (campanya.PressupostConsumit >= campanya.PressupostTotal)
                    throw new InvalidOperationException("La campanya no té pressupost.");
            }
            else if (campanya.Estat != EstatCampanya.ACTIVA)
                throw new InvalidOperationException("Només es pot pausar una campanya activa.");

            campanya.Estat = nouEstat;
            db.SaveChanges();
            return campanya;
        }
    }

    public Campanya Consumir(Guid id, decimal import)
    {
        if (import <= 0)
            throw new ArgumentException("L'import ha de ser més gran que 0.");

        lock (pany)
        {
            using var db = new BaseDades(opcions);
            var campanya = db.Campanyes.Find(id)
                ?? throw new KeyNotFoundException("La campanya no existeix.");

            if (campanya.Estat != EstatCampanya.ACTIVA)
                throw new InvalidOperationException("La campanya no està activa.");

            var ara = DateTimeOffset.UtcNow;
            if (ara < campanya.DataInici || ara > campanya.DataFi)
                throw new InvalidOperationException("La campanya està fora de dates.");

            if (campanya.PressupostConsumit + import > campanya.PressupostTotal)
                throw new InvalidOperationException("L'import supera el pressupost disponible.");

            campanya.PressupostConsumit += import;
            if (campanya.PressupostConsumit == campanya.PressupostTotal)
                campanya.Estat = EstatCampanya.FINALITZADA;

            db.SaveChanges();
            return campanya;
        }
    }
}