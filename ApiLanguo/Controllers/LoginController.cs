using Microsoft.AspNetCore.Mvc;
using NuggetLanguoABF.Models;
using ApiLanguo.Repositories;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using ApiLanguo.Helpers; // <-- Asegúrate de que este namespace coincida donde pusiste tu Helper

namespace ApiLanguo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogInController : ControllerBase
    {
        private RepositoryLogIn repo;
        private HelperActionOAuthService helperOAuth;

        // Inyectamos el Helper junto con el Repositorio
        public LogInController(RepositoryLogIn repo, HelperActionOAuthService helperOAuth)
        {
            this.repo = repo;
            this.helperOAuth = helperOAuth;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult> RegisterUsuario([FromBody] RegistroUsuarioDTO model)
        {
            await this.repo.RegisterUsuario(model.Nombre, model.Email, model.Imagen, model.Rol, model.Password);
            return Ok();
        }

        // --- ENVIAR EL TOKEN ---
        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult> LogInUser([FromBody] LoginUsuarioDTO model)
        {
            // 1. Comprobamos si las credenciales son correctas
            var user = await this.repo.LogInUserAsync(model.Email, model.Password);
            if (user == null)
            {
                return Unauthorized();
            }

            // 2. CREAMOS UN OBJETO LIGERO SOLO CON LO ESENCIAL (¡Adiós a la imagen y contraseñas!)
            var datosParaToken = new
            {
                UsuarioID = user.UsuarioID,
                NombreUsuario = user.NombreUsuario,
                CorreoElectronico = user.CorreoElectronico,
                Rol = user.Rol
            };

            // 3. Serializamos SOLO ese objeto pequeñito
            string jsonUsuario = JsonConvert.SerializeObject(datosParaToken);

            // 4. Lo encriptamos (ahora será una cadena muy corta)
            string usuarioCifrado = HelperCifrado.CifrarString(jsonUsuario);

            // 5. Creamos los Claims
            Claim[] claims = new[]
            {
                new Claim("UserData", usuarioCifrado)
            };

            // ... (El resto del código de JwtSecurityToken se queda igual) ...

            // 5. Generamos el Token JWT
            JwtSecurityToken token = new JwtSecurityToken(
                issuer: this.helperOAuth.Issuer,
                audience: this.helperOAuth.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2), // Caduca en 2 horas
                notBefore: DateTime.UtcNow,
                signingCredentials: new SigningCredentials(this.helperOAuth.GetKeyToken(), SecurityAlgorithms.HmacSha256)
            );

            // 6. Devolvemos el Token en lugar del usuario
            string tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new { Token = tokenString, ImagenPerfil = user.Imagen });
        }

        [HttpGet]
        [Authorize]
        [Route("[action]")]
        public async Task<Usuario> Perfil()
        {
            Usuario user = this.helperOAuth.GetUsuario();
            return user;
        }

        [HttpGet]
        [Route("[action]/{id}")]
        public async Task<ActionResult<Usuario>> FindUsuarioByID(int id)
        {
            var user = await this.repo.FindUsuarioByIDAsync(id);
            if (user == null) return NotFound();
            return user;
        }

        [HttpPut]
        [Route("[action]")]
        [Authorize] // <-- Protegemos este endpoint para que solo pasen los que tengan token
        public async Task<ActionResult> UpdatePerfil([FromBody] UpdatePerfilDTO model)
        {
            // Opcional: Podrías usar this.helperOAuth.GetUsuario() aquí para asegurarte 
            // de que el usuario que intenta actualizar el perfil es el mismo del token.
            await this.repo.UpdatePerfilAsync(model.IdUsuario, model.NuevoNombre, model.NuevaImagen);
            return Ok();
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult<List<Usuario>>> ObtenerRankingGlobal()
        {
            return await this.repo.ObtenerRankingGlobalAsync();
        }

        // --- LEER EL TOKEN ---
        // Este es un endpoint de prueba/utilidad para que veas cómo se recuperan los datos
        [HttpGet]
        [Route("[action]")]
        [Authorize]
        public ActionResult<Usuario> PerfilUsuarioAutenticado()
        {
            // ¡Magia! El Helper saca el claim "UserData", lo desencripta y te devuelve el objeto Usuario
            Usuario user = this.helperOAuth.GetUsuario();

            return Ok(user);
        }
    }

    // --- Clases DTO (Data Transfer Objects) para recibir los JSON del cliente ---

    
}