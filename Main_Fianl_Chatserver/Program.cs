using Main_Fianl_Chatserver;
using Main_Fianl_Chatserver.Data;
using Main_Fianl_Chatserver.Hubs;
using Microsoft.EntityFrameworkCore;




var builder = WebApplication.CreateBuilder(args);

// Force port 5000
//builder.WebHost.UseUrls("https://win8117.site4now.net:8172/MsDeploy.axd?site=aniketkoli-001-site1");
// Force port 5000
builder.WebHost.UseUrls("http://localhost:5000");


// Services
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(p =>
        p.AllowAnyHeader()
         .AllowAnyMethod()
         .AllowAnyOrigin());
});

builder.Services.AddSignalR();
builder.Services.AddControllers();

// ✅ Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// DbContext
//builder.Services.AddDbContext<ChatDbContext>(options =>
//{
//    var cs = builder.Configuration.GetConnectionString("DefaultConnection");
//    options.UseSqlServer(cs);
//});
builder.Services.AddDbContext<ChatDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 36)),
        mySqlOptions => mySqlOptions.EnableRetryOnFailure()
    ));


//builder.Services.AddDbContext<ChatDbContext>(options =>
//{
//    var cs = builder.Configuration.GetConnectionString("DefaultConnection");
//    options.UseMySql(cs, ServerVersion.AutoDetect(cs));
//});
// Program.cs मध्ये हे अपडेट करा
builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = true;
    options.MaximumReceiveMessageSize = 1024 * 1024; // 1MB पर्यंत मेसेज साईज वाढवली
});

var app = builder.Build();

// Middleware
app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();

// ✅ Swagger middleware (IMPORTANT: before fallback)
app.UseSwagger();
app.UseSwaggerUI();

app.UseRouting();
app.UseAuthorization();

// Endpoints
app.MapControllers();                 // API
app.MapHub<ChatHub>("/chat");          // SignalR
app.MapFallbackToFile("index.html");   // UI fallback (ALWAYS LAST)

app.Run();
