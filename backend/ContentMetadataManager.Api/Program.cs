using CMM.Data;
using CMM.Data.Data;
using CMM.Domain.Services;
using CMM.Domain.Utils;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// MVC controllers
builder.Services.AddControllers();

// Swagger/OpenAPI — handy for manually exercising the API and for the video demo
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core, backed by the InMemory provider. Using a fixed database name is
// important: it's what makes data persist across requests within the same run.
builder.Services.AddDbContext<DataContext>(options =>
    options.UseInMemoryDatabase("ContentItemsDb"));

builder.Services.AddScoped<IContentItemService, ContentItemService>();

// CORS: allows the Angular dev server (localhost:4200) to call this API.
const string AngularDevCorsPolicy = "AngularDevCorsPolicy";
builder.Services.AddCors(options =>
{
    options.AddPolicy(AngularDevCorsPolicy, policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(AngularDevCorsPolicy);

// Seed the in-memory store once at startup.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DataContext>();
    SeedData.Seed(db);
}

app.UseAuthorization();
app.MapControllers();

app.Run();
