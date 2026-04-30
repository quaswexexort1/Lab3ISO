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

//    public class KnigiVNalichiiController : ControllerBase
//    {
//        private readonly KnigiVNalichiiService knigiVNalichiiService;

//        public KnigiVNalichiiController(KnigiVNalichiiService service)
//        {
//            this.knigiVNalichiiService = service;
//        }
//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<KnigiVnalichii>>> GetAllKnigiVNalichii()
//        {
//            return Ok(await knigiVNalichiiService.GetAll());
//        }
//        [HttpGet("{id}")]
//        public async Task<ActionResult<KnigiVnalichii>> GetKnigiVNalichiiById(int id)
//        {
//            var knig = await knigiVNalichiiService.GetById(id);
//            if (knig == null) return NotFound();
//            return Ok(knig);
//        }
//        [HttpPost]
//        public async Task<ActionResult<KnigiVnalichii>> CreateKnigiVNalichii([FromBody] KnigiVnalichii knig)
//        {
//            await knigiVNalichiiService.Create(knig);
//            return CreatedAtAction(nameof(GetKnigiVNalichiiById), new { id = knig.Id }, knig);
//        }
//        [HttpPut("{id}")]
//        public async Task<ActionResult<KnigiVnalichii>> UpdateKnigiVNalichii(
//            int id,
//            [FromBody] KnigiVnalichii knig)
//        {
//            if (knig.Id != id)
//                return BadRequest();

//            await knigiVNalichiiService.Update(knig);

//            return NoContent();
//        }
//        [HttpDelete("{id}")]
//        public async Task<IActionResult> Delete(int id)
//        {
//            await knigiVNalichiiService.Delete(id);
//            return NoContent();
//        }
//    }

//}
