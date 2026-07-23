namespace Mnm.Jat.Infrastructure.Cors
{
        public class CorsOptions
        {
                public const string SectionName = "Cors";

                public string PolicyName { get; set; } = "";
                public string[] AllowedOrigins { get; set; } = Array.Empty<string>();
        }
}