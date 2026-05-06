using Microsoft.AspNetCore.Mvc;
using NuggetLanguoABF.Models;
using ApiLanguo.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace ApiLanguo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CursosController : ControllerBase
    {
        private RepositoryCursos repo;

        public CursosController(RepositoryCursos repo)
        {
            this.repo = repo;
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult<List<Curso>>> LoadCursos()
        {
            return await this.repo.LoadCursos();
        }

        [HttpGet]
        [Route("[action]/{id}")]
        public async Task<ActionResult<Curso>> FindCurso(int id)
        {
            var curso = await this.repo.FindCurso(id);
            if (curso == null) return NotFound();
            return curso;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult> CreateCurso(Curso curso)
        {
            await this.repo.CreateCursoAsync(curso);
            return Ok();
        }

        [HttpPut]
        [Route("[action]")]
        public async Task<ActionResult> UpdateCurso(Curso curso)
        {
            await this.repo.UpdateCursoAsync(curso);
            return Ok();
        }

        [HttpGet]
        [Route("[action]/{id}")]
        public async Task<ActionResult> DeleteCurso(int id)
        {
            await this.repo.Delete(id);
            return Ok();
        }

        [HttpPost]
        [Route("[action]/{idCurso}/{idUsuario}")]
        public async Task<ActionResult> Inscribirse(int idCurso, int idUsuario)
        {
            await this.repo.Inscribirse(idCurso, idUsuario);
            return Ok();
        }

        [HttpGet]
        [Route("[action]/{idCurso}/{idUsuario}")]
        public async Task<ActionResult<CursosUsuario>> VerCursousuario(int idCurso, int idUsuario)
        {
            CursosUsuario cursoUsuario = await this.repo.VerCursousuarioAsync(idCurso, idUsuario);

            if (cursoUsuario == null)
            {
                return Ok(null);
            }
            return Ok(cursoUsuario);
        }

        [HttpGet]
        [Route("[action]/{usuarioId}")]
        public async Task<ActionResult<List<CursoProgresoVM>>> GetMisCursosConProgreso(int usuarioId)
        {
            return await this.repo.GetMisCursosConProgreso(usuarioId);
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult<List<EstudianteAdminVM>>> VerEstudiantes()
        {
            return await this.repo.VerEstudiantes();
        }

        [HttpDelete]
        [Route("[action]/{idUsuario}/{idCurso}")]
        public async Task<ActionResult> ExpulsarEstudiante(int idUsuario, int idCurso)
        {
            await this.repo.ExpulsarEstudianteCurso(idUsuario, idCurso);
            return Ok();
        }

        [HttpGet]
        [Route("[action]/{idCurso}/{idLeccionActual}")]
        public async Task<ActionResult<int>> SiguienteLeccion(int idCurso, int idLeccionActual)
        {
            int siguiente = await this.repo.GetSiguienteLeccionAsync(idCurso, idLeccionActual);
            return Ok(siguiente);
        }
    }
}