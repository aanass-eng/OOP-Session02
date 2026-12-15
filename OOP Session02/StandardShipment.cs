using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination) : base(TrackingCode)
        {
            this.Description = Description;
            this.Weight = Weight;
            this.DeliveryFee= DeliveryFee;
            this.Destination = Destination;
        }
    }
}
