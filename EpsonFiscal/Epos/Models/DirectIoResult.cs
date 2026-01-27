namespace EpsonFiscal.Epos.Models;

public sealed record DirectIoResult(
    bool Success,
    int? ResponseCommand,
    string? ResponseData
);
