using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using YourProject.Filters;
using YourProject.Middleware;
using static AdjustmentDialogs.Adjusment;
using static EnergyAnalysis.EAnalysisDetails;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        // Add services to the container.
        builder.Services.AddControllers(options => {
            options.Filters.Add<ValidateModelAttribute>();
        })
           .AddJsonOptions(options =>
           {
               options.JsonSerializerOptions.NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals;
            
           })
       
        .ConfigureApiBehaviorOptions(options =>
          {
              options.SuppressModelStateInvalidFilter = true;
          });



        builder.Services.AddHttpClient();  // Register HttpClientFactory
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // ✅ Add CORS policy
        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.WithOrigins("http://localhost:5000") // frontend origin
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
        });



        // Configure the WebHost to listen on both HTTP and HTTPS
        if (builder.Environment.IsProduction())
        {
            builder.WebHost.UseUrls("http://0.0.0.0:5001");
        }
        else
        {
            builder.WebHost.UseUrls("http://localhost:5133");
        }
     

        var app = builder.Build();


        app.UseMiddleware<RequestValidationMiddleware>();

        //app.Environment.IsProduction() ||
        if (app.Environment.IsDevelopment())
        {
            app.UseHttpsRedirection();
        }

        app.UseSwagger();
        app.UseSwaggerUI();



        app.UseCors();

        app.UseAuthorization();

        app.MapControllers(); // Enable attribute routing for your API controllers

        app.Run();
    }
}