# EpsonFiscal.Net

.NET library for communicating with **EPSON RT fiscal printers** using the **ePOS-Fiscal / ePOS-Print XML protocol**.

This project provides a clean, strongly-typed, and testable API to build fiscal and non-fiscal documents and send them to EPSON RT devices (e.g. FP90III) over HTTP.

> ⚠️ **Disclaimer**  
> This project is **not affiliated with, endorsed by, or supported by Epson**.  
> EPSON, ePOS-Print and ePOS-Fiscal are trademarks of **Seiko Epson Corporation**.

---

## ✨ Features

- ✔️ ePOS-Fiscal XML generation (SOAP)
- ✔️ Fiscal receipts (`printerFiscalReceipt`)
- ✔️ Non-fiscal documents (`printerNonFiscal`)
- ✔️ Cash, Card, Ticket payments (including partial payments)
- ✔️ Proper handling of payment types and indexes (per EPSON documentation)
- ✔️ Automatic XML escaping and culture-safe formatting
- ✔️ HTTP transport abstraction
- ✔️ Strongly typed response parsing
- ✔️ Unit tested (xUnit)
- ✔️ Ready for POS / ERP / backend services

---

## 🚀 Installation

Currently available as source.  
NuGet package will be published after first stable release.

Clone the repository:
```
bash
git clone https://github.com/<your-org-or-user>/EpsonFiscal.Net.git
```
## 🔧 Basic usage
### 1️⃣ Create the endpoint and HTTP client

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

### 2️⃣ Fiscal receipt – Cash payment
```
using EpsonFiscal.Epos;
using EpsonFiscal.Epos.Models;

var xml = EposFiscalReceiptBuilder
    .Begin()
    .AddItem("PRODUCT A", 10.00m, quantity: 1)
    .AddCashPayment(10.00m, index: 0)
    .End();

var responseXml = await client.PostAsync(endpoint, xml);
var result = EposResponseParser.Parse(responseXml);

Console.WriteLine(result.FiscalReceiptNumber);
```

### 3️⃣ Mixed payments (Card + Ticket)
```
var xml = EposFiscalReceiptBuilder
    .Begin()
    .AddItem("PRODUCT B", 30.00m)
    .AddCardPayment(20.00m, index: 1)
    .AddTicketPayment(10.00m, index: 1)
    .End();
```
The printer will automatically manage:

DIFFERENZA (insufficient payment)

RESTO (change)

### 4️⃣ Non-fiscal document
```
using EpsonFiscal.Epos.Models;

var xml = EposNonFiscalDocumentBuilder
    .Begin()
    .AddText("Thank you for your purchase", FontType.Bold)
    .AddQrCode("https://example.com")
    .End();

await client.PostAsync(endpoint, xml);
```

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
Contributions, issues, and pull requests are welcome.

If you plan to extend support to other EPSON models or additional ePOS commands, feel free to open a discussion or PR.

### 🔒 Legal note
This library implements a protocol documented by EPSON.
It does not include any proprietary Epson SDK or binary component.
