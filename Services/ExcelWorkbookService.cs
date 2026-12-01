using System.IO.Compression;
using System.Xml;
using System.Xml.Linq;
using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class ExcelWorkbookService
{
    public const int MaxExcelColumns = 16384; // XFD
    public const long MaxXmlPartBytes = 64L * 1024 * 1024;
    public const long MaxXmlCharacters = 32L * 1024 * 1024;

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
        var relationshipMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var element in relationships.Root?.Elements(PackageRelNs + "Relationship") ?? [])
        {
            var id = element.Attribute("Id")?.Value ?? string.Empty;
            var target = element.Attribute("Target")?.Value ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(id) && !string.IsNullOrWhiteSpace(target))
            {
                relationshipMap[id] = NormalizeWorksheetPath(target);
            }
        }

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

        var document = LoadSafeXmlEntry(entry);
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
        var letterCount = 0;
        foreach (var ch in reference)
        {
            var upper = char.ToUpperInvariant(ch);
            if (upper is >= 'A' and <= 'Z')
            {
                letterCount++;
                if (letterCount > 3)
                {
                    throw new InvalidOperationException($"Excel column reference exceeds maximum supported column (XFD): {reference}");
                }

                column = (column * 26) + (upper - 'A' + 1);
                continue;
            }

            break;
        }

        if (letterCount == 0)
        {
            return -1;
        }

        if (column > MaxExcelColumns)
        {
            throw new InvalidOperationException($"Excel column reference exceeds maximum supported column (XFD): {reference}");
        }

        return column - 1;
    }

    private static XDocument LoadXml(ZipArchive archive, string path)
    {
        var normalizedPath = path.Replace('\\', '/');
        var entry = archive.GetEntry(normalizedPath);
        if (entry is null)
        {
            throw new InvalidOperationException($"Workbook part not found: {path}");
        }

        return LoadSafeXmlEntry(entry);
    }

    private static XDocument LoadSafeXmlEntry(ZipArchiveEntry entry)
    {
        if (entry.Length > MaxXmlPartBytes)
        {
            throw new InvalidOperationException($"Workbook XML part '{entry.FullName}' exceeds size limit ({MaxXmlPartBytes / (1024 * 1024)} MB).");
        }

        using var rawStream = entry.Open();
        using var boundedStream = new BoundedReadStream(rawStream, MaxXmlPartBytes, entry.FullName);
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            MaxCharactersFromEntities = 1024,
            MaxCharactersInDocument = MaxXmlCharacters
        };

        using var xmlReader = XmlReader.Create(boundedStream, settings);
        return XDocument.Load(xmlReader);
    }

    private static string NormalizeWorksheetPath(string target)
    {
        var normalized = target.Replace('\\', '/');
        var rawPath = normalized.StartsWith("/xl/", StringComparison.OrdinalIgnoreCase)
            ? normalized.TrimStart('/')
            : normalized.StartsWith("xl/", StringComparison.OrdinalIgnoreCase)
                ? normalized
                : normalized.StartsWith('/')
                    ? normalized.TrimStart('/')
                    : $"xl/{normalized.TrimStart('/')}";

        var segments = new List<string>();
        foreach (var part in rawPath.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            if (part == ".")
            {
                continue;
            }

            if (part == "..")
            {
                if (segments.Count == 0)
                {
                    throw new InvalidOperationException($"Invalid worksheet path in workbook relationships: {target}");
                }

                segments.RemoveAt(segments.Count - 1);
                continue;
            }

            segments.Add(part);
        }

        var resolved = string.Join("/", segments);
        if (!resolved.StartsWith("xl/", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"Invalid worksheet path outside xl/ package root: {target}");
        }

        return resolved;
    }

    private sealed class BoundedReadStream(Stream inner, long maxBytes, string entryName) : Stream
    {
        private long _totalRead;

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position
        {
            get => _totalRead;
            set => throw new NotSupportedException();
        }

        public override void Flush()
        {
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            var read = inner.Read(buffer, offset, count);
            _totalRead += read;
            if (_totalRead > maxBytes)
            {
                throw new InvalidOperationException($"Workbook XML part '{entryName}' exceeds size limit ({maxBytes / (1024 * 1024)} MB).");
            }

            return read;
        }

        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
}
