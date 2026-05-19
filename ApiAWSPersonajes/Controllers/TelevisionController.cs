using ApiAWSPersonajes.Models;
using ApiAWSPersonajes.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiAWSPersonajes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TelevisionController : ControllerBase
    {
        private RepositoryTelevision repo;
        public TelevisionController(RepositoryTelevision repo)
        {
            this.repo = repo;
        }
        [HttpGet]
        public async Task<ActionResult<List<Personaje>>> LoadPersonajes()
        {
            List<Personaje> pers = await this.repo.LoadPersonajesAsync();
            return pers;
        }
        [HttpGet]
        [Route("[action]/id")]
        public async Task<ActionResult<Personaje>> FindPersonajes(int id)
        {
            Personaje pers = await this.repo.FindPersonajeAsync(id);
            return pers;
        }
        [HttpPost]
        public async Task<ActionResult> CreatePersonaje(Personaje personaje)
        {
            await this.repo.CreatePersonajeAsync(personaje);
            return Ok();
        }
    }
}
