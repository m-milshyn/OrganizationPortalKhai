using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OrganizationPortal.Api.Controllers;
using OrganizationPortal.Api.Data;

namespace OrganizationPortal.Api.Tests;

public class ApiWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        var apiContentRoot = Path.GetDirectoryName(typeof(AuthController).Assembly.Location)
                             ?? AppContext.BaseDirectory;
        builder.UseContentRoot(apiContentRoot);

        builder.ConfigureServices(services =>
        {
            foreach (var d in services.ToList())
            {
                if (d.ServiceType == typeof(DbContextOptions<OrganizationDbContext>) ||
                    d.ServiceType == typeof(OrganizationDbContext))
                    services.Remove(d);
            }

            services.AddDbContext<OrganizationDbContext>(options =>
                options.UseInMemoryDatabase("OrganizationPortalTests"));
        });
    }
}
