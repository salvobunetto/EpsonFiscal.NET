<<<<<<< HEAD
# EpsonFiscal.Net

.NET library for communicating with **EPSON RT fiscal printers** using the **ePOS-Fiscal / ePOS-Print XML protocol**.

This project provides a clean, strongly-typed, and testable API to build fiscal and non-fiscal documents and send them to EPSON RT devices (e.g. FP90III) over HTTP.
=======
﻿# EpsonFiscal.Net

.NET library for communicating with **EPSON RT fiscal printers** using the  
**ePOS-Fiscal / ePOS-Print XML protocol**.

This project provides a clean, strongly-typed, and testable API to build **fiscal and non-fiscal documents** and send them to EPSON RT devices (e.g. FP90III) over HTTP.
>>>>>>> Added: Refund Document, Void Document, DirectIO, Main EntryPoint ( EpsonFiscalApi )

> ⚠️ **Disclaimer**  
> This project is **not affiliated with, endorsed by, or supported by Epson**.  
> EPSON, ePOS-Print and ePOS-Fiscal are trademarks of **Seiko Epson Corporation**.

---

## ✨ Features

- ✔️ ePOS-Fiscal XML generation (SOAP)
- ✔️ Fiscal receipts (`printerFiscalReceipt`)
<<<<<<< HEAD
=======
- ✔️ Commercial Refund documents (Reso)
- ✔️ Commercial Void documents (Annullamento)
- ✔️ Automatic Void via DirectIO (native command 1078)
>>>>>>> Added: Refund Document, Void Document, DirectIO, Main EntryPoint ( EpsonFiscalApi )
- ✔️ Non-fiscal documents (`printerNonFiscal`)
- ✔️ Cash, Card, Ticket payments (including partial payments)
- ✔️ Proper handling of payment types and indexes (per EPSON documentation)
- ✔️ Automatic XML escaping and culture-safe formatting
- ✔️ HTTP transport abstraction
- ✔️ Strongly typed response parsing
<<<<<<< HEAD
- ✔️ Unit tested (xUnit)
=======
- ✔️ Unit tested (xUnit v3)
>>>>>>> Added: Refund Document, Void Document, DirectIO, Main EntryPoint ( EpsonFiscalApi )
- ✔️ Ready for POS / ERP / backend services

---

## 🚀 Installation

Currently available as source.  
<<<<<<< HEAD
NuGet package will be published after first stable release.

Clone the repository:
```
bash
=======
NuGet package will be published after the first stable release.

Clone the repository:

```bash
>>>>>>> Added: Refund Document, Void Document, DirectIO, Main EntryPoint ( EpsonFiscalApi )
git clone https://github.com/<your-org-or-user>/EpsonFiscal.Net.git
```
## 🔧 Basic usage
### 1️⃣ Create the endpoint and HTTP client
<<<<<<< HEAD

=======
>>>>>>> Added: Refund Document, Void Document, DirectIO, Main EntryPoint ( EpsonFiscalApi )
```
using EpsonFiscal.Abstractions;
using EpsonFiscal.Epos;

var endpoint = new EpsonEndpoint("192.168.1.50", 80)
    .BuildFpmateUri(timeoutMs: 500);

using var httpClient = new HttpClient
{
    Timeout = TimeSpan.FromSeconds(10)
};

var client = new EposHttpClient(httpClient);
```
<<<<<<< HEAD

### 2️⃣ Fiscal receipt – Cash payment
```
using EpsonFiscal.Epos;
using EpsonFiscal.Epos.Models;

var xml = EposFiscalReceiptBuilder
    .Begin()
    .AddItem("PRODUCT A", 10.00m, quantity: 1)
=======
### 2️⃣ Fiscal receipt – Cash payment
```
using EpsonFiscal.Epos;

var xml = EpsonFiscalApi.Sale()
    .AddItem("PRODUCT A", 10.00m)
>>>>>>> Added: Refund Document, Void Document, DirectIO, Main EntryPoint ( EpsonFiscalApi )
    .AddCashPayment(10.00m, index: 0)
    .End();

var responseXml = await client.PostAsync(endpoint, xml);
var result = EposResponseParser.Parse(responseXml);

Console.WriteLine(result.FiscalReceiptNumber);
<<<<<<< HEAD
```

### 3️⃣ Mixed payments (Card + Ticket)
```
var xml = EposFiscalReceiptBuilder
    .Begin()
=======

```
### 3️⃣ Mixed payments (Card + Ticket)
```
var xml = EpsonFiscalApi.Sale()
>>>>>>> Added: Refund Document, Void Document, DirectIO, Main EntryPoint ( EpsonFiscalApi )
    .AddItem("PRODUCT B", 30.00m)
    .AddCardPayment(20.00m, index: 1)
    .AddTicketPayment(10.00m, index: 1)
    .End();
<<<<<<< HEAD
```
The printer will automatically manage:

DIFFERENZA (insufficient payment)

RESTO (change)

### 4️⃣ Non-fiscal document
=======

```
The printer will automatically manage:

• DIFFERENZA (insufficient payment)
• RESTO (change)

### 4️⃣ Commercial Refund document (Reso)
```
using EpsonFiscal.Epos.Models;

var reference = new ReferencedFiscalDocument(
    ZReportNumber: 279,
    DocumentNumber: 10,
    Date: new DateOnly(2019, 3, 8),
    FiscalSerialNumber: "99MEY123456"
);

var xml = EpsonFiscalApi.Refund(reference)
    .AddItem("PRODUCT A", 10.00m)
    .AddCashPayment(10.00m)
    .End();

```
Generates a Commercial Refund Document using
printRecMessage type 4 (REFUND ...) as required by EPSON RT printers.

### 5️⃣ Commercial Void document – manual
```
var xml = EpsonFiscalApi.VoidManual(reference)
    .End();

```
Uses printRecMessage type 4 (VOID ...).
If the referenced document exists in the EJ, the printer may automatically print and close the void document.

### 6️⃣ Commercial Void document – automatic (DirectIO 1078)
```
var xml = EpsonFiscalApi.VoidAuto1078(
    reference,
    operatorId: 1,
    timeoutMs: 10000
);

await client.PostAsync(endpoint, xml);

```

Uses native DirectIO command 1078.
If the referenced document is found in the EJ, the printer automatically generates and closes the void document.

### 7️⃣ Non-fiscal document
>>>>>>> Added: Refund Document, Void Document, DirectIO, Main EntryPoint ( EpsonFiscalApi )
```
using EpsonFiscal.Epos.Models;

var xml = EposNonFiscalDocumentBuilder
    .Begin()
    .AddText("Thank you for your purchase", FontType.Bold)
    .AddQrCode("https://example.com")
    .End();

await client.PostAsync(endpoint, xml);
```

<<<<<<< HEAD
### 💳 Supported payment types
Payment	paymentType	index range
Cash	0	0 – 5
Cheque	1	0
Credit / Card	2	1 – 10
Ticket / Voucher	3	1 – 10
All values are aligned with EPSON ePOS-Fiscal documentation.

### 🧪 Tests
Run all tests from the repository root:

dotnet test
The project uses xUnit v3 and includes:

XML generation tests

Escaping validation

Payment type/index validation

### 🧩 Design principles
No dependency on EF Core, WPF, ASP.NET, or databases

No business logic inside the printer layer

Clean separation between:

XML generation

HTTP transport

Response parsing

Easy to integrate in existing POS or ERP systems

### 📜 License
MIT License.
See the LICENSE file for details.

### 🙌 Contributions
=======
## 💳 Supported payment types

| Payment          | paymentType | index range |
| ---------------- | ----------- | ----------- |
| Cash             | 0           | 0 – 5       |
| Cheque           | 1           | 0           |
| Credit / Card    | 2           | 1 – 10      |
| Ticket / Voucher | 3           | 1 – 10      |

All values are aligned with EPSON ePOS-Fiscal documentation.

## 🧪 Tests

Run all tests from the repository root:
```
dotnet test
```
The project uses xUnit v3 and includes:

• XML generation tests

• Escaping validation

• Payment type / index validation

• Refund / Void / DirectIO coverage

## 🧩 Design principles

• No dependency on EF Core, WPF, ASP.NET, or databases

• No business logic inside the printer layer

• Clean separation between:

    • XML generation

    • HTTP transport

    • Response parsing

• Easy to integrate in existing POS or ERP systems

## 📜 License

MIT License.
See the LICENSE file for details.

## 🙌 Contributions

>>>>>>> Added: Refund Document, Void Document, DirectIO, Main EntryPoint ( EpsonFiscalApi )
Contributions, issues, and pull requests are welcome.

If you plan to extend support to other EPSON models or additional ePOS commands, feel free to open a discussion or PR.

<<<<<<< HEAD
### 🔒 Legal note
This library implements a protocol documented by EPSON.
It does not include any proprietary Epson SDK or binary component.
=======
## 🔒 Legal note
This library implements a protocol documented by EPSON.
It does not include any proprietary Epson SDK or binary component.
>>>>>>> Added: Refund Document, Void Document, DirectIO, Main EntryPoint ( EpsonFiscalApi )
