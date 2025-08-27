using Microsoft.AspNetCore.Http.Connections;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.OpenApi.Models;
using websocketbackend.Models;
using websocketbackend.Services;
using websocketbackend.Sockets;

var builder = WebApplication.CreateBuilder(args);

// builder.Host.ConfigureServices(services =>
//                     services.AddHostedService<ApplicationService>());


builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Web Sohbet API V1"
    });
});

builder.Services.AddSignalR();

// builder.Services.AddSingleton<ICustomServiceStarter, ApplicationService>();

builder.Services.AddHttpContextAccessor();

builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("Connection"));
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            });
// builder.Services.AddDbContext<FirstDbContext>(options =>
//             {
//                 options.UseSqlServer(builder.Configuration.GetConnectionString("Connection"));
//                 options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
//             });
// builder.Services.AddDbContext<SecondDbContext>(options =>
//             {
//                 options.UseSqlServer(builder.Configuration.GetConnectionString("Connection"));
//                 options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
//             });
// builder.Services.AddDbContext<ThirdDbContext>(options =>
//             {
//                 options.UseSqlServer(builder.Configuration.GetConnectionString("Connection"));
//                 options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
//             });

var app = builder.Build();

app.UseCors(x => x
          .AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader());

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    //c.RoutePrefix = string.Empty;
});

var env = app.Environment;

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
               Path.Combine(builder.Environment.ContentRootPath, "Content/Images")),
    RequestPath = "/images"
});

app.MapControllers();

app.MapHub<RoomHub>("/websohbet/room", options =>
        {
            options.Transports =
                HttpTransportType.WebSockets |
                HttpTransportType.LongPolling;
        });


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
