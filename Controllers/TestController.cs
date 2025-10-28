using Microsoft.AspNetCore.Mvc;

namespace APIdotnet.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { 
            message = "¡Hola desde Docker y .NET!",
            timestamp = DateTime.Now,
            framework = ".NET 9.0",
            status = "Funcionando perfectamente 🚀"
        });
    }

    [HttpGet("saludo/{nombre}")]
    public IActionResult GetSaludo(string nombre)
    {
        return Ok(new {
            saludo = $"¡Hola {nombre}!",
            fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            servidor = "API en Docker"
        });
    }

    [HttpGet("info")]
    public IActionResult GetInfo()
    {
        return Ok(new {
            proyecto = "APIdotnet",
            version = "1.0",
            entorno = "Docker Container",
            descripcion = "API simple creada con .NET y Docker"
        });
    }
}
