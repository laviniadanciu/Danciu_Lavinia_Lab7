
using Microsoft.EntityFrameworkCore;
using Danciu_Lavinia_Lab2.Data;
var builder = WebApplication.CreateBuilder(args);
// Add services to the container. 
builder.Services.AddDbContext<Danciu_Lavinia_Lab2Context>(options =>

options.UseSqlServer(builder.Configuration.GetConnectionString("Danciu_Lavinia_Lab2Context")));

builder.Services.AddGrpc();

var app = builder.Build();

// Configure the HTTP request pipeline. 
app.MapGrpcService<GrpcCRUDService>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client");


app.Run();
