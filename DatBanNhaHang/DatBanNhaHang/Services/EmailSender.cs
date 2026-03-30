namespace DatBanNhaHang.Services
{
    using Microsoft.AspNetCore.Identity.UI.Services;
    using System.Net;
    using System.Net.Mail;
    using System.Threading.Tasks;

    public class EmailSender : IEmailSender
    {
        private readonly string _smtpServer = "smtp.gmail.com";  // Thay đổi nếu dùng SMTP khác
        private readonly int _smtpPort = 587;
        private readonly string _smtpUsername = "your-email@gmail.com";  // Thay bằng email thật
        private readonly string _smtpPassword = "your-email-password";  // Thay bằng mật khẩu ứng dụng

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            using var client = new SmtpClient(_smtpServer, _smtpPort)
            {
                Credentials = new NetworkCredential(_smtpUsername, _smtpPassword),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_smtpUsername, "Chilling Restaurant"),
                Subject = subject,
                Body = htmlMessage,
                IsBodyHtml = true
            };
            mailMessage.To.Add(email);

            await client.SendMailAsync(mailMessage);
        }
    }
}
