using EpsonFiscal.Abstractions;
using EpsonFiscal.Epos.Builders;
using EpsonFiscal.Epos.Flows;
using EpsonFiscal.Epos.Helpers;
using EpsonFiscal.Epos.Models;
using EpsonFiscal.Epos.Validation;
using EpsonFiscal.Interfaces.Refund;
using EpsonFiscal.Interfaces.Sale;

namespace EpsonFiscal.Epos;

public static class EpsonFiscalApi
{
    // =========================
    // FISCAL FLOWS
    // =========================

    void Main()
    {
        var endpoint = new EpsonEndpoint("192.168.1.61", 80).BuildFpmateUri();

        var xml = Sale().AddItem("test", 100).AddCashPayment(100).End;

        using var httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        
        var client = new EposHttpClient(httpClient);

        client.PostAsync(endpoint, xml);
    }

    public static ISaleStart Sale(int operatorId = 1)
        => new SaleReceiptFlow(operatorId);

    public static IRefundStart Refund(int operatorId = 1)
        => new RefundReceiptFlow(operatorId);

    public static EposFiscalReceiptBuilder VoidManual(
        ReferencedFiscalDocument reference,
        int operatorId = 1,
        ReferenceMessageFormat format = ReferenceMessageFormat.CompactPreferred,
        bool includeBeginFiscalReceiptForConformity = true)
        => EposFiscalReceiptBuilder.BeginCommercialVoidManual(
            reference, format, operatorId, includeBeginFiscalReceiptForConformity);

    // =========================
    // VALIDATION / PARSING
    // =========================

    /// <summary>
    /// Validates a generated SOAP XML request for fiscal receipts.
    /// Throws an exception if the XML is not well-formed or violates basic ePOS-Fiscal rules.
    /// </summary>
    public static void ValidateXml(string xml)
        => EposFiscalXmlValidator.ValidateFiscalReceiptOrThrow(xml);

    public static EpsonFiscalResult ParseResponse(string responseXml)
        => EposResponseParser.Parse(responseXml);

    // =========================
    // STANDARD <printerCommand>
    // =========================

    public static class PrinterCommand
    {
        public static string DisplayText(int operatorId, string text)
            => EposPrinterCommandHelper.DisplayText(operatorId, text);

        public static string OpenDrawer(int operatorId)
            => EposPrinterCommandHelper.OpenDrawer(operatorId);

        public static string ClearText(int operatorId)
            => EposPrinterCommandHelper.ClearText(operatorId);
    }

    // =========================
    // FISCAL REPORT <printerFiscalReport>
    // =========================

    public static string ZReport(
        int operatorId = 1,
        int timeoutSeconds = 30,
        string? displayText = null)
        => EposFiscalReportHelper.ZReport(operatorId, timeoutSeconds, displayText);

    // =========================
    // DIRECT IO
    // =========================

    public static class DirectIo
    {
        public static string Raw(int command, string data, int timeoutMs = 10000)
            => EposDirectIoBuilder.Build(command, data, timeoutMs);

        public static string AutoVoid1078(int operatorId)
            => EposDirectIoHelpers.BuildAutoVoid1078(operatorId);
    }
}
