using Microsoft.Extensions.FileProviders;
using StudentApi.Data;

var builder = WebApplication.CreateBuilder(args);

// --- 1. DEFINE CORS POLICY NAME ---
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";


// --- 2. ADD CORS SERVICE ---
// This registers the CORS services and defines a policy to allow requests
// specifically from your front-end application's URL.
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.WithOrigins("https://localhost:44370") // Your front-end URL
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});


// Add services to the container
builder.Services.AddControllers()
    .AddNewtonsoftJson();
builder.Services.AddScoped<SqlDataAccess>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseStaticFiles();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(builder.Environment.ContentRootPath, "wwwroot/images")),
    RequestPath = "/images"
});
app.UseHttpsRedirection();
app.UseStaticFiles();


app.UseCors(MyAllowSpecificOrigins);

app.UseAuthorization();

app.MapControllers();

app.Run();