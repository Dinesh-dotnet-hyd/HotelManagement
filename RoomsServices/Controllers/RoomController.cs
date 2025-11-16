using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RoomsServices.Models;
using RoomsServices.Repository;
using System.Collections;

namespace RoomsServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private IRoomRepository _repo;
        public RoomController(IRoomRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Room>>> GetAll()
        {
            var res = await _repo.GetAll();
            return Ok(res);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            var res = await _repo.GetRoom(id);
            return Ok(res); 
        }
        [HttpPost]
        public Task AddRoom(Room room)
        {
            return _repo.AddRoom(room);   
        }

        [HttpPut]
        public Task UpdateRoom(Room room)
        {
            return _repo.UpdateRoom(room);
        }

        [HttpGet("IsAvailable")]
        public async Task<ActionResult<IEnumerable<Room>>> GetAllAvailable()
        {
            var res = await _repo.GetAvilableRooms();
            return Ok(res);
        }
    }
}
