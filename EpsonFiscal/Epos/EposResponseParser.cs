using System.Globalization;
using System.Xml;
using EpsonFiscal.Abstractions;

namespace EpsonFiscal.Epos;

public static class EposResponseParser
{
    public static EpsonFiscalResult Parse(string responseXml)
    {
        var baseResult = new EpsonFiscalResult { RawXml = responseXml };

        try
        {
            var doc = new XmlDocument { PreserveWhitespace = true, XmlResolver = null };
            doc.LoadXml(responseXml);

            var nsmgr = new XmlNamespaceManager(doc.NameTable);
            nsmgr.AddNamespace("soapenv", "http://schemas.xmlsoap.org/soap/envelope/");

            string? X(string xp)
            {
                var node = doc.SelectSingleNode(xp, nsmgr);
                if (node is XmlAttribute a) return a.Value;
                return node?.InnerText;
            }

            var successStr = X("//soapenv:Body/response/@success");
            var success = string.Equals(successStr, "true", StringComparison.OrdinalIgnoreCase);

            return baseResult with
            {
                Success = success,
                Status = TryInt(X("//soapenv:Body/response/@status")),
                Code = X("//soapenv:Body/response/@code"),

                LastCommand = TryInt(X("//soapenv:Body/response/addInfo/lastCommand")),
                PrinterStatus = TryInt(X("//soapenv:Body/response/addInfo/printerStatus")),

                FiscalReceiptNumber = TryInt(X("//soapenv:Body/response/addInfo/fiscalReceiptNumber")),
                ZReportNumber = TryInt(X("//soapenv:Body/response/addInfo/zRepNumber")),

                TotalAmount = TryEuro(X("//soapenv:Body/response/addInfo/fiscalReceiptAmount")),

                FiscalDateTime = TryFiscalDateTime(
                    X("//soapenv:Body/response/addInfo/fiscalReceiptDate"),
                    X("//soapenv:Body/response/addInfo/fiscalReceiptTime"))
            };
        }
        catch (Exception ex)
        {
            return baseResult with
            {
                Success = false,
                ErrorMessage = $"Parse error: {ex.Message}"
            };
        }
    }

    public static string? GetResponseData(string responseXml)
    {
        var doc = new XmlDocument() { XmlResolver = null };
        doc.LoadXml(responseXml);

        var nsmgr = new XmlNamespaceManager(doc.NameTable);
        nsmgr.AddNamespace("soapenv", "http://schemas.xmlsoap.org/soap/envelope/");

        var node = doc.SelectSingleNode("//soapenv:Body/response/addInfo/responseData", nsmgr);
        return node?.InnerText;
    }

    private static int? TryInt(string? s)
        => int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) ? v : null;

    private static decimal? TryEuro(string? s)
    {
        if (!decimal.TryParse(s?.Replace(',', '.'), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var v))
            return null;

        return v;
    }

    private static DateTime? TryFiscalDateTime(string? date, string? time)
    {
        if (string.IsNullOrWhiteSpace(date) || string.IsNullOrWhiteSpace(time))
            return null;

        // Epson varia spesso: qui copriamo 2 formati comuni.
        var candidates = new[]
        {
            ("d/M/yyyy HH:mm:ss", $"{date} {time}"),
            ("d/M/yyyy HHmmss", $"{date} {time}"),
            ("d/M/yyyy HH:mm", $"{date} {time}")
        };

        foreach (var (fmt, value) in candidates)
        {
            if (DateTime.TryParseExact(value, fmt, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                return dt;
        }

        return null;
    }
}
