var builder = WebApplication.CreateBuilder(args);
 // Add services to container
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
// COnfigure the https request pipeline
app.Run();
