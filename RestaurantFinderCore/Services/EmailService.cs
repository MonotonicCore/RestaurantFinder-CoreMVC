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

            message.From = new MailAddress(
                configuration["Email:From"]!);

            message.To.Add(recipientEmail);
            message.Subject = subject;
            message.Body = body;

            using SmtpClient client = new SmtpClient(
                "smtp.temple.edu", 25);

            client.DeliveryMethod = SmtpDeliveryMethod.Network;

            await client.SendMailAsync(message);
        }
    }
}