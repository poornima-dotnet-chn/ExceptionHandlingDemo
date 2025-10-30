using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// ✅ Enable Swagger for API documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ✅ Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    // In Development: show developer error page
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    // In Production: use built-in exception handler
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

// ✅ Global error-handling endpoint
app.Map("/error", (HttpContext httpContext) =>
{
    var exceptionHandlerFeature = httpContext.Features.Get<IExceptionHandlerFeature>();
    var exception = exceptionHandlerFeature?.Error;

    httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
    return Results.Problem(
        title: "An unexpected error occurred.",
        detail: exception?.Message
    );
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
