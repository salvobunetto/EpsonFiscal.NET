namespace EpsonFiscal.Epos.Models;

/// <summary>
/// Reference to an existing fiscal document stored in EJ.
/// </summary>
public sealed record ReferencedFiscalDocument(
    int ZReportNumber,          // zzzz (4 digits)
    int DocumentNumber,         // nnnn (4 digits)
    DateOnly Date,              // ddmmyyyy or dd-mm-yyyy
    string FiscalSerialNumber   // 11 chars
);
