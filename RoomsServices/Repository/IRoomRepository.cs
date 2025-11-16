using RoomsServices.Models;

namespace RoomsServices.Repository
{
    public interface IRoomRepository
    {
        public Task<IEnumerable<Room>> GetAll();
        public Task<Room>GetRoom(int roomId);
        public Task UpdateRoom(Room room);
        public Task Delete(int roomId);
        public Task AddRoom(Room room);
        public Task<IEnumerable<Room>> GetAvilableRooms();
    }
}
