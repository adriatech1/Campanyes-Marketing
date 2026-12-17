using Campanyes.Api.Models;

namespace Campanyes.Api.Serveis;

public class ServeiCampanyes
{
    private readonly List<Campanya> campanyes = new();

    public Campanya Crear(string nom, decimal pressupost, DateTimeOffset inici, DateTimeOffset fi)    
    {
        if (string.IsNullOrWhiteSpace(nom) || nom.Trim().Length < 3)
            throw new ArgumentException("El nom ha de tenir mínim 3 caràcters.");
        if (pressupost <= 0)
            throw new ArgumentException("El pressupost ha de ser més gran que 0.");
        if (fi <= inici)
            throw new ArgumentException("La data de fi ha de ser posterior a la d'inici.");

        var campanya = new Campanya
        {
            Nom = nom.Trim(),
            PressupostTotal = pressupost,
            DataInici = inici,
            DataFi = fi
        };

        lock (campanyes) campanyes.Add(campanya);
        return campanya;
    }

    public List<Campanya> Llistar(EstatCampanya? estat)
    {
        lock (campanyes)
            return campanyes.Where(c => estat == null || c.Estat == estat).ToList();
    }
}