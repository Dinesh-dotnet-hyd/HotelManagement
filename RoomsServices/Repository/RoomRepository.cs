using Microsoft.EntityFrameworkCore;
using RoomsServices.Models;

namespace RoomsServices.Repository
{
    public class RoomRepository : IRoomRepository
    {
        private AppDbContext _context;
        public RoomRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddRoom(Room room)
        {
            await _context.rooms.AddAsync(room);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(int roomId)
        {
            var res = await _context.rooms.FirstOrDefaultAsync(x=>x.RoomNumber == roomId);
            _context.rooms.Remove(res);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Room>> GetAll()
        {
            var res = await _context.rooms.ToListAsync();
            return res;
        }

        public async Task<IEnumerable<Room>> GetAvilableRooms()
        {
            var res = await _context.rooms.Where(x=>x.IsAvailable).ToListAsync();
            return res;
        }

        public async Task<Room> GetRoom(int roomId)
        {
            var res = await _context.rooms.FirstOrDefaultAsync(x=>x.RoomNumber==roomId);
            return res;
        }

        public async Task UpdateRoom(Room room)
        {
            var res = await _context.rooms.FirstOrDefaultAsync(x=>x.RoomNumber == room.RoomNumber);
            if (res != null)
            {
                res.Price=room.Price;
                res.IsAvailable=room.IsAvailable;
            }
            await _context.SaveChangesAsync();  
        }
    }
}
