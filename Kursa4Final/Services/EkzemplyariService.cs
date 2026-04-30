using Kursa4API.Models;
using Microsoft.EntityFrameworkCore;

namespace Kursa4API.Services
{
        public class EkzemplyariService : IService<Ekzemplyari>
        {
            private readonly KursovayaaContext db;
            public EkzemplyariService(KursovayaaContext _db) => this.db = _db;
            public async Task<IEnumerable<Ekzemplyari>> GetAll()
            {
                return await db.Ekzemplyaris.ToListAsync();
            }
            public async Task<Ekzemplyari> GetById(int id)
            {
                return await db.Ekzemplyaris.FindAsync(id);
            }
            public async Task Create(Ekzemplyari entity)
            {
                db.Ekzemplyaris.Add(entity);
                await db.SaveChangesAsync();
            }
            public async Task Delete(int id)
            {
                var ekze = await db.Ekzemplyaris.FindAsync(id);
                if (ekze != null)
                {
                    db.Ekzemplyaris.Remove(ekze);
                    await db.SaveChangesAsync();
                }
            }
            public async Task Update(Ekzemplyari entity)
            {
                db.Entry(entity).State = EntityState.Modified;
                db.Ekzemplyaris.Update(entity);
                await db.SaveChangesAsync();
            }
        }
    }