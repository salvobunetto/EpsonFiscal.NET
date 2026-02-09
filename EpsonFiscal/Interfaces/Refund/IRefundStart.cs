using EpsonFiscal.Epos.Models;

namespace EpsonFiscal.Interfaces.Refund;

public interface IRefundStart
{
    IRefundStart AddHeader(string text, int? operatorId = null);

    IRefundWithLines AddDocumentReference(
        ReferencedFiscalDocument reference,
        ReferenceMessageFormat format = ReferenceMessageFormat.CompactPreferred);
}
