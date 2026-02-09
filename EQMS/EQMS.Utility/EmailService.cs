using EQMS.Domain.Common;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace EQMS.Utility
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogError _logger;

        public EmailService(IConfiguration configuration, ILogError logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public string BodyReader(EmailConfiguration emailConfiguration, string Path)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Path))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Title}", emailConfiguration.Title);

            body = body.Replace("{UserName}", emailConfiguration.ToEmail);
            body = body.Replace("{Password}", emailConfiguration.EmailBody_Password);
            body = body.Replace("{PageLink}", emailConfiguration.EmailBody_PageLink);
            body = body.Replace("{PageBody}", emailConfiguration.EmailBody);
            return body;
        }
        public async Task SendEmailAsync(EmailConfiguration mailRequest)
        {
            mailRequest.From = "eqms@squaregroup.com";
            mailRequest.Host = "172.16.128.40";
            mailRequest.Port = 587;
            mailRequest.Password = "SQ!#$7654#";
            mailRequest.UserName = "Electronic Quality Management System";
            var email = new MimeMessage();

            email.Sender = MailboxAddress.Parse(mailRequest.From);
            foreach (var mail in mailRequest.ToEmail.Split(";"))
            {
                if (!string.IsNullOrEmpty(mail.Trim()))
                {
                    email.To.Add(MailboxAddress.Parse(mail));
                }
            }

            if (!string.IsNullOrEmpty(mailRequest.CC))
            {
                foreach (var cc in mailRequest.CC.Split(";"))
                {
                    if (!string.IsNullOrEmpty(cc.Trim()))
                    {
                        email.Cc.Add(MailboxAddress.Parse(cc));
                    }
                }
            }

            email.Subject = mailRequest.Subject;
            var builder = new BodyBuilder();
            if (mailRequest.Attachments != null)
            {
                byte[] fileBytes;
                foreach (var file in mailRequest.Attachments)
                {
                    if (file.Length > 0)
                    {
                        using (var ms = new MemoryStream())
                        {
                            file.CopyTo(ms);
                            fileBytes = ms.ToArray();
                        }
                        builder.Attachments.Add(file.FileName, fileBytes, ContentType.Parse(file.ContentType));
                    }
                }
            }
            builder.HtmlBody = mailRequest.Body;
            email.Body = builder.ToMessageBody();

            try
            {
                using var smtp = new SmtpClient();
                smtp.Connect(mailRequest.Host, mailRequest.Port, SecureSocketOptions.None);
                smtp.Authenticate(mailRequest.From, mailRequest.Password);
                await smtp.SendAsync(email);
                smtp.Disconnect(true);
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                throw new Exception("Cannot not send mail");
            }
        }


    }
}
