
using QRCoder;

namespace Tazkara.Services;

public class QrCodeService
{
    public byte[] Generate(string ticketCode)
    {
        if (string.IsNullOrWhiteSpace(ticketCode))
        {
            throw new ArgumentException(
                "Le code du billet est obligatoire.",
                nameof(ticketCode));
        }

        if (ticketCode.Length != 64 ||
            !ticketCode.All(Uri.IsHexDigit))
        {
            throw new ArgumentException(
                "Le format du code du billet est invalide.",
                nameof(ticketCode));
        }

        using var generator = new QRCodeGenerator();

        using var qrCodeData = generator.CreateQrCode(
            ticketCode,
            QRCodeGenerator.ECCLevel.Q);

        using var qrCode = new PngByteQRCode(qrCodeData);

        return qrCode.GetGraphic(10);
    }
}
