using AssessmentWebAPI.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAssessmentSPA",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});
builder.Services.AddControllers();
builder.Services.AddDbContext<MasterContext>(options =>
    options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB"));
var app = builder.Build();
app.UseCors("AllowAssessmentSPA");
app.MapControllers();
app.UseHttpsRedirection();

app.Run();