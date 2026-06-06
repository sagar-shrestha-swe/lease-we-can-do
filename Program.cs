using RealEstateApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register the HttpClient specifically for our scraping and geolocation crawler proxy
builder.Services.AddHttpClient<IPropertyService, PropertyService>(client =>
{
    // Point this to your hosted geolocation microservice
    var scraperUrl = builder.Configuration["RealEstateScraper:BaseUrl"] ?? "https://ais-dev-o6mtvevkgu7lbliqqhnwv5-420451861441.asia-southeast1.run.app";
    client.BaseAddress = new Uri(scraperUrl);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// Configure standard CORS policy to handle interactive frontends
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.Run();
