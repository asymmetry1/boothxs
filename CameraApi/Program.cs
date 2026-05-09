var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<CameraService>();
builder.Services.AddCors();

var app = builder.Build();

app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

// POC
app.MapGet("/camera", (CameraService camera) => 
{
  try
  {
      var path = camera.TakePicture();
      return Results.Ok(new { message = "Taking Picture...", folder = path});
  }
  catch (Exception ex)
  {
    return Results.Problem(ex.Message);
  }
});

app.Run();


