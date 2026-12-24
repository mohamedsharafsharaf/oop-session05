namespace o_o_p01
{
    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string shipmentType = shipment.GetType().Name
                .Replace("Shipment", "");

            string status = ((ITrackable)shipment).GetTrackingStatus();

            if (status.Contains("Delivered"))
                status = "Delivered";
            else if (status.Contains("Out for Delivery"))
                status = "Out For Delivery";
            else
                status = "In Transit";

            return $"{shipment.TrackingCode} | {shipmentType} | {shipment.Weight} KG | {status}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return ((ITrackable)shipment)
                .GetTrackingStatus()
                .Contains("Delivered");
        }
    }
}