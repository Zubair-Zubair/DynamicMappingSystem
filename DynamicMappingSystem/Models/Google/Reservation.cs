namespace DynamicMappingSystem.Models.Google
{
    public class Reservation
    {
        public required string ReservationId { get; set; }
        public required string CustomerName { get; set; }
        public long StartDateUnix { get; set; }
        public long EndDateUnix { get; set; }
    }
}
