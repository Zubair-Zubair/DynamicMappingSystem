
using System;
using DynamicMappingSystem.Core;

namespace DynamicMappingSystem.Mappings
{
    public class ModelToGoogleReservationMapper : IMappingStrategy
    {
        public string SourceType => "Model.Reservation";
        public string TargetType => "Google.Reservation";

        public object Map(object source)
        {
            if (source is not DynamicMappingSystem.Models.Domain.Reservation reservation)
                throw new ArgumentException("Invalid source type");

            return new DynamicMappingSystem.Models.Google.Reservation
            {
                ReservationId = reservation.Id,
                CustomerName = reservation.GuestName,
                StartDateUnix = new DateTimeOffset(reservation.CheckIn).ToUnixTimeSeconds(),
                EndDateUnix = new DateTimeOffset(reservation.CheckOut).ToUnixTimeSeconds()
            };
        }
    }
}
