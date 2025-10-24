using System;
using System.Windows;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using MeterCalibDesk.Data;
using MeterCalibDesk.Data.Repositories;

namespace MeterCalibDesk.UI;

public partial class App : Application
{
    private IHost? _host;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _host = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration((ctx, cfg) =>
            {
                cfg.SetBasePath(AppContext.BaseDirectory);
                cfg.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            })
            .ConfigureServices((ctx, services) =>
            {
                var useInMem = ctx.Configuration.GetSection("Database").GetValue<bool>("UseInMemoryDatabase", true);
                if (useInMem)
                {
                    services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("MeterCalibDesk"));
                    services.AddSingleton<IMeterRepository, InMemoryMeterRepository>();
                }
                else
                {
                    var conn = ctx.Configuration.GetSection("Database:SqlServer:ConnectionString").Get<string>()
                               ?? "Server=(localdb)\\MSSQLLocalDB;Database=MeterCalibDesk;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
                    services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(conn));
                    services.AddScoped<IMeterRepository, EfMeterRepository>();
                }

                services.AddSingleton<MainViewModel>();
                services.AddSingleton<MainWindow>();
            })
            .Build();

        using (var scope = _host.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();
        }

        var window = _host.Services.GetRequiredService<MainWindow>();
        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _host?.Dispose();
        base.OnExit(e);
    }
}
