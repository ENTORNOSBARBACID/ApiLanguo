using Microsoft.AspNetCore.Mvc;
using NuggetLanguoABF.Models;
using ApiLanguo.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace ApiLanguo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PreguntasController : ControllerBase
    {
        private RepositoryPreguntas repo;

        public PreguntasController(RepositoryPreguntas repo)
        {
            this.repo = repo;
        }

        [HttpGet]
        [Route("[action]/{idLeccion}")]
        public async Task<ActionResult<List<Pregunta>>> VerPregunta(int idLeccion)
        {
            return await this.repo.VerPregunta(idLeccion);
        }

        [HttpGet]
        [Route("[action]/{idPregunta}")]
        public async Task<ActionResult<List<OpcionRespuesta>>> VerOpciones(int idPregunta)
        {
            return await this.repo.VerOpciones(idPregunta);
        }

        [HttpGet]
        [Route("[action]/{idPregunta}")]
        public async Task<ActionResult<Pregunta>> VerPreguntaPorId(int idPregunta)
        {
            var pregunta = await this.repo.VerPreguntaPorId(idPregunta);
            if (pregunta == null) return NotFound();
            return pregunta;
        }

        [HttpGet]
        [Route("[action]/{leccionId}")]
        public async Task<ActionResult<List<Pregunta>>> VerPreguntasPorLeccion(int leccionId)
        {
            // Nota: Este método hace lo mismo que VerPregunta, pero lo expongo 
            // porque lo tienes separado en tu repositorio.
            return await this.repo.VerPreguntasPorLeccion(leccionId);
        }

        [HttpPut]
        [Route("[action]")]
        public async Task<ActionResult> ActualizarPregunta([FromBody] Pregunta pregunta)
        {
            await this.repo.ActualizarPregunta(pregunta);
            return Ok();
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult<Pregunta>> CreatePregunta(Pregunta pregunta)
        {
            await this.repo.CrearPregunta(pregunta);
            return Ok(pregunta);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult> InsertarOpcion([FromBody] InsertarOpcionDTO model)
        {
            await this.repo.InsertarOpcion(model.IdPregunta, model.TextoOpcion);
            return Ok();
        }

        [HttpDelete]
        [Route("[action]/{id}")]
        public async Task<ActionResult> EliminarOpcion(int id)
        {
            await this.repo.EliminarOpcion(id);
            return Ok();
        }

        [HttpDelete]
        [Route("[action]/{id}")]
        public async Task<ActionResult> EliminarPregunta(int id)
        {
            await this.repo.EliminarPregunta(id);
            return Ok();
        }

        [HttpPut]
        [Route("[action]/{idUsuario}/{puntos}")]
        public async Task<ActionResult> SumarPuntos(int idUsuario, int puntos)
        {
            await this.repo.SumarPuntos(puntos, idUsuario);
            return Ok();
        }
    }

}