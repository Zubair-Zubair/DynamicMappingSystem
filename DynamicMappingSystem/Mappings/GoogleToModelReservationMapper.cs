using System;
using DynamicMappingSystem.Core;

namespace DynamicMappingSystem.Mappings
{
    public class GoogleToModelReservationMapper : IMappingStrategy
    {
        public string SourceType => "Google.Reservation";
        public string TargetType => "Model.Reservation";

        public object Map(object source)
        {
            if (source is not DynamicMappingSystem.Models.Google.Reservation reservation)
                throw new ArgumentException("Invalid source type");

            return new DynamicMappingSystem.Models.Domain.Reservation
            {
                Id = reservation.ReservationId,
                GuestName = reservation.CustomerName,
                CheckIn = DateTimeOffset.FromUnixTimeSeconds(reservation.StartDateUnix).DateTime,
                CheckOut = DateTimeOffset.FromUnixTimeSeconds(reservation.EndDateUnix).DateTime
            };
        }
    }
}
