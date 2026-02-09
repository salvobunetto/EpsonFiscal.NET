using System.Xml;

namespace EpsonFiscal.Epos.Validation;

internal static class EposRefundXmlValidator
{
    internal static void ValidateRefundOrThrow(string xml)
    {
        // well-formed & safe parsing
        using (var reader = XmlReader.Create(new StringReader(xml), new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            IgnoreComments = true,
            IgnoreWhitespace = true
        }))
        {
            while (reader.Read()) { }
        }

        var doc = new XmlDocument { XmlResolver = null };
        doc.LoadXml(xml);

        var ns = new XmlNamespaceManager(doc.NameTable);
        ns.AddNamespace("s", "http://schemas.xmlsoap.org/soap/envelope/");

        var body = doc.SelectSingleNode("/s:Envelope/s:Body", ns)
                   ?? throw new InvalidOperationException("Invalid SOAP envelope: missing Body.");

        var fiscal = body.SelectSingleNode("printerFiscalReceipt")
                   ?? throw new InvalidOperationException("Missing printerFiscalReceipt in SOAP body.");

        var type4 = fiscal.SelectSingleNode("printRecMessage[@messageType='4']")
                   ?? throw new InvalidOperationException("Refund must contain printRecMessage messageType=4.");

        var begin = fiscal.SelectSingleNode("beginFiscalReceipt")
                   ?? throw new InvalidOperationException("Missing beginFiscalReceipt in refund document.");

        var refunds = fiscal.SelectNodes("printRecRefund");
        if (refunds is null || refunds.Count == 0)
            throw new InvalidOperationException("Refund must contain at least one printRecRefund line.");

        var totals = fiscal.SelectNodes("printRecTotal");
        if (totals is null || totals.Count == 0)
            throw new InvalidOperationException("Refund must contain at least one printRecTotal.");

        // Order check: type4 before begin
        var fiscalXml = fiscal.OuterXml;
        var iType4 = fiscalXml.IndexOf("messageType=\"4\"", StringComparison.Ordinal);
        var iBegin = fiscalXml.IndexOf("beginFiscalReceipt", StringComparison.Ordinal);
        if (iType4 < 0 || iBegin < 0 || iBegin < iType4)
            throw new InvalidOperationException("Refund messageType=4 must appear before beginFiscalReceipt.");
    }
}
