using little_share_api.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace little_share_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NetworkController : ControllerBase
    {
        [HttpGet("ip-info")]
        public IActionResult GetNetworkInfo()
        {
            var localIP = NetworkHelper.GetLocalIPAddress();
            var allIPs = NetworkHelper.GetAllIPAddresses();
            var sampleQRUrl = NetworkHelper.GetPublicUrl("/Public/ConfirmAttendance?QRCode=SAMPLE-QR-CODE", 7069);

            return Ok(new
            {
                LocalIP = localIP,
                AllIPAddresses = allIPs,
                SampleQRUrl = sampleQRUrl,
                Timestamp = DateTime.Now,
                Message = "Network information for QR Code generation"
            });
        }

        [HttpGet("test-qr/{qrCode}")]
        public IActionResult TestQRCode(string qrCode)
        {
            var qrUrl = NetworkHelper.GetPublicUrl($"/Public/ConfirmAttendance?QRCode={qrCode}", 7069);
            var qrImageUrl = $"https://api.qrserver.com/v1/create-qr-code/?size=300x300&data={Uri.EscapeDataString(qrUrl)}";

            return Ok(new
            {
                QRCode = qrCode,
                QRUrl = qrUrl,
                QRImageUrl = qrImageUrl,
                Instructions = new[]
                {
                    "1. Đảm bảo điện thoại và máy tính cùng mạng WiFi",
                    "2. Quét QR code bằng camera điện thoại",
                    "3. QR code sẽ mở trang xác nhận điểm danh",
                    "4. Nếu không mở được, kiểm tra firewall và port 7069"
                }
            });
        }
    }
}