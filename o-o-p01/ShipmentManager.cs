namespace o_o_p01
{
    public static class ShipmentManager
    {
        public static int TotalShipments { get; private set; }

        static ShipmentManager()
        {
            TotalShipments = 0;
        }

        public static void AddShipment()
        {
            TotalShipments++;
        }

        public static void PrintTotalShipments()
        {
            Console.WriteLine($"Total Shipments: {TotalShipments}");
        }
    }
}