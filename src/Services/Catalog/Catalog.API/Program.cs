var builder = WebApplication.CreateBuilder(args);
 // Add services to container
 builder.Services.AddCarter();
builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssembly(typeof(Program).Assembly);
});
var app = builder.Build();

builder.Services.AddMarten(opts =>
{
    opts.Connection(builder.Configuration.GetConnectionString("Database")!);
}).UseLightweightSessions();
// COnfigure the https request pipeline
app.MapCarter();
app.Run();
