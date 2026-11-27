# EpsonFiscal.Net

.NET library for communicating with **EPSON RT fiscal printers** using the  
**ePOS-Fiscal / ePOS-Print XML protocol**.

This project provides a clean, strongly-typed, and testable API to build **fiscal and non-fiscal documents** and send them to EPSON RT devices (e.g. FP90III) over HTTP.

> ⚠️ **Disclaimer**  
> This project is **not affiliated with, endorsed by, or supported by Epson**.  
> EPSON, ePOS-Print and ePOS-Fiscal are trademarks of **Seiko Epson Corporation**.  
>  
> This software is provided **"as is"**, without warranty of any kind, express or implied.  
> The authors and contributors assume **no responsibility or liability** for any damages, losses, malfunctions, fiscal issues, penalties, or legal consequences arising from the use, misuse, or incorrect integration of this code, including but not limited to issues caused by hardware failures, firmware differences, configuration errors, or incorrect fiscal workflows.  
>  
> The responsibility for validating compliance with local fiscal regulations, ensuring correct printer configuration, and verifying the correctness of fiscal operations **rests entirely with the user or integrator** of this software.

---

## Features

- ePOS-Fiscal XML generation (SOAP)
- Fiscal receipts (`printerFiscalReceipt`)
- Commercial Refund documents (Reso)
- Commercial Void documents (Annullamento)
- Automatic Void via DirectIO (native command 1078)
- Non-fiscal commands (`printerCommand`)
- Z Report (`printerFiscalReport`)
- Cash, Card, Ticket payments (including partial and mixed payments)
- Proper handling of payment types and indexes (per EPSON documentation)
- Automatic XML escaping and culture-safe formatting
- Simple preconfigured HTTP client
- Strongly typed response parsing
- Unit tested core logic (xUnit v3)
- Ready for POS / ERP / backend services

---

## Installation

Currently available as source.  
NuGet package will be published after the first stable release.

Clone the repository:

```bash
git clone https://github.com/salvobunetto/EpsonFiscal.Net.git
```

## Basic usage
### Create the client
```
using EpsonFiscal.Epos;

var client = new EpsonFiscalClient(
    ip: "192.168.1.50",
    port: 80,
    timeoutSeconds: 10);
```

### Fiscal receipt – Cash payment
```
using EpsonFiscal.Epos;

var xml = EpsonFiscalApi.Sale()
    .AddItem("PRODUCT A", 10.00m)
    .AddCashPayment(10.00m, index: 0)
    .End();

var result = await client.SendAsync(xml);

Console.WriteLine(result.FiscalReceiptNumber);
```

### Mixed payments (Card + Ticket)
```
var xml = EpsonFiscalApi.Sale()
    .AddItem("PRODUCT B", 30.00m)
    .AddCardPayment(20.00m, index: 1)
    .AddTicketPayment(10.00m, index: 1)
    .End();
```

The printer will automatically manage:

- DIFFERENZA (insufficient payment)

- RESTO (change)

### Commercial Refund document (Reso)
```
using EpsonFiscal.Epos.Models;

var reference = new ReferencedFiscalDocument(
    ZReportNumber: 279,
    DocumentNumber: 10,
    Date: new DateOnly(2019, 3, 8),
    FiscalSerialNumber: "99MEY123456"
);

var xml = EpsonFiscalApi.Refund(operatorId: 1)
    .AddHeader("Document Title") // Optional
    .AddDocumentReference(reference)
    .AddRefundItem("PRODUCT A", 10.00m)
    .AddCashRefund(10.00m)
    .End();
```

Generates a Commercial Refund Document using
printRecMessage type 4 (REFUND ...) as required by EPSON RT printers.

### Commercial Void document – manual
```
var xml = EpsonFiscalApi.VoidManual(
    reference,
    operatorId: 1);
```

Uses printRecMessage type 4 (VOID ...).
If the referenced document exists in the EJ, the printer may automatically print and close the void document.

### Commercial Void document – automatic (DirectIO 1078)
```
var xml = EpsonFiscalApi.DirectIo.AutoVoid1078(operatorId: 1);

await client.SendRawAsync(xml);
```

Uses native DirectIO command 1078.
If the referenced document is found in the EJ, the printer automatically generates and closes the void document.

### Non-fiscal commands
```
var display = EpsonFiscalApi.PrinterCommand.DisplayText(1, "TOTAL 12.00");
var drawer  = EpsonFiscalApi.PrinterCommand.OpenDrawer(1);
var clear   = EpsonFiscalApi.PrinterCommand.ClearText(1);

await client.SendRawAsync(display);
await client.SendRawAsync(drawer);
await client.SendRawAsync(clear);
```

### Amounts and encoding

All monetary inputs to the API are in euros (`decimal`), not cents. For example, `AddCashPayment(150m)` generates `payment="150.00"`. The XML is encoded as UTF-8; `TotalAmount` is parsed in euros, accepting both decimal point and decimal comma in printer responses. No caller-side multiplication or division by 100 is needed.

### Supported payment types

| Payment          | paymentType | index range |
| ---------------- | ----------- | ----------- |
| Cash             | 0           | 0 – 5       |
| Cheque           | 1           | 0           |
| Credit / Card    | 2           | 1 – 10      |
| Ticket / Voucher | 3           | 1 – 10      |

All values are aligned with EPSON ePOS-Fiscal documentation.

## Tests

Run all tests from the repository root:
```
dotnet test
```
The project uses xUnit v3 and includes:

- XML generation tests
- Escaping validation
- Payment type / index validation
- Refund / Void / DirectIO coverage

## Design principles

- No dependency on EF Core, WPF, ASP.NET, or databases
- No business logic inside the printer layer
- Clean separation between: XML generation, HTTP transport, Response parsing
- Easy to integrate in existing POS or ERP systems

## License

MIT License.
See the LICENSE file for details.

## Contributions

Contributions, issues, and pull requests are welcome.

If you plan to extend support to other EPSON models or additional ePOS commands, feel free to open a discussion or PR.

## Legal note
This library implements a protocol documented by EPSON.
It does not include any proprietary Epson SDK or binary component.
