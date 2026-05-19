using ApiAWSPersonajes.Data;
using ApiAWSPersonajes.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAWSPersonajes.Repositories
{
    public class RepositoryTelevision
    {
        private TelevisionContext context;
        public RepositoryTelevision(TelevisionContext context)
        {
            this.context = context;
        }
        public async Task<List<Personaje>> LoadPersonajesAsync()
        {
            return await this.context.Personajes.ToListAsync();
        }
        public async Task<Personaje> FindPersonajeAsync(int id)
        {
            return await this.context.Personajes.FirstOrDefaultAsync(x => x.IdPersonaje == id);
        }
        public async Task CreatePersonajeAsync(Personaje personaje)
        {
            Personaje pers = new Personaje()
            {
                IdPersonaje = personaje.IdPersonaje,
                Nombre = personaje.Nombre,
                imagen = personaje.imagen
            };
            await this.context.Personajes.AddAsync(pers);
            await this.context.SaveChangesAsync();
        }
    }
}
