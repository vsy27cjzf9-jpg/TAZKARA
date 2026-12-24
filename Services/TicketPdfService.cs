
using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Tazkara.Models;

namespace Tazkara.Services;

public class TicketPdfService
{
    private readonly QrCodeService _qrCodeService;

    public TicketPdfService(QrCodeService qrCodeService)
    {
        _qrCodeService = qrCodeService;
    }

    public byte[] Generate(Ticket ticket)
    {
        var line = ticket.ReservationLine;
        var reservation = line.Reservation;
        var eventEntity = reservation.Event;

        var culture = CultureInfo.GetCultureInfo("fr-FR");

        byte[] qrCode = _qrCodeService.Generate(ticket.Code);

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A5);
                page.Margin(0);
                page.PageColor(Colors.White);

                page.DefaultTextStyle(style =>
                    style.FontSize(10)
                         .FontColor("#111827"));

                // En-tête
                page.Header()
                    .Background("#080B12")
                    .Padding(25)
                    .Column(column =>
                    {
                        column.Spacing(12);

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text(text =>
                            {
                                text.Span("TAZ")
                                    .FontSize(25)
                                    .Bold()
                                    .FontColor(Colors.White);

                                text.Span("KARA")
                                    .FontSize(25)
                                    .Bold()
                                    .FontColor("#3B82F6");
                            });

                            row.ConstantItem(65)
                                .AlignRight()
                                .AlignMiddle()
                                .Text("E-TICKET")
                                .FontColor("#94A3B8")
                                .FontSize(9);
                        });

                        column.Item()
                            .Text(line.TicketType.Name.ToUpperInvariant())
                            .Bold()
                            .FontColor("#60A5FA");

                        column.Item()
                            .Text(eventEntity.Title)
                            .FontSize(22)
                            .Bold()
                            .FontColor(Colors.White);

                        column.Item()
                            .Text("Votre prochaine expérience commence ici.")
                            .FontSize(9)
                            .FontColor("#94A3B8");
                    });

                // Contenu principal
                page.Content()
                    .Padding(22)
                    .Column(column =>
                    {
                        column.Spacing(12);

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Column(info =>
                            {
                                info.Item().Text("DATE")
                                    .FontSize(8)
                                    .FontColor("#64748B");

                                info.Item()
                                    .Text(eventEntity.StartDate
                                        .ToString("dd MMMM yyyy", culture))
                                    .Bold();

                                info.Item()
                                    .Text(eventEntity.StartDate
                                        .ToString("HH:mm"));
                            });

                            row.RelativeItem().Column(info =>
                            {
                                info.Item().Text("LIEU")
                                    .FontSize(8)
                                    .FontColor("#64748B");

                                info.Item()
                                    .Text(eventEntity.Location)
                                    .Bold();

                                info.Item().Text(eventEntity.City);
                            });
                        });

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Column(info =>
                            {
                                info.Item().Text("TITULAIRE")
                                    .FontSize(8)
                                    .FontColor("#64748B");

                                info.Item()
                                    .Text(
                                        $"{reservation.Client.FirstName} " +
                                        $"{reservation.Client.LastName}")
                                    .Bold();
                            });

                            row.RelativeItem().Column(info =>
                            {
                                info.Item().Text("PRIX DU BILLET")
                                    .FontSize(8)
                                    .FontColor("#64748B");

                                info.Item()
                                    .Text(
                                        $"{line.UnitPrice.ToString("N2", culture)} DH")
                                    .Bold()
                                    .FontColor("#2563EB");
                            });
                        });

                        column.Item()
                            .LineHorizontal(1)
                            .LineColor("#E2E8F0");

                        // QR Code individuel
                        column.Item()
                            .AlignCenter()
                            .Text("QR CODE D'ACCÈS")
                            .FontSize(10)
                            .Bold();

                        column.Item()
                            .AlignCenter()
                            .Width(125)
                            .Image(qrCode);

                        column.Item()
                            .AlignCenter()
                            .Text("Présentez ce QR Code à l'entrée.")
                            .FontSize(9)
                            .FontColor("#64748B");

                        column.Item()
                            .AlignCenter()
                            .Text(ticket.Id.ToString("N")
                                .ToUpperInvariant())
                            .FontSize(8)
                            .FontColor("#475569");

                        column.Item()
                            .LineHorizontal(1)
                            .LineColor("#E2E8F0");

                        column.Item()
                            .Background("#EFF6FF")
                            .Padding(10)
                            .Text(
                                "Billet individuel et confidentiel. " +
                                "Ne partagez pas votre QR Code. " +
                                "Paiement simulé : aucun montant réel débité.")
                            .FontSize(8)
                            .FontColor("#1E40AF");
                    });

                // Pied de page
                page.Footer()
                    .Background("#2563EB")
                    .Padding(12)
                    .AlignCenter()
                    .Text("TAZKARA — EVENT TICKETING PLATFORM")
                    .FontSize(9)
                    .Bold()
                    .FontColor(Colors.White);
            });
        }).GeneratePdf();
    }
}
