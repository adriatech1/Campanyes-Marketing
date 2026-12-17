using Campanyes.Api.Models;
using Campanyes.Api.Serveis;
using Microsoft.AspNetCore.Mvc;

namespace Campanyes.Api.Controllers;

public record PeticioCrear(string Nom, decimal PressupostTotal, DateTimeOffset DataInici, DateTimeOffset DataFi);

[ApiController]
[Route("campaigns")]
public class CampanyesController(ServeiCampanyes servei) : ControllerBase
{
    [HttpPost]
    public ActionResult<Campanya> Crear(PeticioCrear Peticio)
    {
        try
        {
            var campanya = servei.Crear(Peticio.Nom, Peticio.PressupostTotal, Peticio.DataInici, Peticio.DataFi);
            return StatusCode(201, campanya);
        }
        catch (ArgumentException e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet]
    public List<Campanya> Llistar(EstatCampanya? estat) => servei.Llistar(estat);

    [HttpPatch("{id}/status")]
    public ActionResult<Campanya> CanviarEstat(Guid id, PeticioEstat p)
    {
        try { return servei.CanviarEstat(id, p.Estat); }
        catch (ArgumentException e) { return BadRequest(e.Message); }
        catch (KeyNotFoundException e) { return NotFound(e.Message); }
        catch (InvalidOperationException e) { return Conflict(e.Message); }
    }

    public record PeticioEstat(EstatCampanya Estat);

    public record PeticioConsum(decimal Import);

    [HttpPost("{id}/consume")]
    public ActionResult<Campanya> Consumir(Guid id, PeticioConsum p)
    {
        try { return servei.Consumir(id, p.Import); }
        catch (ArgumentException e) { return BadRequest(e.Message); }
        catch (KeyNotFoundException e) { return NotFound(e.Message); }
        catch (InvalidOperationException e) { return Conflict(e.Message); }
    }
}