using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace E_commerce
{
    public class AuthSirvice
    {
        private readonly IConfiguration _configuration;
        public AuthSirvice(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public Task Geneeratetoken()
        {
            var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var craedentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(_configuration["Jwt:Issuer"],
              _configuration["Jwt:Audience"],
              null,
              expires: DateTime.Now.AddMinutes(15),
              signingCredentials: craedentials
            );


            return new Task(() =>
            { 
                var tokeString = new JwtSecurityTokenHandler().WriteToken(token);
                Console.WriteLine(tokeString);
            });
        }    
        
        
    }
}
