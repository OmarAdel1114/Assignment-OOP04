using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP01.Shipments
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, int weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost => throw new NotImplementedException();

        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {base.TrackingCode}\nDescription: {base.Description}\nWeight: {base.Weight}\nDelivery Fee: " +
                     $"{base.DeliveryFee}\nDestination: {base.Destination.GetFullAddress()}\nEstimated Cost: {EstimatedCost}");
        }
    }
}
