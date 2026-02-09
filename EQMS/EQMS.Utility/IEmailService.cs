using EQMS.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Utility
{
    public interface IEmailService
    {
        Task SendEmailAsync(EmailConfiguration mailRequest);
        string BodyReader(EmailConfiguration emailConfiguration,string Path);
    }
}
