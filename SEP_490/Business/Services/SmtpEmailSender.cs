using Business.IServices;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly IConfiguration _cfg;
        public SmtpEmailSender(IConfiguration cfg) => _cfg = cfg;

        public async Task SendAsync(string to, string subject, string htmlBody)
        {
            // Đọc config
            var host = _cfg["Smtp:Host"] ?? "smtp.gmail.com";
            var port = int.TryParse(_cfg["Smtp:Port"], out var p) ? p : 587;
            var enableSsl = bool.TryParse(_cfg["Smtp:EnableSsl"], out var ssl) ? ssl : true;
            var user = _cfg["Smtp:User"]!;
            var pass = _cfg["Smtp:Password"]!;
            var fromAddress = _cfg["Smtp:FromAddress"] ?? _cfg["Smtp:From"] ?? user;
            var fromName = _cfg["Smtp:FromName"] ?? "ClubManagement";

            // Tạo địa chỉ From/To đúng chuẩn
            var from = new MailAddress(fromAddress, fromName);
            var toAddr = new MailAddress(to); // sẽ throw nếu 'to' không hợp lệ

            using var msg = new MailMessage
            {
                From = from,
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };
            msg.To.Add(toAddr);

            using var smtp = new SmtpClient(host, port)
            {
                EnableSsl = enableSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(user, pass)
            };

            await smtp.SendMailAsync(msg);
        }
    }
}
