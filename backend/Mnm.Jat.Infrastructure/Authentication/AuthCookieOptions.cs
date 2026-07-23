namespace Mnm.Jat.Infrastructure.Authentication
{
        public class AuthCookieOptions
        {
                public const string SectionName = "AuthCookie";
                public string Name { get; set; } = String.Empty;
                public int ExpiryDays { get; set; }
        }
}