using EpsonFiscal.Epos.Builders;
using EpsonFiscal.Epos.Models;

namespace EpsonFiscal.Epos.Helpers;

internal static class EposDirectIoHelpers
{
    /// <summary>
    /// Native command 1078: attempts automatic Commercial Void generation.
    /// If responseData = operatorId + 50 => automatic printout successful (reference found).
    /// If responseData = operatorId => void was opened only (reference not found) -> send resetPrinter.
    /// </summary>
    public static string BuildAutoVoid1078(int operatorId)
        => EposDirectIoBuilder.Build(command: 1078, data: operatorId.ToString());
}
