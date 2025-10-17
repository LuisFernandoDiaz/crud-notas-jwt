using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ProyectoCalendariBlockNote.Custom;
using ProyectoCalendariBlockNote.Models;
using ProyectoCalendariBlockNote.Servicios;
using ProyectoCalendariBlockNote.Servicios.ServiciosIMPL;
using System;
using ProyectoCalendariBlockNote.Controllers;

var builder = WebApplication.CreateBuilder(args);



//----------es aqui donde se insertan los codigos sean  accecibles en las consultas de los microservicios----------------
builder.Services.AddScoped<INotaService, NotaServiceImpl>();
builder.Services.AddSingleton<Utilidades>();






// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();





//-------es aqui donde se insertan los codigos para la autenticacion-------------
//---------configurar BD---------------------------------------------------------
builder.Services.AddDbContext<MiCalendarioDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("cn"));
});


//--------------el bouilmer-----------------
builder.Services.AddSingleton<Utilidades>();
builder.Services.AddAuthentication(config =>
{
    //En resumen: tu API solo reconocerá tokens JWT como método de autenticación.
    config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;   //Define qué método de autenticación se usará por defecto en la API (en este caso JWT Bearer).
    config.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;     //Define cómo responderá la API cuando alguien no autenticado intente acceder a un recurso protegido (también JWT).
}).AddJwtBearer(config =>
{
    config.RequireHttpsMetadata = false;//Permite usar HTTP en lugar de HTTP
    config.SaveToken = true;            //Guarda el token en HttpContext para que puedas acceder a él dentro de tu API
    config.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,//Verifica que el token esté firmado con tu clave secreta
        ValidateIssuer = false,//No valida quién emitió el token.
        ValidateAudience = false,//No valida a qué audiencia va dirigido el token.
        ValidateLifetime = true,//Verifica que el token no esté expirado.
        ClockSkew = TimeSpan.Zero,//No da margen de tolerancia en la expiración (por defecto eran 5 minutos).
        IssuerSigningKey = new SymmetricSecurityKey
        (Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});





var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


//-----se añadio esto----------
app.UseAuthentication();



app.UseAuthorization();

app.MapControllers();

app.Run();
