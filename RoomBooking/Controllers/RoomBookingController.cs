using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.Repository;

namespace RoomBooking.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomBookingController : ControllerBase
    {
        private readonly IRoomBookingRepository _repo;
        public RoomBookingController(IRoomBookingRepository repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public async Task<ActionResult> ShowAvaliableRooms()
        {
            var res = await _repo.ShowAvailableRooms();
            return Ok(res);
        }
    }
}
