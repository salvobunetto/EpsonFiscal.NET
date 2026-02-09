namespace EpsonFiscal.Epos.Models;

public enum BarCodeType
{
    // QR managed with codeType=92 in AddQrCode
    Code128 = 73,
    Ean13 = 67,
    Ean8 = 68,
    UpcA = 69,
    Itf = 70
}