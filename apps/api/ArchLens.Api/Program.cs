using ArchLens.Infrastructure.DependencyInjection;
using ArchLens.Application.Health;
using ArchLens.Application.Systems;
using ArchLens.Contracts.Systems;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddInfrastructure();
builder.Services.AddCors(options =>
{
    options.AddPolicy("web", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("web");

app.MapGet("/health", () => Results.Ok(GetHealth.Execute()));

app.MapPost("/systems", (
    CreateSystem useCase,
    CreateSystemRequest request
) =>
{
    var result = useCase.Execute(request);
    return Results.Created($"/systems/{result.Id}", result);
});

app.MapGet("/systems", (GetSystems useCase) =>
{
    return Results.Ok(useCase.Execute());
});
app.Run();

