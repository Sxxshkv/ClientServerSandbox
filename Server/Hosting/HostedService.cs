using Microsoft.AspNetCore.Builder;

namespace Common.Hosting
{
    public static class HostedService
    {
        public static void Run(string[] args, Action<WebApplicationBuilder> configure, Action<WebApplication> setup)
        {
            SetupWorkingDir();

            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            builder.AddServiceDefaults(args);

            configure?.Invoke(builder);

            WebApplication app = builder.Build();

            RegisterNetworkConnectionHandlers(app);

            setup?.Invoke(app);

            if (app.Services.GetRequiredService<HttpOptions>().useHttpsRedirection)
            {
                app.UseHttpsRedirection();
            }

            HealthCheckHandlers.Add(app);

            var logger = app.Services.GetRequiredService<Logger>();

            try
            {
                app.Run();
            }
            catch (Exception exception)
            {
                logger.Log(Severity.Error, exception);
            }

            logger.Log(Severity.Info, "Server shutdown");
        }

        static void SetupWorkingDir()
        {
            var currentAssembly = Assembly.GetEntryAssembly()!;
            string exeDir = Path.GetDirectoryName(currentAssembly.Location)!;
            Directory.SetCurrentDirectory(exeDir);
        }

        static void RegisterNetworkConnectionHandlers(WebApplication app)
        {
            var network = app.Services.GetRequiredService<INetwork>();

            foreach (IConnectionHandler connectionHandler in app.Services.GetServices<IConnectionHandler>())
            {
                network.AddConnectionHandler(connectionHandler);
            }

            network.Start();
        }
}
