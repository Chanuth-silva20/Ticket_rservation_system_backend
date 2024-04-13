using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TicketReservationManager.Models
{

    public class TrainSchedulesModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public string TrainId { get; set; } = null!;
        public string DepartureStation { get; set; } = null!;
        public string ArrivalStation { get; set; } = null!;
        public DateTime? StartDateTime { get; set; }
        public DateTime? ArrivalTime { get; set; }
        public string? ScheduleDate { get; set; }
        public int? AvaliableSeats { get; set; } 
        public double? Price { get; set; } 
    }
}