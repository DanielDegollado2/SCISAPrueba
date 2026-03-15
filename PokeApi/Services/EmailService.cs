using System.Net;
using System.Net.Mail;
using System.Text.Json;

namespace PokeApi.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;
        public EmailService(HttpClient httpClient, IConfiguration config)
        {
            _config = config;
        }

        // Servicio para enviar correos usando Smtp
        public async Task SendEmail(string toEmail, string subject, byte[] attachedFile, string attachedFileName)
        {
            // Configuración de Smtp Client
            var host = _config["Smtp:Host"];
            var port = int.Parse(_config["Smtp:Port"]);
            var email = _config["Smtp:Email"];
            var password = _config["Smtp:Password"];
            var body = "Adjunto excel con información de los Pokémon";

            using var client = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(email, password),
                EnableSsl = true
            };

            //Creación de mensaje
            var message = new MailMessage(email, toEmail, subject, body);

            if (attachedFile != null)
            {
                var stream = new MemoryStream(attachedFile);
                message.Attachments.Add(new Attachment(stream, attachedFileName, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"));
            }

            // Envió de correo
            await client.SendMailAsync(message);
        }
    }
}
