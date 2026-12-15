using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    internal class ExpressShipment : Shipment
    {
        public ExpressShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination, decimal ExtraFee) : base(TrackingCode)
        {
            this.Description = Description;
            this.Weight = Weight;
            this.DeliveryFee = DeliveryFee;
            this.Destination = Destination;
            this.ExtraFee = ExtraFee;
        }

        private decimal _ExtraFee;

		public decimal ExtraFee
        {
			get { return _ExtraFee; }
			set { _ExtraFee = value>=0?value:throw new ArgumentException("value cannot be less than or equal 0"); }
		}

        public override decimal EstimatedCost {
            get {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            } 
        }


    }
}
