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

//    public class EkzemplyariController : ControllerBase
//    {
//        private readonly EkzemplyariService ekzemplyariService;

//        public EkzemplyariController(EkzemplyariService service)
//        {
//            this.ekzemplyariService = service;
//        }
//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<Ekzemplyari>>> GetAllEkzemplyaris()
//        {
//            return Ok(await ekzemplyariService.GetAll());
//        }
//        [HttpGet("{id}")]
//        public async Task<ActionResult<Ekzemplyari>> GetEkzemplyariById(int id)
//        {
//            var ekze = await ekzemplyariService.GetById(id);
//            if (ekze == null) return NotFound();
//            return Ok(ekze);
//        }
//        [HttpPost]
//        public async Task<ActionResult<Ekzemplyari>> CreateEkzemplyar([FromBody] Ekzemplyari ekze)
//        {
//            await ekzemplyariService.Create(ekze);
//            return CreatedAtAction(nameof(GetEkzemplyariById), new { Id = ekze.IdKniga }, ekze);
//        }
//        [HttpPut("{id}")]
//        public async Task<ActionResult<Ekzemplyari>> UpdateEkzemplyari(int id, [FromBody] Ekzemplyari ekze)
//        {
//            if (ekze.IdKniga != id) return BadRequest();
//            await ekzemplyariService.Update(ekze);
//            return NoContent();
//        }
//        [HttpDelete("id")]
//        public async Task<IActionResult> Delete(int id)
//        {
//            await ekzemplyariService.Delete(id);
//            return NoContent();
//        }
//    }

//}
