using System;
using System.Collections.Generic;
using System.Text;

namespace Mnm.Jat.Infrastructure.Authentication
{
    public class JwtOptions
    {
        public const string SectionName = "Jwt";

        public string Key { get; set; } = string.Empty;
        public string Issuer { get; set; } = String.Empty;
        public string Audience { get; set; } = String.Empty;
        public int ExpiryInDays { get; set; }
    }
}
