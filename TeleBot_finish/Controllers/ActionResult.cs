using Microsoft.AspNetCore.Mvc;
using Telegram.Bot.Types;

namespace TeleBot_finish.Controllers
{
    public class ActionResult
    {
        [ApiController]
        [Route("api/[controller]")]
        public class UpdateController : ControllerBase
        {
            [HttpPost]
            public async Task<IActionResult> Post([FromBody] Update update)
            {
                Console.WriteLine("Hello");
                return Ok();
            }
        }
    }
}
