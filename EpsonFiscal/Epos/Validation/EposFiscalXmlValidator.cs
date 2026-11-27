using System.Xml;
using System.Globalization;
using System.Text.RegularExpressions;

namespace EpsonFiscal.Epos.Validation;

internal static class EposFiscalXmlValidator
{
    internal static void ValidateFiscalReceiptOrThrow(string xml)
    {
        ValidateWellFormedXml(xml);

        var doc = new XmlDocument
        {
            XmlResolver = null
        };
        doc.LoadXml(xml);

        // SOAP namespace (Envelope/Body)
        var ns = new XmlNamespaceManager(doc.NameTable);
        ns.AddNamespace("s", "http://schemas.xmlsoap.org/soap/envelope/");

        // 1) SOAP structure
        var body = doc.SelectSingleNode("/s:Envelope/s:Body", ns);
        if (body is null)
            throw new InvalidOperationException("Invalid SOAP envelope: missing s:Body.");

        // 2) Fiscal root
        var fiscalRoot = body.SelectSingleNode("printerFiscalReceipt");
        if (fiscalRoot is null)
            throw new InvalidOperationException("Missing printerFiscalReceipt element inside SOAP body.");

        // 3) Must have begin + end
        var begin = fiscalRoot.SelectSingleNode("beginFiscalReceipt");
        if (begin is null)
            throw new InvalidOperationException("Missing beginFiscalReceipt.");

        var end = fiscalRoot.SelectSingleNode("endFiscalReceipt");
        if (end is null)
            throw new InvalidOperationException("Missing endFiscalReceipt.");

        // 4) At least one item (your chosen rule)
        var items = fiscalRoot.SelectNodes("printRecItem");
        if (items is null || items.Count == 0)
            throw new InvalidOperationException("Fiscal receipt must contain at least one printRecItem.");

        // 5) At least one payment total (your chosen rule)
        var totals = fiscalRoot.SelectNodes("printRecTotal");
        if (totals is null || totals.Count == 0)
            throw new InvalidOperationException("Fiscal receipt must contain at least one printRecTotal (payment).");

        // 6) Basic sanity on totals (optional but useful)
        foreach (XmlNode total in totals)
        {
            var payment = total.Attributes?["payment"]?.Value;
            if (string.IsNullOrWhiteSpace(payment))
                throw new InvalidOperationException("printRecTotal must contain 'payment' attribute.");

            if (!Regex.IsMatch(payment, @"\A[0-9]+([.,][0-9]{1,2})?\z") ||
                !decimal.TryParse(payment.Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var euros) ||
                euros > 9999999.99m)
                throw new InvalidOperationException("printRecTotal 'payment' must be a valid euro amount.");
        }
    }

    private static void ValidateWellFormedXml(string xml)
    {
        using var sr = new StringReader(xml);
        using var reader = XmlReader.Create(sr, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            IgnoreComments = true,
            IgnoreWhitespace = true
        });

        while (reader.Read()) { }
    }
}
