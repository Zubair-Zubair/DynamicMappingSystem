using Xunit;
using DynamicMappingSystem.Core;
using DynamicMappingSystem.Mappings;
using DynamicMappingSystem.Models.Domain;
using DynamicMappingSystem.Models.Google;

using System;
using System.Collections.Generic;

// Define aliases for clarity
using ModelReservation = DynamicMappingSystem.Models.Domain.Reservation;
using GoogleReservation = DynamicMappingSystem.Models.Google.Reservation;

public class MapHandlerTests
{
    private readonly MapHandler _mapHandler;

    public MapHandlerTests()
    {
        var strategies = new List<IMappingStrategy>
        {
            new ModelToGoogleReservationMapper(),
            new GoogleToModelReservationMapper()
        };

        _mapHandler = new MapHandler(strategies);
    }

    [Fact]
    public void Should_Map_ModelReservation_To_GoogleReservation()
    {
        var reservation = new ModelReservation
        {
            Id = "RES-100",
            GuestName = "Alice",
            CheckIn = DateTime.Today,
            CheckOut = DateTime.Today.AddDays(2)
        };

        var result = _mapHandler.Map(
            reservation,
            "Model.Reservation",
            "Google.Reservation"
        );

        Assert.NotNull(result);
        Assert.IsType<GoogleReservation>(result);
    }

    [Fact]
    public void Should_Map_GoogleReservation_To_ModelReservation()
    {
        var googleReservation = new GoogleReservation
        {
            ReservationId = "RES-200",
            CustomerName = "Bob",
            StartDateUnix = DateTimeOffset.Now.ToUnixTimeSeconds(),
            EndDateUnix = DateTimeOffset.Now.AddDays(3).ToUnixTimeSeconds()
        };

        var result = _mapHandler.Map(
            googleReservation,
            "Google.Reservation",
            "Model.Reservation"
        );

        Assert.NotNull(result);
        Assert.IsType<ModelReservation>(result);
    }

    [Fact]
    public void Should_Throw_Exception_For_Unsupported_Mapping()
    {
        var reservation = new ModelReservation
        {
            Id = "RES-300",
            GuestName = "Charlie",
            CheckIn = DateTime.Today,
            CheckOut = DateTime.Today.AddDays(1)
        };

        Assert.Throws<InvalidOperationException>(() =>
            _mapHandler.Map(reservation, "Model.Reservation", "Unknown.Target")
        );
    }
}
