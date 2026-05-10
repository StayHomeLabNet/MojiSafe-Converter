using System.IO.Compression;
using System.Xml.Linq;
using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class ExcelWorkbookService
{
    private static readonly XNamespace MainNs = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private static readonly XNamespace RelNs = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
    private static readonly XNamespace PackageRelNs = "http://schemas.openxmlformats.org/package/2006/relationships";

    public List<ExcelSheetInfo> ListSheets(string workbookPath)
    {
        using var archive = ZipFile.OpenRead(workbookPath);
        return LoadSheets(archive);
    }

    public string ResolveSheetName(string workbookPath, string? requestedSheetName)
    {
        using var archive = ZipFile.OpenRead(workbookPath);
        var sheets = LoadSheets(archive);
        return ResolveSheet(sheets, requestedSheetName).Name;
    }

    public List<string[]> ReadSheetRows(string workbookPath, string? requestedSheetName)
    {
        using var archive = ZipFile.OpenRead(workbookPath);
        var sheets = LoadSheets(archive);
        var sheet = ResolveSheet(sheets, requestedSheetName);
        var sharedStrings = LoadSharedStrings(archive);
        return LoadRows(archive, sheet.Path, sharedStrings);
    }

    private static ExcelSheetInfo ResolveSheet(IReadOnlyList<ExcelSheetInfo> sheets, string? requestedSheetName)
    {
        if (sheets.Count == 0)
        {
            throw new InvalidOperationException("No worksheets were found in the Excel file.");
        }

        if (string.IsNullOrWhiteSpace(requestedSheetName))
        {
            if (sheets.Count == 1)
            {
                return sheets[0];
            }

            throw new InvalidOperationException("Select a worksheet before processing this Excel file.");
        }

        var sheet = sheets.FirstOrDefault(x => string.Equals(x.Name, requestedSheetName, StringComparison.OrdinalIgnoreCase));
        if (sheet is null)
        {
            throw new InvalidOperationException($"Worksheet not found: {requestedSheetName}");
        }

        return sheet;
    }

    private static List<ExcelSheetInfo> LoadSheets(ZipArchive archive)
    {
        var workbook = LoadXml(archive, "xl/workbook.xml");
        var relationships = LoadXml(archive, "xl/_rels/workbook.xml.rels");
        var relationshipMap = relationships.Root?
            .Elements(PackageRelNs + "Relationship")
            .ToDictionary(
                element => element.Attribute("Id")?.Value ?? string.Empty,
                element => NormalizeWorksheetPath(element.Attribute("Target")?.Value ?? string.Empty),
                StringComparer.OrdinalIgnoreCase)
            ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        var result = new List<ExcelSheetInfo>();
        foreach (var sheetElement in workbook.Root?.Element(MainNs + "sheets")?.Elements(MainNs + "sheet") ?? [])
        {
            var name = sheetElement.Attribute("name")?.Value ?? string.Empty;
            var relationshipId = sheetElement.Attribute(RelNs + "id")?.Value ?? string.Empty;
            if (string.IsNullOrWhiteSpace(name) || !relationshipMap.TryGetValue(relationshipId, out var path))
            {
                continue;
            }

            result.Add(new ExcelSheetInfo
            {
                Name = name,
                Path = path
            });
        }

        return result;
    }

    private static List<string> LoadSharedStrings(ZipArchive archive)
    {
        var entry = archive.GetEntry("xl/sharedStrings.xml");
        if (entry is null)
        {
            return [];
        }

        using var stream = entry.Open();
        var document = XDocument.Load(stream);
        return document.Root?
            .Elements(MainNs + "si")
            .Select(ReadSharedStringItem)
            .ToList()
            ?? [];
    }

    private static string ReadSharedStringItem(XElement item)
    {
        var direct = item.Element(MainNs + "t");
        if (direct is not null)
        {
            return direct.Value;
        }

        return string.Concat(item
            .Elements(MainNs + "r")
            .Select(run => run.Element(MainNs + "t")?.Value ?? string.Empty));
    }

    private static List<string[]> LoadRows(ZipArchive archive, string worksheetPath, IReadOnlyList<string> sharedStrings)
    {
        var worksheet = LoadXml(archive, worksheetPath);
        var rows = new List<string[]>();
        foreach (var rowElement in worksheet.Root?.Element(MainNs + "sheetData")?.Elements(MainNs + "row") ?? [])
        {
            var values = new Dictionary<int, string>();
            var maxColumnIndex = -1;
            foreach (var cellElement in rowElement.Elements(MainNs + "c"))
            {
                var reference = cellElement.Attribute("r")?.Value ?? string.Empty;
                var columnIndex = ParseColumnIndex(reference);
                if (columnIndex < 0)
                {
                    continue;
                }

                values[columnIndex] = ReadCellValue(cellElement, sharedStrings);
                maxColumnIndex = Math.Max(maxColumnIndex, columnIndex);
            }

            if (maxColumnIndex < 0)
            {
                rows.Add([]);
                continue;
            }

            var row = new string[maxColumnIndex + 1];
            for (var i = 0; i <= maxColumnIndex; i++)
            {
                row[i] = values.TryGetValue(i, out var value) ? value : string.Empty;
            }

            rows.Add(row);
        }

        return rows;
    }

    private static string ReadCellValue(XElement cellElement, IReadOnlyList<string> sharedStrings)
    {
        var type = cellElement.Attribute("t")?.Value ?? string.Empty;
        return type switch
        {
            "s" => ReadSharedString(cellElement, sharedStrings),
            "inlineStr" => cellElement.Element(MainNs + "is")?.Value ?? string.Empty,
            "b" => ReadBoolean(cellElement),
            _ => cellElement.Element(MainNs + "v")?.Value ?? string.Empty
        };
    }

    private static string ReadSharedString(XElement cellElement, IReadOnlyList<string> sharedStrings)
    {
        var indexText = cellElement.Element(MainNs + "v")?.Value ?? string.Empty;
        return int.TryParse(indexText, out var index) && index >= 0 && index < sharedStrings.Count
            ? sharedStrings[index]
            : string.Empty;
    }

    private static string ReadBoolean(XElement cellElement)
    {
        var value = cellElement.Element(MainNs + "v")?.Value ?? string.Empty;
        return value == "1" ? "TRUE" : "FALSE";
    }

    private static int ParseColumnIndex(string reference)
    {
        if (string.IsNullOrWhiteSpace(reference))
        {
            return -1;
        }

        var column = 0;
        var found = false;
        foreach (var ch in reference)
        {
            if (char.IsLetter(ch))
            {
                column = (column * 26) + (char.ToUpperInvariant(ch) - 'A' + 1);
                found = true;
                continue;
            }

            break;
        }

        return found ? column - 1 : -1;
    }

    private static XDocument LoadXml(ZipArchive archive, string path)
    {
        var entry = archive.GetEntry(path.Replace('\\', '/'));
        if (entry is null)
        {
            throw new InvalidOperationException($"Workbook part not found: {path}");
        }

        using var stream = entry.Open();
        return XDocument.Load(stream);
    }

    private static string NormalizeWorksheetPath(string target)
    {
        var normalized = target.Replace('\\', '/');
        if (normalized.StartsWith("/xl/", StringComparison.OrdinalIgnoreCase))
        {
            return normalized.TrimStart('/');
        }

        if (normalized.StartsWith("xl/", StringComparison.OrdinalIgnoreCase))
        {
            return normalized;
        }

        if (normalized.StartsWith("/"))
        {
            return normalized.TrimStart('/');
        }

        return $"xl/{normalized.TrimStart('/')}";
    }
}
