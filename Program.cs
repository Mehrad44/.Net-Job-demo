using TickerQ.Caching.StackExchangeRedis.DependencyInjection;
using TickerQ.Dashboard.DependencyInjection;
using TickerQ.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddTickerQ(opt =>
{
    opt.AddStackExchangeRedis(rf =>
    {
        rf.Configuration = "localhost:6379";
        rf.InstanceName = "test";
    });
    opt.AddDashboard(dashbord =>
    {
        dashbord.SetBasePath("/admin/tickerq");
        dashbord.WithBasicAuth("admin", "secret");
    });
});


var app = builder.Build();

app.UseTickerQ();

app.MapGet("/", () => "Hello World!");

app.Run();
