using Microsoft.EntityFrameworkCore;
using RoomBooking.Models;
using System.Net.Http.Json;

namespace RoomBooking.Repository
{
    public class RoomBookingRepository : IRoomBookingRepository
    {
        private AppDbContext _appDbContext;
        private HttpClient _client;
        public RoomBookingRepository(AppDbContext appDbContext, IHttpClientFactory httpClient)
        {
            _appDbContext = appDbContext;  
            _client = httpClient.CreateClient();
        }

        public async Task BookRoom(RoomBookingModel roomBookingModel)
        {
            ShowAllBookings();


        }

        public async Task<IEnumerable<RoomBookingModel>> ShowAllBookings()
        {
            var res = await _appDbContext.RoomBookings.ToListAsync();
            return res;
        }

        public async Task<IEnumerable<RoomsAvailableDTO>> ShowAvailableRooms()
        {
            var availableRooms = await _client.GetFromJsonAsync<List<RoomsAvailableDTO>>($"http://localhost:5223/Room/IsAvailable");
            return availableRooms;
        }

        public async Task<IEnumerable<RoomBookingModel>> ShowMyBooking(string email)
        {
            var res = await _appDbContext.RoomBookings.Where(x=>x.CustomerEmail==email).ToListAsync();
            return res;
        }
    }
}
