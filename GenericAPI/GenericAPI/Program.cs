using Microsoft.AspNetCore.HttpLogging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddHttpLogging(logging =>
{
    logging.LoggingFields = HttpLoggingFields.All;
    logging.RequestHeaders.Add("jwt-assertion");
    logging.RequestHeaders.Add("X-Signicat-Signature");
    logging.RequestBodyLogLimit = 4096;
    logging.ResponseBodyLogLimit = 4096;
});

var app = builder.Build();


app.UseHttpLogging();

app.UseMiddleware<GenericAPI.Middleware.AuthorizationMiddleware>();

app.UseHttpsRedirection()
    .UseForwardedHeaders()
    .UseRouting()
    .UseAuthentication()
    .UseAuthorization()
    .UseCors();

app.MapControllers();

app.Run();
