using WebApplication3.Interfaces;
using WebApplication3.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<ICourseService, CourseService>();


var app = builder.Build();
app.MapGet("/", () => "Hello World!");
app.MapControllers();


app.Run();