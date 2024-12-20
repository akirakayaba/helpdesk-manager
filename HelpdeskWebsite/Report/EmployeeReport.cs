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
{/// <summary>
 /// Generates a PDF report of current employees using the iText library.
 /// </summary>
    public class EmployeeReport
    {/// <summary>
     /// Generates an employee report PDF and saves it to the specified path.
     /// </summary>
     /// <param name="employee">List of EmployeeViewModel objects containing employee data.</param>
     /// <param name="rootPath">Root path for saving the PDF file and accessing resources.</param>
        public async Task GenerateReport(List<EmployeeViewModel> employee, string rootPath)
        {
            await Task.Run(() =>
            {// Set up PDF document properties and page size.
                PageSize pg = PageSize.A4;
                // Create a writer with PDF 2.0 version for the output file.
                PdfWriter writer = new(rootPath + "/pdfs/employeereport.pdf",
                    new WriterProperties().SetPdfVersion(PdfVersion.PDF_2_0));
                PdfDocument pdf = new(writer);
                Document document = new(pdf);

                // Add logo with proper scaling and positioning
                Image logo = new Image(ImageDataFactory.Create(rootPath + "/img/hdlogo.png"));
                float logoWidth = 150; // Reduced width for better appearance
                float logoHeight = 150; // Maintain aspect ratio
                float pageWidth = pg.GetWidth();
                float xPosition = (pageWidth - logoWidth) / 2;

                document.Add(logo
                  .ScaleAbsolute(logoWidth, logoHeight)
                  .SetFixedPosition(xPosition, 650)); // Moved down from 700

                // Add more spacing after logo
                document.Add(new Paragraph("\n\n\n\n\n\n\n")); // Added more newlines


                // Add title
                var helvetica = PdfFontFactory.CreateFont(StandardFontFamilies.HELVETICA);
                document.Add(new Paragraph("Current Employees")
                    .SetFont(helvetica)
                    .SetFontSize(24)
                    .SetBold()
                    .SetMarginTop(100)
                    .SetTextAlignment(TextAlignment.CENTER));

                // Add spacing after title
                document.Add(new Paragraph("\n"));

                // Create and configure table with proper width
                Table table = new(3);
                table.SetWidth(UnitValue.CreatePercentValue(90)) // Slightly narrower table
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetHorizontalAlignment(HorizontalAlignment.CENTER);

                // Add headers
                Cell headerCell = new Cell()
                    .SetBackgroundColor(new iText.Kernel.Colors.DeviceRgb(240, 240, 240))
                    .SetBorder(Border.NO_BORDER)
                    .SetPaddingTop(8)
                    .SetPaddingBottom(8);
                // Add Title header.
                table.AddHeaderCell(headerCell.Clone(true)
                    .Add(new Paragraph("Title")
                    .SetFontSize(14)
                    .SetBold()
                    .SetTextAlignment(TextAlignment.LEFT)));
                // Add First Name header.
                table.AddHeaderCell(headerCell.Clone(true)
                    .Add(new Paragraph("First Name")
                    .SetFontSize(14)
                    .SetBold()
                    .SetTextAlignment(TextAlignment.LEFT)));
                // Add Last Name header.
                table.AddHeaderCell(headerCell.Clone(true)
                    .Add(new Paragraph("Last Name")
                    .SetFontSize(14)
                    .SetBold()
                    .SetTextAlignment(TextAlignment.LEFT)));

                // Add employee data with improved spacing
                foreach (var emp in employee)
                {// Add Title cell.
                    table.AddCell(new Cell()
                        .SetBorder(Border.NO_BORDER)
                        .SetPadding(8)
                        .Add(new Paragraph(emp.Title ?? "")
                        .SetFontSize(12)
                        .SetTextAlignment(TextAlignment.LEFT)));
                    // Add First Name cell.
                    table.AddCell(new Cell()
                        .SetBorder(Border.NO_BORDER)
                        .SetPadding(8)
                        .Add(new Paragraph(emp.Firstname ?? "")
                        .SetFontSize(12)
                        .SetTextAlignment(TextAlignment.LEFT)));
                    // Add Last Name cell.
                    table.AddCell(new Cell()
                        .SetBorder(Border.NO_BORDER)
                        .SetPadding(8)
                        .Add(new Paragraph(emp.Lastname ?? "")
                        .SetFontSize(12)
                        .SetTextAlignment(TextAlignment.LEFT)));
                }
                // Add the table to the document.
                document.Add(table);

                // Add date at bottom with proper spacing
                document.Add(new Paragraph("\n"));
                document.Add(new Paragraph("Employee report written on - " + DateTime.Now)
                    .SetFontSize(8)
                    .SetTextAlignment(TextAlignment.CENTER));

                document.Close();
            });
        }
    }
}