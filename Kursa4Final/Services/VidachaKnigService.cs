using Kursa4API.Models;
using Microsoft.EntityFrameworkCore;

namespace Kursa4API.Services
{
    public class VidachaKnigService : IService<VidachaKnig>
    {
        private readonly KursovayaaContext db;
        public VidachaKnigService(KursovayaaContext _db) => this.db = _db;
        public async Task<IEnumerable<VidachaKnig>> GetAll()
        {
            return await db.VidachaKnigs.ToListAsync();
        }
        public async Task<VidachaKnig> GetById(int id)
        {
            return await db.VidachaKnigs.FindAsync(id);
        }
        public async Task Create(VidachaKnig entity)
        {
            db.VidachaKnigs.Add(entity);
            await db.SaveChangesAsync();
        }
        public async Task Delete(int id)
        {
            var vida = await db.VidachaKnigs.FindAsync(id);
            if (vida != null)
            {
                db.VidachaKnigs.Remove(vida);
                await db.SaveChangesAsync();
            }
        }
        public async Task Update(VidachaKnig entity)
        {
            var existing = await db.VidachaKnigs.FindAsync(entity.Id);
            if (existing == null) return;

            db.Entry(existing).CurrentValues.SetValues(entity);
            await db.SaveChangesAsync();
        }
    }
}
