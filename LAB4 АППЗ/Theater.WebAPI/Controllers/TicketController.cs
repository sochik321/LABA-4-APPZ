using Microsoft.AspNetCore.Mvc;
using Theater.BLL;

namespace Theater.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketController : ControllerBase
    {
        private readonly ITheaterService _service;

        public TicketController(ITheaterService service)
        {
            _service = service;
        }

        [HttpPost("buy/{playId}")]
        public IActionResult Buy(int playId)
        {
            return Ok(_service.BuyTicket(playId));
        }

        [HttpPost("return/{ticketId}")]
        public IActionResult Return(int ticketId)
        {
            _service.ReturnTicket(ticketId);
            return Ok("Квиток повернуто");
        }

        [HttpGet("active")]
        public IActionResult Active()
        {
            return Ok(_service.GetActiveTickets());
        }
    }
}