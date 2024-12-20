using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using HelpdeskViewModels;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using iText.Layout.Borders;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.IO.Image;
using iText.Kernel.Geom;

namespace HelpdeskWebsite.Reports
{ /// <summary>
  /// Generates a PDF report of help desk calls using the iText library.
  /// </summary>
    public class CallReport
    {/// <summary>
     /// Generates a call report PDF and saves it to the specified path.
     /// </summary>
     /// <param name="calls">List of CallViewModel objects containing call data.</param>
     /// <param name="rootPath">Root path for saving the PDF file and accessing resources.</param>
        public async Task GenerateReport(List<CallViewModel> calls, string rootPath)
        {
            await Task.Run(() =>
            {
                // Create page in landscape orientation
                PageSize pg = PageSize.A4.Rotate();

                PdfWriter writer = new(rootPath + "/pdfs/callreport.pdf",
                    new WriterProperties().SetPdfVersion(PdfVersion.PDF_2_0));
                PdfDocument pdf = new(writer);
                Document document = new(pdf, pg);

                // Add logo at the top of the page
                Image logo = new Image(ImageDataFactory.Create(rootPath + "/img/hdlogo.png"));
                float logoWidth = 150;
                float logoHeight = 150;
                float pageWidth = pg.GetWidth();
                float xPosition = (pageWidth - logoWidth) / 2;

                document.Add(logo
                    .ScaleAbsolute(logoWidth, logoHeight)
                    .SetFixedPosition(xPosition, 400)); // Moved higher up

                // Add significant spacing after logo
                document.Add(new Paragraph("\n\n\n\n\n\n")); // Added more newlines for spacing

                // Add title with spacing
                var helvetica = PdfFontFactory.CreateFont(StandardFontFamilies.HELVETICA);
                document.Add(new Paragraph("Help Desk Call Report")
                    .SetFont(helvetica)
                    .SetFontSize(24)
                    .SetBold()
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginTop(60)); // Added explicit margin top

                // Add spacing after title
                document.Add(new Paragraph("\n"));

                // Create table with 6 columns
                Table table = new(6);
                table.SetWidth(UnitValue.CreatePercentValue(95))
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetHorizontalAlignment(HorizontalAlignment.CENTER)
                    .SetMarginTop(20); // Added margin top to table

                // Style for header cells
                Cell headerCell = new Cell()
                    .SetBackgroundColor(new iText.Kernel.Colors.DeviceRgb(240, 240, 240))
                    .SetBorder(Border.NO_BORDER)
                    .SetPaddingTop(8)
                    .SetPaddingBottom(8);

                // Add headers
                string[] headers = { "Employee", "Problem", "Technician", "Date Opened", "Status", "Date Closed" };
                foreach (string header in headers)
                {
                    table.AddHeaderCell(headerCell.Clone(true)
                        .Add(new Paragraph(header)
                        .SetFontSize(12)
                        .SetBold()
                        .SetTextAlignment(TextAlignment.LEFT)));
                }

                // Add call data
                foreach (var call in calls)
                {
                    // Employee name
                    table.AddCell(new Cell()
                        .SetBorder(Border.NO_BORDER)
                        .SetPadding(8)
                        .Add(new Paragraph(call.EmployeeName ?? "")
                        .SetFontSize(10)
                        .SetTextAlignment(TextAlignment.LEFT)));

                    // Problem description
                    table.AddCell(new Cell()
                        .SetBorder(Border.NO_BORDER)
                        .SetPadding(8)
                        .Add(new Paragraph(call.ProblemDescription ?? "")
                        .SetFontSize(10)
                        .SetTextAlignment(TextAlignment.LEFT)));

                    // Technician name
                    table.AddCell(new Cell()
                        .SetBorder(Border.NO_BORDER)
                        .SetPadding(8)
                        .Add(new Paragraph(call.TechName ?? "")
                        .SetFontSize(10)
                        .SetTextAlignment(TextAlignment.LEFT)));

                    // Date opened
                    table.AddCell(new Cell()
                        .SetBorder(Border.NO_BORDER)
                        .SetPadding(8)
                        .Add(new Paragraph(call.DateOpened.ToShortDateString())
                        .SetFontSize(10)
                        .SetTextAlignment(TextAlignment.LEFT)));

                    // Status
                    table.AddCell(new Cell()
                        .SetBorder(Border.NO_BORDER)
                        .SetPadding(8)
                        .Add(new Paragraph(call.OpenStatus ? "Open" : "Closed")
                        .SetFontSize(10)
                        .SetTextAlignment(TextAlignment.LEFT)));

                    // Date closed
                    table.AddCell(new Cell()
                        .SetBorder(Border.NO_BORDER)
                        .SetPadding(8)
                        .Add(new Paragraph(call.DateClosed.HasValue ? call.DateClosed.Value.ToShortDateString() : "-")
                        .SetFontSize(10)
                        .SetTextAlignment(TextAlignment.LEFT)));
                }

                document.Add(table);

                // Add date at bottom
                document.Add(new Paragraph("\n"));
                document.Add(new Paragraph("Call report generated on - " + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"))
                    .SetFontSize(8)
                    .SetTextAlignment(TextAlignment.CENTER));

                document.Close();
            });
        }
    }
}