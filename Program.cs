using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using ProductList.Models;
using Microsoft.AspNetCore.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<IApiKeyValidation,ApiKeyValidation>();                //Add transient for ApiKey validation
builder.Services.AddScoped<ApiKeyAuthFilter>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null; 
        // Pretty-prints the JSON response
        options.JsonSerializerOptions.WriteIndented = true; 
    });

// builder.Services.AddOpenApi();

//Modify the AddOpenApi service to match the key, value from Authentication

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        
        document.Components ??= new OpenApiComponents();
        
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        
        var scheme = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            Name = "x-api-key",             
            In = ParameterLocation.Header,  
           
        };

        
        document.Components.SecuritySchemes.TryAdd("ApiKeyAuth", scheme);

        
        document.Security ??= new List<OpenApiSecurityRequirement>();
        
        var requirement = new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("ApiKeyAuth", document)] = new List<string>()
        };
        
        document.Security.Add(requirement);

        return Task.CompletedTask;
    });
});



builder.Services.AddDbContext<AppDbContext>();

builder.Services.AddCors(options => {
    options.AddDefaultPolicy(policy => {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});


var app = builder.Build();

app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // app.MapScalarApiReference();
}


//Add for Api Key,Value Authentication Field
app.MapScalarApiReference(options => 
{
    options.AddPreferredSecuritySchemes("ApiKeyAuth") 
           .AddApiKeyAuthentication("ApiKeyAuth", apiKey => 
           {
               
               apiKey.Name = "x-api-key";               
               apiKey.Value = ""; 
           });
});




if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.MapControllers();

app.Run();