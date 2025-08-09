using EnvioCorreoSeguros.Interfaces;
using System.Net;
using System.Net.Mail;

namespace EnvioCorreoSeguros.Servicios
{
    public class emailSvs : Iemail
    {
        private readonly IConfiguration configuration;

        public emailSvs(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public async Task EnviarEmail(string nombre, string numero)
        {
            var emailEmisor = configuration.GetValue<string>("CONFIGURACIONES_EMAIL:EMAIL");
            var password = configuration.GetValue<string>("CONFIGURACIONES_EMAIL:PASSWORD");
            var host = configuration.GetValue<string>("CONFIGURACIONES_EMAIL:HOST");
            var puerto = configuration.GetValue<int>("CONFIGURACIONES_EMAIL:PUERTO");
            var emailReceptor = configuration.GetValue<string>("CONFIGURACIONES_EMAIL:EMAILReceptor");
            string tema = "Cliente Prospecto";
            string body = $"El nombre del posible cliente es: {nombre} \nSu numero telefonico es: {numero}";
            var smtpCliente = new SmtpClient(host, puerto);
            smtpCliente.EnableSsl = true;
            smtpCliente.UseDefaultCredentials = false;

            smtpCliente.Credentials = new NetworkCredential(emailEmisor, password);
            var mensaje = new MailMessage(emailEmisor, emailReceptor, tema, body);
            await smtpCliente.SendMailAsync(mensaje);

        }
    }
}
