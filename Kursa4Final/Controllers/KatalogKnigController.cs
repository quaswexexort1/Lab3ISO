//using Kursa4API.Models;
//using Kursa4API.Services;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Cors.Infrastructure;
//using Microsoft.AspNetCore.Authorization;

//namespace Kursa4API.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    [Authorize]

//    public class KatalogKnigController : ControllerBase
//    {
//        private readonly KatalogKnigService katalogKnigService;

//        public KatalogKnigController(KatalogKnigService service)
//        {
//            this.katalogKnigService = service;
//        }
//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<KatalogKnig>>> GetAllKatalog()
//        {
//            return Ok(await katalogKnigService.GetAll());
//        }
//        [HttpGet("{id}")]
//        public async Task<ActionResult<KatalogKnig>> GetKatalogById(int id)
//        {
//            var kata = await katalogKnigService.GetById(id);
//            if (kata == null) return NotFound();
//            return Ok(kata);
//        }
//        [HttpPost]
//        public async Task<ActionResult<KatalogKnig>> CreateKatalog([FromBody] KatalogKnig kata)
//        {
//            await katalogKnigService.Create(kata);
//            return CreatedAtAction(nameof(GetKatalogById), new { Id = kata.IdKniga }, kata);
//        }
//        [HttpPut("{id}")]
//        public async Task<ActionResult<KatalogKnig>> UpdateKatalog(int id, [FromBody] KatalogKnig kata)
//        {
//            if (kata.IdKniga != id) return BadRequest();
//            await katalogKnigService.Update(kata);
//            return NoContent();
//        }
//        [HttpDelete("{id}")]
//        public async Task<IActionResult> Delete(int id)
//        {
//            await katalogKnigService.Delete(id);
//            return NoContent();
//        }
//    }
//}