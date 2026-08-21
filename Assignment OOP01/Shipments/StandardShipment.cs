using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP01.Shipments
{

    internal class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode, string description, int weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost { get { return DeliveryFee + (Weight * 5); } }

        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {base.TrackingCode}\nDescription: {base.Description}\nWeight: {base.Weight}\nDelivery Fee: " +
                    $"{base.DeliveryFee}\nDestination: {base.Destination.GetFullAddress()}\nEstimated Cost: {EstimatedCost}");
        }

        public string GetTrackingStatus()
        {
            return ($"Shipment {base.TrackingCode} is Ready");
        }

        public decimal CalculateInsurance()
        {
            return (EstimatedCost * 0.05m);
        }
    }


}
