using Cyrp.Core.Interfaces;
using Cyrp.Infrastructure.OpenAI;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

// Usado apenas em classes que utilizam HttpClients
//builder.Services.AddHttpClient<IAudioAnalysisService, OpenAIService>(); 

// A classe passa a usar IChatClient sendo agora Scoped
builder.Services.AddScoped<IAudioAnalysisService, OpenAIService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(u => u.SerializeAsV2 = true);
    app.UseSwaggerUI();
}

app.MapControllers();
app.UseHttpsRedirection();
app.Run();