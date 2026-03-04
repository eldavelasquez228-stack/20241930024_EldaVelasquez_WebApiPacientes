using _20241930024_EldaVelasquez_WebApiPacientes.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSingleton<IPacienteDomainService, PacienteDomainService>();
builder.Services.AddSingleton<IPacienteAppService, PacienteAppService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();