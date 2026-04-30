//using Kursa4API.Models;
//using Microsoft.AspNetCore.Mvc;

//[Route("api/[controller]")]
//[ApiController]
//public class AuthController : ControllerBase
//{
//    [HttpPost("login")]
//    public IActionResult Login([FromBody] Person user)
//    {
//        if (user.Email == "admin@mail.ru" && user.Password == "123")
//        {
//            var token = "fake-jwt-token";

//            return Ok(new
//            {
//                username = user.Email,
//                access_token = token
//            });
//        }

//        return Unauthorized();
//    }
//}