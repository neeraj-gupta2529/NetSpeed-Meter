using System.Linq;
using System.Net.NetworkInformation;

namespace Speed_Widget
{
    public class NetworkMonitor
    {
        private long _lastBytesReceived;
        private long _lastBytesSent;

        public NetworkMonitor()
        {
            UpdateTotalBytes(out _lastBytesReceived, out _lastBytesSent);
        }

        public (double DownloadBytesPerSec, double UploadBytesPerSec) GetSpeedAndReset()
        {
            UpdateTotalBytes(out long currentBytesReceived, out long currentBytesSent);
            double downloadSpeed = currentBytesReceived - _lastBytesReceived;
            double uploadSpeed = currentBytesSent - _lastBytesSent;
            _lastBytesReceived = currentBytesReceived;
            _lastBytesSent = currentBytesSent;
            return (downloadSpeed, uploadSpeed);
        }

        private void UpdateTotalBytes(out long received, out long sent)
        {
            var interfaces = NetworkInterface.GetAllNetworkInterfaces()
                .Where(ni => ni.OperationalStatus == OperationalStatus.Up);
            received = interfaces.Sum(ni => ni.GetIPv4Statistics().BytesReceived);
            sent = interfaces.Sum(ni => ni.GetIPv4Statistics().BytesSent);
        }

        public string FormatSpeed(double bytes)
        {
            if (bytes > 1048576) return $"{bytes / 1048576:0.00} Mb/s";
            if (bytes > 1024) return $"{bytes / 1024:0.00} KB/s";
            return $"{bytes} B/s";
        }
    }
}