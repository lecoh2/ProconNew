namespace ProconApp.Configurations
{
    public class CorsConfiguration
    {
        public static string PolicyName = "DefautPolicy";
        public static void Configure(IServiceCollection services)
        {
            services.AddCors(cfg => cfg.AddPolicy(PolicyName,
                builder =>
                {
                    builder.WithOrigins("http://localhost:4200")
                    .AllowAnyMethod()
                    .AllowAnyHeader();
                }));
        }
    }
}
