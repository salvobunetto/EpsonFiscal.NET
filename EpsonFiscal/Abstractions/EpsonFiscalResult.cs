namespace EpsonFiscal.Abstractions;

public sealed record class EpsonFiscalResult
{
    public bool Success { get; init; } //
    public int? Status { get; init; }
    public string? Code { get; init; }

    public int? LastCommand { get; init; }
    public int? PrinterStatus { get; init; }

    public int? FiscalReceiptNumber { get; init; } // Numero scontrino
    public int? ZReportNumber { get; init; } // Numero Chiusura
    public decimal? TotalAmount { get; init; }
    public DateTime? FiscalDateTime { get; init; }

    public string? RawXml { get; init; }
    public string? ErrorMessage { get; init; }
}
