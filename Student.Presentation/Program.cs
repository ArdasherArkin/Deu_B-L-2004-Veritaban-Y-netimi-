using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudentApp.Infrastructure;

var services = new ServiceCollection();

services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        "Server=localhost;Database=DeuStudentDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"));

var provider = services.BuildServiceProvider();

Console.WriteLine("DI configured");