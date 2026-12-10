using System.Net;
using System.Net.Mail;

namespace RestaurantFinderCore.Services
{
    //Migrated from Gelp Project 2 EmailManager.cs
    public class EmailService
    {
        private readonly IConfiguration configuration;

        public EmailService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public async Task SendEmail(
            string recipientEmail, string subject, string body)
        {
            using MailMessage message = new MailMessage();

            message.From = new MailAddress(configuration["Email:From"]!);

            message.To.Add(recipientEmail);
            message.Subject = subject;
            message.Body = body;
            using SmtpClient client = new SmtpClient(
                configuration["Email:Host"]!,
                configuration.GetValue<int>("Email:Port", 587));

            client.EnableSsl = configuration.GetValue<bool>("Email:EnableSsl", true);
            client.DeliveryMethod = SmtpDeliveryMethod.Network;

            if (!string.IsNullOrWhiteSpace(configuration["Email:Username"]))
            {
                client.Credentials = new NetworkCredential(
                    configuration["Email:Username"],
                    configuration["Email:Password"]);
            }

            await client.SendMailAsync(message);
        }
    }
}