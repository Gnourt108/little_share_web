using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace little_share_api.Helpers
{
    public static class NetworkHelper
    {
        /// <summary>
        /// Lấy IP address thực của máy tính (không phải localhost)
        /// </summary>
        public static string GetLocalIPAddress()
        {
            try
            {
                // Lấy tất cả network interfaces
                var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(ni => ni.OperationalStatus == OperationalStatus.Up && 
                                ni.NetworkInterfaceType != NetworkInterfaceType.Loopback);

                foreach (var networkInterface in networkInterfaces)
                {
                    var properties = networkInterface.GetIPProperties();
                    var addresses = properties.UnicastAddresses
                        .Where(ua => ua.Address.AddressFamily == AddressFamily.InterNetwork && 
                                    !IPAddress.IsLoopback(ua.Address))
                        .Select(ua => ua.Address);

                    foreach (var address in addresses)
                    {
                        // Ưu tiên IP private (192.168.x.x, 10.x.x.x, 172.16-31.x.x)
                        if (IsPrivateIP(address))
                        {
                            return address.ToString();
                        }
                    }
                }

                // Fallback: lấy IP đầu tiên không phải loopback
                var host = Dns.GetHostEntry(Dns.GetHostName());
                var localIP = host.AddressList
                    .FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork && 
                                         !IPAddress.IsLoopback(ip));

                return localIP?.ToString() ?? "localhost";
            }
            catch
            {
                return "localhost";
            }
        }

        /// <summary>
        /// Kiểm tra xem IP có phải là private IP không
        /// </summary>
        private static bool IsPrivateIP(IPAddress ip)
        {
            var bytes = ip.GetAddressBytes();
            
            // 10.0.0.0 - 10.255.255.255
            if (bytes[0] == 10)
                return true;
                
            // 172.16.0.0 - 172.31.255.255
            if (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31)
                return true;
                
            // 192.168.0.0 - 192.168.255.255
            if (bytes[0] == 192 && bytes[1] == 168)
                return true;
                
            return false;
        }

        /// <summary>
        /// Tạo public URL cho QR code (sử dụng IP thực thay vì localhost)
        /// </summary>
        public static string GetPublicUrl(string path = "", int port = 7069)
        {
            var localIP = GetLocalIPAddress();
            var url = $"http://{localIP}:{port}{path}";
            
            Console.WriteLine($"🌐 Generated public URL: {url}");
            return url;
        }

        /// <summary>
        /// Lấy tất cả IP addresses có thể dùng (để debug)
        /// </summary>
        public static List<string> GetAllIPAddresses()
        {
            var addresses = new List<string>();
            
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        addresses.Add(ip.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting IP addresses: {ex.Message}");
            }
            
            return addresses;
        }
    }
}