using Microsoft.AspNetCore.Mvc;
using Theater.BLL;

namespace Theater.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlayController : ControllerBase
    {
        private readonly ITheaterService _service;

        public PlayController(ITheaterService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAllPlays());
        }

        [HttpPost]
        public IActionResult Add(PlayDTO dto)
        {
            _service.AddPlay(dto);
            return Ok("Виставу додано");
        }
    }
}