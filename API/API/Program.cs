
using API.Interfaces;
using API.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//INYECCION DE DEPENDENCIAS
builder.Services.AddTransient<IProducto, RepositoryProducto>();
builder.Services.AddTransient<IPersonal, RepositoryPersonal>();
builder.Services.AddTransient<IVenta, RepositoryVenta>();
builder.Services.AddTransient<ICliente, RepositoryCliente>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
