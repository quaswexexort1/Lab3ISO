using Kursa4API.Models;
using Microsoft.EntityFrameworkCore;

namespace Kursa4API.Services
{
    public class KatalogKnigService : IService<KatalogKnig>
    {
        private readonly KursovayaaContext db;
        public KatalogKnigService(KursovayaaContext _db) => this.db = _db;
        public async Task<IEnumerable<KatalogKnig>> GetAll()
        {
            return await db.KatalogKnigs.ToListAsync();
        }
        public async Task<KatalogKnig> GetById(int id)
        {
            return await db.KatalogKnigs.FindAsync(id);
        }
        public async Task Create(KatalogKnig entity)
        {
            db.KatalogKnigs.Add(entity);
            await db.SaveChangesAsync();
        }
        public async Task Delete(int id)
        {
            var kata = await db.KatalogKnigs.FindAsync(id);
            if (kata != null)
            {
                db.KatalogKnigs.Remove(kata);
                await db.SaveChangesAsync();
            }
        }
        public async Task Update(KatalogKnig entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.KatalogKnigs.Update(entity);
            await db.SaveChangesAsync();
        }
    }
}
