using Microsoft.AspNetCore.Mvc;
using TeleBot_finish.Command;
using Telegram.Bot.Types;

namespace TeleBot_finish.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UpdateController(TelegramUpdateProcessor processor) : ControllerBase
    {
        [HttpPost]
        public async Task<Microsoft.AspNetCore.Mvc.IActionResult> Post([FromBody] Update update)
        {
            _ = Task.Run(() => processor.HandleAsync(update));
            return Ok();
        }
    }

}
