using EnvioCorreoSeguros.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EnvioCorreoSeguros.Controllers
{
    [Route("api/emails")]
    [ApiController]
    public class SendEmailController : ControllerBase
    {
        private readonly Iemail iemail;

        public SendEmailController(Iemail iemail)
        {
            this.iemail = iemail;
        }
        [HttpPost]
        public async Task<ActionResult> SendEmail(string nombre, string numero)
        {
            try
            {
                await iemail.EnviarEmail(nombre, numero);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
