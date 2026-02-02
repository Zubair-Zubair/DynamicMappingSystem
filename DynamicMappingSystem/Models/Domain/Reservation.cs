namespace DynamicMappingSystem.Models.Domain
{
    public class Reservation
    {
        public required string Id { get; set; }
        public required string GuestName { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
    }
}
