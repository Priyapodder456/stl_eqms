using System;
using System.Collections.Generic;
using System.Text;

namespace EQMS.Domain.ViewModels.Security
{
    public class Login
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }

        public bool RememberMe { get; set; }
    }
}
