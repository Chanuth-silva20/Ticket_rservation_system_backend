using TicketReservationManager.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace TicketReservationManager.Services
{
    public class ReservationService
    {
        private readonly IMongoCollection<ReservationsModel> _reservationManagerCollection;
        private readonly IMongoCollection<TrainSchedulesModel> _trainScheduleManagerCollection;
        private readonly ILogger _loggerInfo;
        private const int MaxBookingSeatCount = 5;

        public ReservationService(IOptions<DBConnection> DBSettings, ILogger<ReservationService> loggerInfo)
        {
            var DBClient = new MongoClient(DBSettings.Value.URI);
            var ESDatabase = DBClient.GetDatabase(DBSettings.Value.DBName);
            _reservationManagerCollection = ESDatabase.GetCollection<ReservationsModel>(DBSettings.Value.ReservationCollection);
            _trainScheduleManagerCollection = ESDatabase.GetCollection<TrainSchedulesModel>(DBSettings.Value.TrainScheduleCollection);
            _loggerInfo = loggerInfo;

        }

        // Get All train Reservations
        public async Task<List<ReservationsModel>> GetAllTrainReservationAsync()
        {
            _loggerInfo.LogInformation("ReservationService using GetAllTrainReservationAsync()");
            return await _reservationManagerCollection.Find(_ => true).ToListAsync();

        }

        // Check seat availability before making a reservation
        public async Task<bool> CheckSeatAvailabilityAsync(string trainScheduleId, int bookingSeatCount)
        {
            if (bookingSeatCount <= 0 || bookingSeatCount > MaxBookingSeatCount)
            {
                return false; 
            }

            var trainSchedule = await _trainScheduleManagerCollection.Find(ts => ts.Id == trainScheduleId).FirstOrDefaultAsync();
            if (trainSchedule != null && trainSchedule.AvaliableSeats >= bookingSeatCount)
            {
                return true; 
            }
            return false;
        }

        // create new Reservations
        public async Task<bool> CreateTrainReservationAsync(ReservationsModel reservation)
        {
            _loggerInfo.LogInformation("ReservationService using CreateTrainReservationAsync()");
            if (await CheckSeatAvailabilityAsync(reservation.TrainScheduleId, reservation.BookingSeatCount))
            {
                await _reservationManagerCollection.InsertOneAsync(reservation);
                await UpdateAvailableSeatsAsync(reservation.TrainScheduleId, reservation.BookingSeatCount);
                return true; // Reservation successful
            }
            return false; 
        }

        // Update available seats count after a successful reservation
        private async Task UpdateAvailableSeatsAsync(string trainScheduleId, int bookedSeatCount)
        {
            var filter = Builders<TrainSchedulesModel>.Filter.Eq(ts => ts.Id, trainScheduleId);
            var update = Builders<TrainSchedulesModel>.Update.Inc(ts => ts.AvaliableSeats, -bookedSeatCount);
            await _trainScheduleManagerCollection.UpdateOneAsync(filter, update);
        }


        // Get Train Schedule By Id 
        public async Task<ReservationsModel?> GetTrainReservationByIdAsync(String id)
        {
            _loggerInfo.LogInformation("Getting ReservationService using GetTrainReservationByIdAsync()");
            return await _reservationManagerCollection.Find(RESERVATIONS => RESERVATIONS.Id == id).FirstOrDefaultAsync();

        }

        // Get Train Schedule By Id 
        public async Task<int> CheckTrainReservationsAsync(String uid)
        {
            _loggerInfo.LogInformation("Getting ReservationService using GetTrainReservationByIdAsync()");

            int count = (int)await _reservationManagerCollection.CountDocumentsAsync(RESERVATIONS => RESERVATIONS.UserId == uid);
            Console.WriteLine(count);
            return count;

        }

        // Update Train Schedule
        public async Task UpdateTrainReservationAsync(string id, ReservationsModel updatedTrainSchedule)
        {
            _loggerInfo.LogInformation("Update User ReservationService using UpdateTrainReservationAsync()");
            await _reservationManagerCollection.ReplaceOneAsync(RESERVATIONS => RESERVATIONS.Id == id, updatedTrainSchedule);

        }

        // Delete Train Schedule
        public async Task DeleteTrainReservationAsync(string id)
        {
            _loggerInfo.LogInformation("Deleting User Manager Service using DeleteTrainReservationAsync()");
            await _reservationManagerCollection.DeleteOneAsync(RESERVATIONS => RESERVATIONS.Id == id);

        }
    }
}