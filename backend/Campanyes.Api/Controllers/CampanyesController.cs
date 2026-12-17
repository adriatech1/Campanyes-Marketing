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
}