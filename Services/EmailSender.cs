using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MailKit.Net.Smtp;

namespace JobPortal.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;

        public EmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string email , string subject , string htmlMessage)
        {
            var emailToSend = new MimeMessage();
            emailToSend.From.Add(new MailboxAddress(_configuration["MailSettings:DisplayName"] , _configuration["MailSettings:Mail"]));
            emailToSend.To.Add(MailboxAddress.Parse(email));
            emailToSend.Subject = subject;
            var builder = new BodyBuilder
            {
                HtmlBody = htmlMessage
            };
            emailToSend.Body = builder.ToMessageBody();

            //using var smtp = new MailKit.Net.Smtp.SmtpClient();
            //smtp.Connect(_configuration["MailSettings:Host"] , int.Parse(_configuration["MailSettings:Port"]) , MailKit.Security.SecureSocketOptions.StartTls);
            //smtp.Authenticate(_configuration["MailSettings:Mail"] , _configuration["MailSettings:Password"]);
            //await smtp.SendAsync(emailToSend);
            //smtp.Disconnect(true);
        }
    }
}
