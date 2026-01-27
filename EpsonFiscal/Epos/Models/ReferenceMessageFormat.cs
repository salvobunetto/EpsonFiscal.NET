namespace EpsonFiscal.Epos.Models;

public enum ReferenceMessageFormat
{
    CompactPreferred, // "REFUND zzzz nnnn ddmmyyyy sssssssssss" / "VOID ..."
    HumanReadable     // "RESO MERCE N.zzzz-nnnn del dd-mm-yyyy" / "ANNULLAMENTO ..."
}
