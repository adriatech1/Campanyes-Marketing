namespace Campanyes.Api.Models;

public enum EstatCampanya { ESBORRANY, ACTIVA, PAUSADA, FINALITZADA }

public class Campanya
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nom { get; set; } = "";
    public decimal PressupostTotal { get; set; }
    public decimal PressupostConsumit { get; set; }
    public DateTimeOffset DataInici { get; set; }
    public DateTimeOffset DataFi { get; set; }
    public EstatCampanya Estat { get; set; } = EstatCampanya.ESBORRANY;
}