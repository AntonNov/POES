using System.Text;
using ClosedXML.Excel;
using VoltageRegulatorApp.Models;

namespace VoltageRegulatorApp.Services;

public interface IRegulatorExporter
{
    byte[] ToCsv(IEnumerable<LinearRegulator> regulators);
    byte[] ToExcel(IEnumerable<LinearRegulator> regulators);
}

public class RegulatorExporter : IRegulatorExporter
{
    private static readonly string[] Headers =
    {
        "Название модели",
        "Выходное напряжение, В",
        "Макс. выходной ток, А",
        "Падение напряжения, В",
        "Мин. входное напряжение, В",
        "Макс. входное напряжение, В",
        "КПД, %"
    };

    public byte[] ToCsv(IEnumerable<LinearRegulator> regulators)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(';', Headers));

        foreach (var r in regulators)
        {
            sb.AppendLine(string.Join(';',
                Csv(r.RegulatorName),
                Csv(r.OutputVoltage),
                Csv(r.MaxOutputCurrent),
                Csv(r.DropoutVoltage),
                Csv(r.InputVoltageMin),
                Csv(r.InputVoltageMax),
                Csv(r.Efficiency)));
        }

        // BOM, чтобы Excel корректно распознал UTF-8 (кириллицу).
        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }

    public byte[] ToExcel(IEnumerable<LinearRegulator> regulators)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Стабилизаторы");

        for (int i = 0; i < Headers.Length; i++)
        {
            var cell = sheet.Cell(1, i + 1);
            cell.Value = Headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#e9ecef");
            cell.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
        }

        int row = 2;
        foreach (var r in regulators)
        {
            sheet.Cell(row, 1).Value = r.RegulatorName;
            sheet.Cell(row, 2).Value = r.OutputVoltage;
            sheet.Cell(row, 3).Value = r.MaxOutputCurrent;
            sheet.Cell(row, 4).Value = r.DropoutVoltage;
            sheet.Cell(row, 5).Value = r.InputVoltageMin;
            sheet.Cell(row, 6).Value = r.InputVoltageMax;
            sheet.Cell(row, 7).Value = r.Efficiency;
            row++;
        }

        sheet.Columns(2, 7).Style.NumberFormat.Format = "0.00";
        sheet.Column(7).Style.NumberFormat.Format = "0.0";
        sheet.Columns().AdjustToContents();
        sheet.SheetView.FreezeRows(1);

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static string Csv(string value)
    {
        if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
        {
            return '"' + value.Replace("\"", "\"\"") + '"';
        }
        return value;
    }

    private static string Csv(decimal value) => value.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture);
}
