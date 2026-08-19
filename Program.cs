using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using IKCO.AfterSales.EntityFrameworkCore;
using Volo.Abp;

var builder = WebApplication.CreateBuilder(args);

// Add ABP services
builder.Host.AddAbp<AfterSalesWebModule>();

// Add DbContext
var connectionString = builder.Configuration.GetConnectionString(AfterSalesDbProperties.ConnectionStringName)
    ?? throw new InvalidOperationException("Connection string 'Default' not found.");

builder.Services.AddDbContext<AfterSalesDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Apply migrations on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AfterSalesDbContext>();
    db.Database.Migrate();
}

app.Run();
