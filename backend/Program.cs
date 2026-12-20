using GamingBlog.Api.Services;

var builder = WebApplication.CreateBuilder(args);

const string angularDevCors = "AngularDevCors";

builder.Services.AddCors(options =>
    options.AddPolicy(angularDevCors, policy =>
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .WithOrigins("http://localhost:4200", "https://localhost:4200")));

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IGamingCatalogService, GamingCatalogService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors(angularDevCors);
app.UseAuthorization();

app.MapGet("/", () => Results.Ok(new
{
    name = "Gaming Blog API",
    version = "1.0.0",
    docs = "/openapi/v1.json"
}));

app.MapControllers();

app.Run();
