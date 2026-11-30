using CajaInseguraAsocial;
using CajaInseguraAsocial.Clinica.Medico;
using CajaInseguraAsocial.ConexionBd;
using Clinica.Medico;

var builder = WebApplication.CreateBuilder(args);

// Servicios para Swagger (probar la API desde el navegador)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ConexionBd>();
builder.Services.AddScoped<MedicoDatos>();
builder.Services.AddScoped<PacienteDatos>();    

var app = builder.Build();

// En desarrollo, habilitamos Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



app.UseHttpsRedirection();
app.MapMedicos();
app.MapPacientes();
app.Run();