using Microsoft.AspNetCore.Mvc;
using NuggetLanguoABF.Models;
using ApiLanguo.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace ApiLanguo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeccionesController : ControllerBase
    {
        private RepositoryLecciones repo;

        public LeccionesController(RepositoryLecciones repo)
        {
            this.repo = repo;
        }

        [HttpGet]
        [Route("[action]/{id}")]
        public async Task<ActionResult<List<Leccion>>> LoadLecciones(int id)
        {
            return await this.repo.LoadLecciones(id);
        }

        [HttpGet]
        [Route("[action]/{idUsu}/{idLec}")]
        public async Task<ActionResult<ProgresoUsuario>> VerProgresoUsuario(int idUsu, int idLec)
        {
            var progreso = await this.repo.VerProgresoUsuarioAsync(idUsu, idLec);
            if (progreso == null) return NotFound();
            return progreso;
        }

        [HttpGet]
        [Route("[action]/{idUsu}/{idCur}")]
        public async Task<ActionResult<List<ProgresoUsuario>>> VerProgresoUsuarioList(int idUsu, int idCur)
        {
            return await this.repo.VerProgresoUsuarioListAsync(idUsu, idCur);
        }

        [HttpGet]
        [Route("[action]/{idUsu}/{idCur}")]
        public async Task<ActionResult<ProgresoUsuario>> VerProgresoUsuarioLast(int idUsu, int idCur)
        {
            var progreso = await this.repo.VerProgresoUsuarioLastAsync(idUsu, idCur);
            if (progreso == null) return NotFound();
            return progreso;
        }

        [HttpGet]
        [Route("[action]/{idLeccion}")]
        public async Task<ActionResult<Leccion>> VerContenido(int idLeccion)
        {
            var leccion = await this.repo.VerContenido(idLeccion);
            if (leccion == null) return NotFound();
            return leccion;
        }

        [HttpGet]
        [Route("[action]/{cursoId}")]
        public async Task<ActionResult<int>> GetOrder(int cursoId)
        {
            int orden = await this.repo.GetOrderAsync(cursoId);
            return Ok(orden);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult> CreateLeccion(Leccion lec)
        {
            await this.repo.CreateLeccionAsync(lec);
            return Ok();
        }

        [HttpPost]
        [Route("[action]/{idUsu}/{idLec}/{idCur}")]
        public async Task<ActionResult> ImplementUsuarioProgreso(int idUsu, int idLec, int idCur)
        {
            await this.repo.ImplementUsuarioProgreso(idUsu, idLec, idCur);
            return Ok();
        }

        [HttpPut]
        [Route("[action]")]
        public async Task<ActionResult> UpdateLeccion(Leccion leccionModificada)
        {
            await this.repo.UpdateLeccionAsync(leccionModificada);
            return Ok();
        }

        [HttpDelete]
        [Route("[action]/{idLeccion}")]
        public async Task<ActionResult> EliminarLeccionEnCascada(int idLeccion)
        {
            await this.repo.EliminarLeccionEnCascada(idLeccion);
            return Ok();
        }
    }
}