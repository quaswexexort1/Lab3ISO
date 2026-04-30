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

//    public class VidachaKnigController : ControllerBase
//    {
//        private readonly VidachaKnigService vidachaKnigService;

//        public VidachaKnigController(VidachaKnigService service)
//        {

//            this.vidachaKnigService = service;
//        }
//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<VidachaKnig>>> GetAllVidachaKnig()
//        {
//            return Ok(await vidachaKnigService.GetAll());
//        }
//        [HttpGet("{id}")]
//        public async Task<ActionResult<VidachaKnig>> GetVidachaKnigById(int id)
//        {
//            var vida = await vidachaKnigService.GetById(id);
//            if (vida == null) return NotFound();
//            return Ok(vida);
//        }
//        [HttpPost]
//        public async Task<ActionResult<VidachaKnig>> CreateVidachaKnig([FromBody] VidachaKnig vida)
//        {
//            await vidachaKnigService.Create(vida);
//            return CreatedAtAction(nameof(GetVidachaKnigById), new { id = vida.Id }, vida);
//        }
//        [HttpPut("{id}")]
//        public async Task<IActionResult> UpdateVidachaKnig(int id, [FromBody] VidachaKnig vida)
//        {
//            if (vida.Id != id) return BadRequest();

//            await vidachaKnigService.Update(vida);
//            return NoContent();
//        }
//        [HttpDelete("{id}")]
//        public async Task<IActionResult> Delete(int id)
//        {
//            await vidachaKnigService.Delete(id);
//            return NoContent();
//        }
//    }

//}
