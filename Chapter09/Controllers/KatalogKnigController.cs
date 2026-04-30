using Kursa4API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;

namespace Chapter09.Controllers
{

    [Route("api/v2/[controller]")]
    [ApiController]
    public class KatalogKnigController : ControllerBase
    {

        private int pageSize = 10;
        private readonly ILogger<KatalogKnigController> _logger;
        private readonly KursovayaaContext _db;
        private readonly IMemoryCache _memoryCache;
        private const string OutOfStockProductsKey = "OOSP";
        private readonly IDistributedCache _distributedCache;
        private const string DiscontinuedProductsKey = "DISCP";

        public KatalogKnigController(ILogger<KatalogKnigController> logger,
        KursovayaaContext context, IMemoryCache memoryCache,
        IDistributedCache distributedCache)
        {
            _logger = logger;
            _db = context;
            _memoryCache = memoryCache;
            _distributedCache = distributedCache;
        }

        // GET: api/katalogknig
        [HttpGet]
        public IEnumerable<KatalogKnig> Get(int? page)
        {
            return _db.KatalogKnigs
            .OrderBy(kniga => kniga.IdKniga)
            .Skip(((page ?? 1) - 1) * pageSize)
            .Take(pageSize);
        }

        // GET: api/katalogknig/author
        [HttpGet("author/{author}")]
        public IEnumerable<KatalogKnig> GetAuthor(string author)
        {
            return _db.KatalogKnigs
            .Where(k => k.Author.Contains(author));
        }

        // GET: api/katalogknig/genre
        [HttpGet("genre/{genre}")]
        [Produces(typeof(KatalogKnig[]))]
        public IEnumerable<KatalogKnig> GetGenre(string genre)
        {
            return _db.KatalogKnigs
            .Where(k => k.Genre.Contains(genre));
        }


        // GET: api/katalogknig/publisher
        [HttpGet("publisher/{publisher}")]
        [Produces(typeof(KatalogKnig[]))]
        public IEnumerable<KatalogKnig> GetPublisher(string publisher)
        {
            return _db.KatalogKnigs
            .Where(k => k.Publisher.Contains(publisher));
        }


        // GET: api/katalogknig/title
        [HttpGet("title/{title}")]
        [Produces(typeof(KatalogKnig[]))]
        public IEnumerable<KatalogKnig> GetTitle(string title)
        {
            return _db.KatalogKnigs
            .Where(k => k.Title.Contains(title));
        }




    }

}
