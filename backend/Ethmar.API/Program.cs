using Ethmar.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddEthmarPersistence(builder.Configuration);
builder.Services.AddSaayRepositories();
builder.Services.AddSaayServices();

var app = builder.Build();

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("EthmarCorsPolicy");

app.UseAuthorization();

app.MapControllers();

app.Run();