using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ProyectoCalendariBlockNote.Models;


namespace ProyectoCalendariBlockNote.Custom
{
    public class Utilidades
    {
        //aqui es donde iniciamos el code

        //con esta podemos llamar a appsettings.cs
        private readonly IConfiguration _configuration;
        public Utilidades(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string encriptarSHA256(string texto)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                //computar el hash
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(texto));

                //convertir el array de bytes a string
                StringBuilder builder1 = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder1.Append(bytes[i].ToString("x2"));
                }

                return builder1.ToString();
            }
        }
        //ejemplo:      string resultado = encriptarSHA256("hola123");
        //              resultado = "5d41402abc4b2a76b9719d911017c592..."


        public string generarJWT(Usuario modelo)
        {
            //creamos la informacion del usuario para token
            var userClaims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, modelo.Id.ToString()),
                new Claim(ClaimTypes.Email, modelo.Correo!)
            };

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);

            //crear detalle del token
            var jwtConfig = new JwtSecurityToken(
                claims: userClaims,
                expires: DateTime.UtcNow.AddMinutes(15),                                                //aqui es donde se ve el tiempo duravilidad del toquen 
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(jwtConfig);
        }


    }
}
