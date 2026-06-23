using System;
using CrimeManagement.Application.Interfaces.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CrimeManagement.Infrastructure.PDF;

public class PdfService : IPdfService
{
    public byte[] GenerateIncidentReport(
        string incidentNumber,
        string title,
        string description,
        string status)
    {
        QuestPDF.Settings.License =
            LicenseType.Community;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(30);

                page.Header()
                    .Text("Incident Report")
                    .FontSize(20)
                    .Bold();

                page.Content()
                    .Column(column =>
                    {
                        column.Item()
                            .Text($"Incident Number: {incidentNumber}");

                        column.Item()
                            .Text($"Title: {title}");

                        column.Item()
                            .Text($"Description: {description}");

                        column.Item()
                            .Text($"Status: {status}");
                    });

                page.Footer()
                    .AlignCenter()
                    .Text($"Generated on {DateTime.Now}");
            });
        }).GeneratePdf();
    }
}
