var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

const string PoliticaVue = "PermitirVue";

builder.Services.AddCors(options =>
{
    options.AddPolicy(PoliticaVue, policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Solicitudes API v1");
    });
}

app.UseHttpsRedirection();

app.UseCors(PoliticaVue);

app.UseAuthorization();

app.MapControllers();

app.Run();
