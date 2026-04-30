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
//    public class AbonentiController : ControllerBase
//    {
//        private readonly AbonimentService abonimentService;

//        public AbonentiController(AbonimentService service)
//        {
//            this.abonimentService = service;
//        }
//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<AbonimentnieKartochki>>> GetAllAboniments()
//        {
//            return Ok(await abonimentService.GetAll());
//        }
//        [HttpGet("{id}")]
//        public async Task<ActionResult<AbonimentnieKartochki>> GetAbonimentById(int id)
//        {
//            var abon = await abonimentService.GetById(id);
//            if (abon == null) return NotFound();
//            return Ok(abon);
//        }
//        [HttpPost]
//        public async Task<ActionResult<AbonimentnieKartochki>> CreateAboniment([FromBody] AbonimentnieKartochki abon)
//        {
//            await abonimentService.Create(abon);
//            return CreatedAtAction(nameof(GetAbonimentById), new { id = abon.Id }, abon);
//        }
//        [HttpPut("{id}")]
//        public async Task<IActionResult> UpdateAboniment(int id, [FromBody] AbonimentnieKartochki abon)
//        {
//            if (abon.Id != id) return BadRequest();

//            await abonimentService.Update(abon);
//            return NoContent();
//        }
//        [HttpDelete("{id}")]
//        public async Task<IActionResult> Delete(int id)
//        {
//            await abonimentService.Delete(id);
//            return NoContent();
//        }
//    }

//}
