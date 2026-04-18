using Microsoft.AspNetCore.Mvc;
using DescuentosService.Services;

namespace DescuentosService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DescuentosController : ControllerBase
    {
        private readonly MotorDescuentos _motor;

        public DescuentosController()
        {
            _motor = new MotorDescuentos();
        }

        [HttpGet]
        public IActionResult Calcular(string tipoUsuario, decimal precio)
        {
            var resultado = _motor.CalcularDescuento(tipoUsuario, precio);
            return Ok(resultado);
        }
    }
}