# iText7 Installation and Usage Guide

## Introduction
iText7 is a powerful PDF library for creating, manipulating, and processing PDF documents in .NET applications.

## Installation

### Using NuGet Package Manager (Visual Studio)
1. Right-click on your project in Solution Explorer
2. Select "Manage NuGet Packages"
3. Search for "itext7"
4. Install the following packages:
   - `itext7` (core package)
   - `itext7.pdfhtml` (if you need HTML to PDF conversion)

### Using .NET CLI
```bash
dotnet add package itext7
dotnet add package itext7.pdfhtml    # Optional: for HTML to PDF conversion
```

### Using Package Manager Console
```powershell
Install-Package itext7
Install-Package itext7.pdfhtml    # Optional: for HTML to PDF conversion
```

## Required Namespaces
Add these namespaces to your C# file:
```csharp
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.IO.Image;
using iText.Kernel.Geom;
```

## Basic Usage Examples

### 1. Creating a Simple PDF Document
```csharp
public void CreateSimplePdf(string outputPath)
{
    using (PdfWriter writer = new PdfWriter(outputPath))
    {
        using (PdfDocument pdf = new PdfDocument(writer))
        {
            Document document = new Document(pdf);
            document.Add(new Paragraph("Hello World!"));
            document.Close();
        }
    }
}
```

### 2. Adding Tables
```csharp
public void CreateTablePdf(string outputPath)
{
    using (PdfWriter writer = new PdfWriter(outputPath))
    {
        using (PdfDocument pdf = new PdfDocument(writer))
        {
            Document document = new Document(pdf);
            
            Table table = new Table(3); // 3 columns
            table.AddCell("Name");
            table.AddCell("Age");
            table.AddCell("City");
            
            table.AddCell("John");
            table.AddCell("30");
            table.AddCell("New York");
            
            document.Add(table);
            document.Close();
        }
    }
}
```

### 3. Adding Images
```csharp
public void AddImageToPdf(string outputPath, string imagePath)
{
    using (PdfWriter writer = new PdfWriter(outputPath))
    {
        using (PdfDocument pdf = new PdfDocument(writer))
        {
            Document document = new Document(pdf);
            
            Image image = new Image(ImageDataFactory.Create(imagePath));
            document.Add(image);
            document.Close();
        }
    }
}
```

## Best Practices

1. **Resource Management**
   - Always use `using` statements for `PdfWriter` and `PdfDocument`
   - Call `document.Close()` after finishing document creation
   - Dispose of any resources properly

2. **Performance**
   - Create fonts once and reuse them
   - Use streaming for large documents
   - Consider using `PdfWriter.SetSmartMode(true)` for optimized PDFs

3. **Error Handling**
   ```csharp
   try
   {
       // PDF creation code
   }
   catch (IOException ex)
   {
       // Handle IO errors
   }
   catch (iText.IO.Exceptions.IOException ex)
   {
       // Handle iText-specific errors
   }
   ```

## Common Issues and Solutions

### 1. File Access Issues
```text
Problem: Unable to write PDF file
Solution: 
- Check write permissions in output directory
- Ensure file isn't open in another program
- Use absolute paths when running as service
```

### 2. Memory Issues
```text
Problem: OutOfMemoryException with large documents
Solution:
- Use streaming for large documents
- Implement proper resource disposal
- Consider breaking large documents into smaller ones
```

### 3. Font Issues
```text
Problem: Missing fonts or incorrect character display
Solution:
- Embed fonts explicitly
- Use standard PDF fonts when possible
- Verify font licensing for embedded fonts
```

## Licensing Considerations

- iText7 Community Edition is licensed under AGPL
- Commercial license required for closed-source applications
- Check licensing requirements at [iText Website](https://itextpdf.com/licensing)

## Sample Project Structure
```
YourProject/
├── Reports/
│   ├── PDFGenerator.cs
│   ├── ReportBase.cs
│   └── Templates/
├── Helpers/
│   └── PDFHelper.cs
└── Output/
    └── pdfs/
```

## Further Resources

- [iText7 Official Documentation](https://itextpdf.com/products/itext-7/itext-7-core)
- [iText7 API Reference](https://api.itextpdf.com/iText7/)
- [iText7 Examples on GitHub](https://github.com/itext/itext7)
- [iText7 Knowledge Base](https://kb.itextpdf.com/)