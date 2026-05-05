using EvolveDb;
using ExamsApplication.Domain.Models;
using ExamsApplication.Repository;
using ExamsApplication.Repository.Implementations;
using ExamsApplication.Repository.Interfaces;
using ExamsApplication.Service.Implementation;
using ExamsApplication.Service.Interface;
using ExamsApplication.Web.Mapper;
using ExamsApplication.Web.Middleware;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                       throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlite(connectionString);
    options.UseLazyLoadingProxies();
});

builder.Services.AddIdentity<ExamsApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

builder.Services.AddScoped<IExamSlotService, ExamSlotService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IExamAttemptService, ExamAttemptService>();
builder.Services.AddScoped<ITeachesService, TeachesService>();

builder.Services.AddScoped<ExamSlotMapperService>();
builder.Services.AddScoped<CourseMapperService>();
builder.Services.AddScoped<ExamAttemptMapperService>();
builder.Services.AddScoped<TeachesMapperService>();

builder.Services.AddMemoryCache();
builder.Services.AddScoped<IQuestionService, QuestionService>();
builder.Services.Configure<ExternalApiSettings>(
    
    builder.Configuration.GetSection("ExternalApi"));
builder.Services.AddHttpClient<QuestionApiClient>((sp, client) =>
{
    var settings = sp.GetRequiredService<IOptions<ExternalApiSettings>>().Value;
    client.BaseAddress = new Uri(settings.BaseUrl);
});
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("fixed", opt =>
    {
        opt.PermitLimit = 5; 
        opt.Window = TimeSpan.FromMinutes(1); 
        opt.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 2;
    });
});
builder.Services.AddControllersWithViews();

using var loggerFactory = LoggerFactory.Create(logging =>
{
    logging.AddConsole();
    logging.AddDebug();
});

var logger = loggerFactory.CreateLogger("Evolve");

try
{
    using var cnx = new SqliteConnection(connectionString);

    var evolve = new Evolve(cnx, msg => logger.LogInformation(msg))
    {
        Locations = new[] { "Database/Migrations" },
        IsEraseDisabled = true
    };

    evolve.Migrate();
}
catch (Exception ex)
{
    logger.LogCritical(ex, "Database migration failed.");
    throw;
}

var app = builder.Build();
app.UseMiddleware<ApiKeyMiddleware>();
app.UseRateLimiter();
app.MapControllers();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.Run();