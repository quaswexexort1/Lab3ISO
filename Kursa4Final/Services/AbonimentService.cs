using Kursa4API.Models;
using Microsoft.EntityFrameworkCore;

namespace Kursa4API.Services
{
    public class AbonimentService : IService<AbonimentnieKartochki>
    {
        private readonly KursovayaaContext db;
        public AbonimentService(KursovayaaContext _db) => this.db = _db;
        public async Task<IEnumerable<AbonimentnieKartochki>> GetAll()
        {
            return await db.AbonimentnieKartochkis.ToListAsync();
        }
        public async Task<AbonimentnieKartochki> GetById(int id)
        {
            return await db.AbonimentnieKartochkis.FindAsync(id);
        }
        public async Task Create(AbonimentnieKartochki entity)
        {
            db.AbonimentnieKartochkis.Add(entity);
            await db.SaveChangesAsync();
        }
        public async Task Delete(int id)
        {
            var abon = await db.AbonimentnieKartochkis.FindAsync(id);
            if (abon != null)
            {
                db.AbonimentnieKartochkis.Remove(abon);
                await db.SaveChangesAsync();
            }
        }
        public async Task Update(AbonimentnieKartochki entity)
        {
            var existing = await db.AbonimentnieKartochkis.FindAsync(entity.Id);
            if (existing == null) return;

            existing.DataAbonimenta = entity.DataAbonimenta;
            existing.DataVozvrataAbonimenta = entity.DataVozvrataAbonimenta;

            await db.SaveChangesAsync();
        }


    }
}
