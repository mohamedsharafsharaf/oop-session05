
namespace o_o_p01
{
    public abstract partial class Shipment
    {
        private string _trackingStatus = "In Transit";

        public string TrackingStatus
        {
            get { return _trackingStatus; }
        }

        public string GetTrackingStatus()
        {
            return _trackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (!string.IsNullOrWhiteSpace(newStatus))
            {
                if (_trackingStatus != newStatus)
                {
                    _trackingStatus = newStatus;
                    OnTrackingStatusChanged(newStatus);
                }
            }
        }
    }
}
