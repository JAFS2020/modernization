using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using School.Api.Data;
using School.Api.Grades;
using School.Api.Reports;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(server =>
{
    server.AddServerHeader = false;
    server.Limits.MaxRequestBodySize = 64 * 1024;
});
builder.Services.AddDbContext<SchoolContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("School"),
    sql => sql.EnableRetryOnFailure()));
builder.Services.Configure<RouteHandlerOptions>(routes => routes.ThrowOnBadRequest = false);
// Numbers are only numbers, so the TypeScript types stay simple.
builder.Services.ConfigureHttpJsonOptions(json => json.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);
builder.Services.AddValidation();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, _, _) =>
{
    document.Info = new() { Title = "School", Version = "1.0" };
    document.Servers = null;
    return Task.CompletedTask;
}));

// There is no login yet, so the API refuses to run where real people could reach it.
if (!builder.Environment.IsDevelopment())
{
    throw new InvalidOperationException("Connect an identity provider before running outside development.");
}

var app = builder.Build();
app.UseExceptionHandler();
app.MapOpenApi();
app.MapGrades();
app.MapReports();
app.Run();
