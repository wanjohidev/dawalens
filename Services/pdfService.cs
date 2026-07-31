using dawalens.Models.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QuestPDF.Companion;
using QuestPDF.Previewer;


namespace dawalens.Services
{
    public class pdfService
    {
        // QuestPDF License
        public pdfService()
        {
             QuestPDF.Settings.License = LicenseType.Community;
        }
        // Generate PDF Method
        public IDocument BuildDocument(DrugLabelDto drug)
        {
            return Document.Create(container =>
            {
                // Create a page
                container.Page(page =>
                {
                    // Page Setup
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    // Page Header
                    page.Header().Column(col =>
                    {
                        // Pharmacy Details
                        col.Item()
                            .Text("XYZ Pharmacy").AlignCenter()
                            .SemiBold()
                            .FontSize(24).FontColor(Colors.Black);
                        
                        col.Item()
                            .Text("Nairobi, Kenya").AlignCenter()
                            .SemiBold().Underline()
                            .FontSize(12).FontColor(Colors.Black);

                        col.Item()
                            .Text("Powered by DawaLens").AlignCenter()
                            .Italic().SemiBold().Underline()
                            .FontSize(12).FontColor(Colors.Black);
                        

                        // Drug Details
                        col.Item().PaddingTop(24)
                            .Text($"Drug Name: {drug.GenericName}")
                            .FontSize(16)
                            .Bold();

                        col.Item()
                            .Text($"Manufacturer: {drug.Manufacturer}")
                            .FontSize(16)
                            .Italic();
                    });

                    // Page Content
                    page.Content().PaddingVertical(12).Column(col =>
                    {
                        col.Spacing(10);
                        
                        // On usage
                        AddSection(col, "Purpose", drug.Purpose);
                        AddSection(col, "Active Ingredient", drug.ActiveIngredient);
                        AddSection(col, "Indications & Usage", drug.IndicationsAndUsage);
                        AddSection(col, "Dosage & Administration", drug.DosageAndAdministration);
                        AddSection(col, "Storage & Handling", drug.StorageAndHandling);

                        // Check before prescribing
                        AddSection(col, "When Using", drug.WhenUsing);
                        AddSection(col, "Ask a Doctor Before Use", drug.AskDoctor);

                        // Danger zone
                        AddDangerSection(col, "WARNINGS", drug.Warnings);
                        AddDangerSection(col, "PREGNANCY/BREASTFEEDING", drug.PregnancyOrBreastFeeding);
                        AddDangerSection(col, "DO NOT USE", drug.DoNotUse);
                        AddDangerSection(col, "STOP USE", drug.StopUse);
                    });

                    // Page Footer
                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Generated ");
                        x.Span(DateTime.Now.ToString("d MMM yyyy, h:mm tt"));
                        x.Span(" - For informational purposes only. Consult a doctor before use.");
                    
                    });
                });
            });            
        }
        
       

        // Helper Methods

        //1.
        // Only render a section if there is content
        // Keeps pdf clean when OpenFDA doesn't return a value for a field
        private static void AddSection(ColumnDescriptor col, string title, string? content)
        {
            if (string.IsNullOrWhiteSpace(content) || content == "N/A")
                return;

            col.Item().Column(c =>
            {
                c.Item().Text(title).Bold().FontSize(12);
                c.Item().Text(content).FontSize(10);
            });
        }

        // 2. 
        // Styled to stand out for critical fields
        private static void AddDangerSection(ColumnDescriptor col, string title, string? content)
        {
            if (string.IsNullOrWhiteSpace(content) || content == "N/A")
                return;

            col.Item()
                .Border(1).BorderColor(Colors.Red.Medium)
                .Padding(8)
                .Column(c =>
                {
                    c.Item().Text(title).Bold().FontSize(12).FontColor(Colors.Red.Darken1);
                    c.Item().Text(content).FontSize(10);
                });
        }

        // In Development Methods

        // 1. 
        // Generate PDF
        public byte[] GeneratePdf(DrugLabelDto drug)
        {
            var doc = BuildDocument(drug);
            return doc.GeneratePdf();
        }
        // 2.
        // Preview PDF
        public void PreviewInCompanion(DrugLabelDto drug)
        {
            var previewDoc = BuildDocument(drug);
            previewDoc.ShowInCompanion();
        }
    }
}