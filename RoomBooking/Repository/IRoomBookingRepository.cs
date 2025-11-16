using RoomBooking.Models;

namespace RoomBooking.Repository
{
    public interface IRoomBookingRepository
    {
        public Task BookRoom(RoomBookingModel roomBookingModel);
        public Task<IEnumerable<RoomBookingModel>> ShowAllBookings();
        public Task<IEnumerable<RoomBookingModel>> ShowMyBooking(string email);
        public Task<IEnumerable<RoomsAvailableDTO>> ShowAvailableRooms();

    }
}
