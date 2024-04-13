using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TicketReservationManager.Models
{

    public class ReservationsModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public string UserId { get; set; } = null!;
        public string TrainId { get; set; } = null!;
        public string TrainScheduleId { get; set; } = null!;
        public double Price { get; set; } 
        public string? ReservationDate { get; set; }
        public bool Status { get; set; }
        public int BookingSeatCount { get; set; } 
    }
}

