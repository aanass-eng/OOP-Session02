using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    internal class InternationalShipment : Shipment
    {
        private string _destinationCountry;

        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set { _destinationCountry = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("value cannot be null") : value; }
        }


        private decimal _customsFee;

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set { _customsFee = value >= 0 ? value : throw new ArgumentException("value cannot be less than or equal 0"); }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }
            public InternationalShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination, decimal CustomsFee) : base(TrackingCode)
        {
            this.Description = Description;
            this.Weight = Weight;
            this.DeliveryFee = DeliveryFee;
            this.Destination = Destination;
            this.CustomsFee = CustomsFee;
        }
    }
    
}
