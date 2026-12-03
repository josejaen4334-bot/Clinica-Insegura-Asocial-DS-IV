using CajaInseguraAsocial;
using CajaInseguraAsocial.Clinica.Citas_;
using CajaInseguraAsocial.Clinica.Consultas;
using CajaInseguraAsocial.Clinica.Facturas;
using CajaInseguraAsocial.Clinica.Medico;
using CajaInseguraAsocial.Clinica.Usuarios;
using CajaInseguraAsocial.ConexionBd;
using Clinica.Medico;

var builder = WebApplication.CreateBuilder(args);

// Servicios para Swagger (probar la API desde el navegador)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ConexionBd>();
builder.Services.AddScoped<MedicoDatos>();
builder.Services.AddScoped<PacienteDatos>();   
builder.Services.AddScoped<EmpleadoDatos>();
builder.Services.AddScoped<ConsultasDatos>();
builder.Services.AddScoped<CitasDatos>();
builder.Services.AddScoped<FacturaDatos>();
builder.Services.AddScoped<UsuariosDatos>();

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
app.MapEmpleados();
app.MapConsultas(); 
app.MapCitas();
app.MapFacturas();
app.MapUsuarios();
app.Run();