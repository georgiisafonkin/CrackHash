using Manager.Application.Services;
using Manager.Domain.Repositories;
using Manager.Infrastructure.Repositories;
using Manager.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register dependencies
builder.Services.AddSingleton<ICrackRequestRepository, InMemoryCrackRequestRepository>();
builder.Services.AddScoped<ICrackHashService, CrackHashService>();
builder.Services.AddHttpClient<IWorkerClient, WorkerClient>();

//CORS
var corsPolicy = "AllowFrontend";
builder.Services.AddCors(options =>
{
    options.AddPolicy(corsPolicy, policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.UseCors("AllowFrontend");

app.Run();
