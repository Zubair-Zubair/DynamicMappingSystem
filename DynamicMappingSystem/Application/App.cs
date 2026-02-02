using System;
using System.Collections.Generic;
using DynamicMappingSystem.Core;
using DynamicMappingSystem.Mappings;

// Namespace aliases to avoid ambiguity
using DIRSModel = DynamicMappingSystem.Models.Domain.Reservation;
using GoogleRes = DynamicMappingSystem.Models.Google.Reservation;

namespace DynamicMappingSystem.Application
{
    internal class App
    {
        private readonly MapHandler _mapHandler;

        public App(MapHandler mapHandler)
        {
            _mapHandler = mapHandler ?? throw new ArgumentNullException(nameof(mapHandler));
        }

        public void Run(string[] args)
        {
            // 3. Create DIRS21 Reservation (internal model)
            var dirsReservation = new DIRSModel
            {
                Id = "RES-001",
                GuestName = "John Doe",
                CheckIn = new DateTime(2026, 2, 1),
                CheckOut = new DateTime(2026, 2, 5)
            };

            // 4. Map DIRS21 → Google
            var googleReservation = (GoogleRes)_mapHandler.Map(
                dirsReservation,
                "Model.Reservation",
                "Google.Reservation"
            );

            Console.WriteLine("Mapped DIRS21 → Google:");
            Console.WriteLine($"ReservationId: {googleReservation.ReservationId}");
            Console.WriteLine($"CustomerName: {googleReservation.CustomerName}");
            Console.WriteLine();

            // 5. Map Google → DIRS21
            var mappedBackReservation = (DIRSModel)_mapHandler.Map(
                googleReservation,
                "Google.Reservation",
                "Model.Reservation"
            );

            Console.WriteLine("Mapped Google → DIRS21:");
            Console.WriteLine($"Id: {mappedBackReservation.Id}");
            Console.WriteLine($"GuestName: {mappedBackReservation.GuestName}");
        }
    }
}
