namespace o_o_p01
{
    public abstract partial class Shipment
    {
        public void PrintShipmentInfo()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
        }
        partial void OnShipmentCreated()
        {
            Console.WriteLine("Shipment Created Successfully");
        }
    }
}