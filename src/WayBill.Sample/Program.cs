using Microsoft.Extensions.DependencyInjection;
using WayBill.Integration;
using WayBill.Integration.Models;

// ── Helper: Ask for confirmation before each request ─────────────
bool Confirm(string stepDescription)
{
    Console.WriteLine();
    Console.Write($"▶ {stepDescription} — Devam? (E/H): ");
    var key = Console.ReadLine()?.Trim().ToUpperInvariant();
    return key is "E" or "Y";
}

// ── 1. Configure DI ──────────────────────────────────────────────
var services = new ServiceCollection();

services.AddWayBillService(options =>
{
    // TODO: Replace with your real credentials
    options.ServiceUser = "s22:12345678910";   // format → name:TIN
    options.ServicePassword = "123456";
    options.BaseUrl = "https://services.rs.ge/WayBillService/WayBillService.asmx";
    options.LogFilePath = "soap_log.xml";

    // Admin credentials (optional – only needed for user management endpoints)
    // options.AdminUserName = "admin";
    // options.AdminPassword = "admin_pass";
});

services.AddInvoiceService(options =>
{
    // TODO: Replace with your real NTOS Invoice credentials
    options.ServiceUser = "s22:12345678910";      // format → name:TIN
    options.ServicePassword = "123456";
    options.UserId = 251173;
    options.BaseUrl = "https://www.revenue.mof.ge/ntosservice/ntosservice.asmx";

    // Admin credentials (optional – only needed for get_ser_users)
    // options.AdminUserName = "tbilisi";
    // options.AdminPassword = "123456";
});

var provider = services.BuildServiceProvider();

// ══════════════════════════════════════════════════════════════════
//  SERVİS SEÇİMİ
// ══════════════════════════════════════════════════════════════════
Console.WriteLine("╔══════════════════════════════════════════════╗");
Console.WriteLine("║         Hangi servisi çalıştırmak            ║");
Console.WriteLine("║         istiyorsunuz?                        ║");
Console.WriteLine("╠══════════════════════════════════════════════╣");
Console.WriteLine("║  1 — Waybill Servisi                        ║");
Console.WriteLine("║  2 — NTOS Invoice Servisi                   ║");
Console.WriteLine("║  3 — Her ikisi (önce Waybill, sonra Invoice) ║");
Console.WriteLine("╚══════════════════════════════════════════════╝");
Console.Write("\nSeçiminiz (1/2/3): ");
var choice = Console.ReadLine()?.Trim();

if (choice == "2") goto InvoiceSection;
if (choice is not "1" and not "3")
{
    Console.WriteLine("Geçersiz seçim. Program sonlandırılıyor.");
    return;
}

// ══════════════════════════════════════════════════════════════════
//  WAYBILL SERVİSİ
// ══════════════════════════════════════════════════════════════════
var client = provider.GetRequiredService<WayBillServiceClient>();

// ── 2. Check credentials ────────────────────────────────────────
if (!Confirm("chek_service_user — Kimlik doğrulama")) return;
Console.WriteLine("=== Checking service user ===");
int myUnId;
try
{
    var check = await client.CheckServiceUserAsync();
    Console.WriteLine($"Valid: {check.IsValid}  |  UN_ID: {check.UnId}  |  S_USER_ID: {check.SUserId}");
    if (!check.IsValid || check.UnId == 0)
    {
        Console.WriteLine("  Kimlik doğrulama başarısız.");
        return;
    }
    myUnId = check.UnId;
}
catch (WayBillServiceException ex)
{
    Console.WriteLine($"Auth error: {ex.Message}");
    return;
}

// ── 3. Load reference data ──────────────────────────────────────
if (Confirm("get_waybill_types — Zednadeb tiplerini yükle"))
{
    Console.WriteLine("=== Waybill Types ===");
    var types = await client.GetWaybillTypesAsync();
    foreach (var t in types)
        Console.WriteLine($"  [{t.ID}] {t.NAME}");
}

if (Confirm("get_waybill_units — Ölçü birimlerini yükle"))
{
    Console.WriteLine("=== Measurement Units ===");
    var units = await client.GetWaybillUnitsAsync();
    foreach (var u in units)
        Console.WriteLine($"  [{u.ID}] {u.NAME}");
}

if (Confirm("get_trans_types — Taşıma tiplerini yükle"))
{
    Console.WriteLine("=== Transport Types ===");
    var transTypes = await client.GetTransportTypesAsync();
    foreach (var tt in transTypes)
        Console.WriteLine($"  [{tt.ID}] {tt.NAME}");
}

// ── 4. Look up a name by TIN ───────────────────────────────────
if (Confirm("get_name_from_tin — TIN'den isim sorgula"))
{
    Console.Write("  Sorgulanacak TIN: ");
    var queryTin = Console.ReadLine()?.Trim() ?? "";
    Console.WriteLine("=== Get Name From TIN ===");
    var name = await client.GetNameFromTinAsync(queryTin);
    Console.WriteLine($"  TIN {queryTin} → {name}");
}

// ── 5. Create a new waybill ────────────────────────────────────
if (!Confirm("save_waybill — Yeni zednadeb oluştur"))
{
    Console.WriteLine("Waybill oluşturma atlandı, sonraki adımlar bağımlı olduğu için atlıyoruz.");
    goto InvoiceSection;
}

Console.Write("  Alıcı TIN (BUYER_TIN): ");
var buyerTin = Console.ReadLine()?.Trim() ?? "";
Console.Write("  Alıcı Adı (BUYER_NAME): ");
var buyerName = Console.ReadLine()?.Trim() ?? "";
Console.Write("  Başlangıç Adresi: ");
var startAddr = Console.ReadLine()?.Trim() ?? "";
Console.Write("  Bitiş Adresi: ");
var endAddr = Console.ReadLine()?.Trim() ?? "";
Console.Write("  Sürücü TIN (DRIVER_TIN): ");
var driverTin = Console.ReadLine()?.Trim() ?? "";
Console.Write("  Sürücü Adı (DRIVER_NAME): ");
var driverName = Console.ReadLine()?.Trim() ?? "";
Console.Write("  Araç Plakası (CAR_NUMBER): ");
var carNumber = Console.ReadLine()?.Trim() ?? "";
Console.Write("  Taşıyıcı TIN (TRANSPORTER_TIN): ");
var transporterTin = Console.ReadLine()?.Trim() ?? "";

Console.WriteLine("=== Save Waybill ===");
var waybill = new WaybillModel
{
    ID = 0,             // 0 = create new
    TYPE = 2,           // internal transport
    BUYER_TIN = buyerTin,
    CHEK_BUYER_TIN = 1,
    BUYER_NAME = buyerName,
    START_ADDRESS = startAddr,
    END_ADDRESS = endAddr,
    DRIVER_TIN = driverTin,
    CHEK_DRIVER_TIN = 1,
    DRIVER_NAME = driverName,
    TRANSPORT_COAST = 20,
    TRANSPORTER_TIN = transporterTin,
    CAR_NUMBER = carNumber,
    STATUS = 0,         // 0 = saved (draft)
    SELER_UN_ID = myUnId,
    TRAN_COST_PAYER = 1,
    TRANS_ID = 1,       // 1 = auto
    GOODS_LIST = new List<GoodsItem>
    {
        new()
        {
            ID = 0,             // 0 = new item
            W_NAME = "novruz1",
            UNIT_ID = 1,
            UNIT_TXT = "ცალი",
            QUANTITY = 10,
            PRICE = 25.50m,
            AMOUNT = 255.00m,
            BAR_CODE = "15777",
            A_ID = 0,
            VAT_TYPE = 0
        }
    }
};

var saveResult = await client.SaveWaybillAsync(waybill);
Console.WriteLine($"  Status: {saveResult.STATUS}  |  Waybill ID: {saveResult.ID}");
foreach (var g in saveResult.GOODS_LIST)
    Console.WriteLine($"    Goods ID: {g.ID}  |  Error: {g.ERROR?.ToString() ?? "none"}");

if (saveResult.STATUS != 0)
{
    Console.WriteLine("  Save failed, skipping further operations.");
    return;
}

var waybillId = saveResult.ID;

// ── 6. Read the waybill back ───────────────────────────────────
if (Confirm("get_waybill — Oluşturulan zednadeb'i oku"))
{
    Console.WriteLine("=== Get Waybill ===");
    var fetched = await client.GetWaybillAsync(waybillId);
    Console.WriteLine($"  ID: {fetched.ID}  |  Type: {fetched.TYPE}  |  Buyer: {fetched.BUYER_NAME}");
    Console.WriteLine($"  Items: {fetched.GOODS_LIST.Count}");
    foreach (var g in fetched.GOODS_LIST)
        Console.WriteLine($"    - {g.W_NAME}  x{g.QUANTITY}  @{g.PRICE}  = {g.AMOUNT}");
}

// ── 7. Activate (send) the waybill ────────────────────────────
if (Confirm("send_waybill — Zednadeb'i aktifleştir (gönder)"))
{
    Console.WriteLine("=== Send Waybill ===");
    var waybillNumber = await client.SendWaybillAsync(waybillId);
    Console.WriteLine($"  Waybill Number: {waybillNumber}");
}

// ── 8. List waybills with filters ──────────────────────────────
if (Confirm("get_waybills — Satıcı zednadeb'lerini listele"))
{
    Console.WriteLine("=== List Seller Waybills ===");
    var list = await client.GetWaybillsAsync(new WaybillSearchFilter
    {
        Types = "2",
        CreateDateStart = DateTime.Today.AddDays(-30),
        CreateDateEnd = DateTime.Today.AddDays(1)
    });
    Console.WriteLine($"  Found {list.Count} waybill(s)");
    foreach (var item in list.Take(5))
        Console.WriteLine($"    [{item.ID}] {item.WAYBILL_NUMBER}  Status={item.STATUS}  Amount={item.FULL_AMOUNT}");
}

// ── 9. Close the waybill ───────────────────────────────────────
if (Confirm("close_waybill — Zednadeb'i kapat"))
{
    Console.WriteLine("=== Close Waybill ===");
    var closeResult = await client.CloseWaybillAsync(waybillId);
    Console.WriteLine($"  Result: {closeResult} (1=success)");
}

// ── 10. Create invoice (Waybill service) ───────────────────────
if (Confirm("save_invoice (WayBill) — Zednadeb için fatura oluştur"))
{
    Console.WriteLine("=== Save Invoice (WayBill) ===");
    var (invResult, invoiceId) = await client.SaveInvoiceAsync(waybillId);
    Console.WriteLine($"  Result: {invResult}  |  Invoice ID: {invoiceId}");
}

// ── 11. Error codes reference ──────────────────────────────────
if (Confirm("get_error_codes — Hata kodlarını listele"))
{
    Console.WriteLine("=== Error Codes ===");
    var errors = await client.GetErrorCodesAsync();
    foreach (var e in errors.Take(10))
        Console.WriteLine($"  [{e.ID}] Type={e.TYPE}  {e.TEXT}");
}

Console.WriteLine("\nWaybill bölümü tamamlandı.");

if (choice != "3")
{
    Console.WriteLine("Program sonlandırılıyor.");
    return;
}

// ══════════════════════════════════════════════════════════════════
//  NTOS INVOICE SERVİSİ (Ayrı dal)
// ══════════════════════════════════════════════════════════════════
InvoiceSection:
Console.WriteLine("\n╔══════════════════════════════════════════════╗");
Console.WriteLine("║       NTOS INVOICE SERVİSİ İŞLEMLERİ        ║");
Console.WriteLine("╚══════════════════════════════════════════════╝");

var invoiceClient = provider.GetRequiredService<InvoiceServiceClient>();

// ── 12. Check credentials (chek) ───────────────────────────────
if (!Confirm("chek — Invoice servisi kimlik doğrulama"))
{
    Console.WriteLine("Invoice kimlik doğrulama atlandı. Program sonlandırılıyor.");
    return;
}
Console.WriteLine("=== Invoice Service: Chek ===");
int invoiceSellerUnId;
try
{
    var chekResult = await invoiceClient.CheckAsync();
    Console.WriteLine($"  Chek Result: {chekResult}");

    // Get seller un_id from user_id
    Console.WriteLine("=== Invoice Service: Get UN_ID from User_ID ===");
    var sellerUnIdStr = await invoiceClient.GetUnIdFromUserIdAsync(251173);
    Console.WriteLine($"  User_ID 251173 → UN_ID: {sellerUnIdStr}");
    if (!int.TryParse(sellerUnIdStr, out invoiceSellerUnId) || invoiceSellerUnId <= 0)
    {
        Console.WriteLine("  Seller UN_ID alınamadı. Invoice işlemleri durduruluyor.");
        return;
    }
}
catch (WayBillServiceException ex)
{
    Console.WriteLine($"  Error: {ex.Message}");
    return;
}

// ── 13. Check IP ───────────────────────────────────────────────
if (Confirm("what_is_my_ip — IP adresini öğren"))
{
    Console.WriteLine("=== Invoice Service: What Is My IP ===");
    try
    {
        var ip = await invoiceClient.WhatIsMyIpAsync();
        Console.WriteLine($"  My IP: {ip}");
    }
    catch (WayBillServiceException ex)
    {
        Console.WriteLine($"  Error: {ex.Message}");
    }
}

// ── 14. Lookup buyer TIN → UN_ID ──────────────────────────────
int invoiceBuyerUnId = 0;
if (Confirm("get_un_id_from_tin — Alıcı TIN'den UN_ID sorgula"))
{
    Console.Write("  Alıcı TIN: ");
    var buyerTinInput = Console.ReadLine()?.Trim() ?? "";
    Console.WriteLine("=== Invoice Service: Get UN_ID from TIN ===");
    try
    {
        var unIdStr = await invoiceClient.GetUnIdFromTinAsync(buyerTinInput);
        Console.WriteLine($"  TIN {buyerTinInput} → UN_ID: {unIdStr}");
        if (int.TryParse(unIdStr, out var parsed) && parsed > 0)
            invoiceBuyerUnId = parsed;
        else
            Console.WriteLine("  ⚠ Geçerli UN_ID bulunamadı. save_invoice'da manuel giriş gerekebilir.");
    }
    catch (WayBillServiceException ex)
    {
        Console.WriteLine($"  Error: {ex.Message}");
    }
}

// ── 15. Save Invoice (header) ──────────────────────────────────
int savedInvoiceId = 0;
if (Confirm("save_invoice — Yeni fatura başlığı oluştur"))
{
    if (invoiceBuyerUnId <= 0)
    {
        Console.Write("  Alıcı UN_ID (buyer_un_id) henüz belirlenmedi. Manuel girin: ");
        int.TryParse(Console.ReadLine()?.Trim(), out invoiceBuyerUnId);
    }

    Console.WriteLine("=== Invoice Service: Save Invoice ===");
    Console.WriteLine($"  Seller UN_ID: {invoiceSellerUnId}  |  Buyer UN_ID: {invoiceBuyerUnId}");
    try
    {
        var invoiceResult = await invoiceClient.SaveInvoiceAsync(new InvoiceModel
        {
            InvoiceId = 0,
            OperationDate = DateTime.Today,
            SellerUnId = invoiceSellerUnId,
            BuyerUnId = invoiceBuyerUnId,
            OverheadDate = DateTime.Today,
            BsUserId = 0
        });

        // Parse invois_id from response
        var invIdEl = invoiceResult.Descendants().FirstOrDefault(e => e.Name.LocalName == "invois_id");
        var successEl = invoiceResult.Descendants().FirstOrDefault(e => e.Name.LocalName == "save_invoiceResult");
        if (invIdEl != null && int.TryParse(invIdEl.Value, out var parsedInvId) && parsedInvId > 0)
            savedInvoiceId = parsedInvId;

        Console.WriteLine($"  Success: {successEl?.Value}  |  Invoice ID: {savedInvoiceId}");

        if (savedInvoiceId <= 0)
        {
            Console.WriteLine("  ⚠ Fatura oluşturulamadı. Sonraki adımlar atlanacak.");
        }
        else
        {
            // ── 16. Save Invoice Desc (line item) ──────────────────
            if (Confirm("save_invoice_desc — Faturaya kalem ekle"))
            {
                Console.Write("  Mal/Hizmet adı: ");
                var goods = Console.ReadLine()?.Trim() ?? "";
                Console.Write("  Birim (ör: Adet, kg): ");
                var gUnit = Console.ReadLine()?.Trim() ?? "";
                Console.Write("  Miktar: ");
                decimal.TryParse(Console.ReadLine()?.Trim(), out var gNumber);
                Console.Write("  Toplam tutar: ");
                decimal.TryParse(Console.ReadLine()?.Trim(), out var fullAmount);
                Console.Write("  KDV tutarı: ");
                decimal.TryParse(Console.ReadLine()?.Trim(), out var drgAmount);

                Console.WriteLine("=== Invoice Service: Save Invoice Desc ===");
                var descResult = await invoiceClient.SaveInvoiceDescAsync(new InvoiceDescItem
                {
                    Id = 0,
                    InvoiceId = savedInvoiceId,
                    Goods = goods,
                    GUnit = gUnit,
                    GNumber = gNumber,
                    FullAmount = fullAmount,
                    DrgAmount = drgAmount,
                    AqciziAmount = 0,
                    AkcizId = 0
                });
                Console.WriteLine($"  Result: {descResult}");
            }

            // ── 17. Activate invoice ───────────────────────────────
            if (Confirm("change_invoice_status — Faturayı aktifleştir (status=1)"))
            {
                Console.WriteLine("=== Invoice Service: Change Invoice Status ===");
                var statusResult = await invoiceClient.ChangeInvoiceStatusAsync(
                    invoiceId: savedInvoiceId,
                    status: 1
                );
                Console.WriteLine($"  Result: {statusResult}");
            }
        }
    }
    catch (WayBillServiceException ex)
    {
        Console.WriteLine($"  Error: {ex.Message}");
    }
}

// ── 18. Get Seller Invoices ────────────────────────────────────
if (Confirm("get_seller_invoices — Satıcı faturalarını listele"))
{
    Console.WriteLine("=== Invoice Service: Get Seller Invoices ===");
    try
    {
        var sellerInvoices = await invoiceClient.GetSellerInvoicesAsync(new InvoiceSearchFilter
        {
            UnId = invoiceSellerUnId,
            StartDate = DateTime.Today.AddDays(-30),
            EndDate = DateTime.Today,
            OperationStartDate = DateTime.Today.AddDays(-30).ToString("yyyy-MM"),
            OperationEndDate = DateTime.Today.ToString("yyyy-MM")
        });
        Console.WriteLine($"  Result: {sellerInvoices}");
    }
    catch (WayBillServiceException ex)
    {
        Console.WriteLine($"  Error: {ex.Message}");
    }
}

// ── 19. Get Buyer Invoices ─────────────────────────────────────
if (Confirm("get_buyer_invoices — Alıcı faturalarını listele"))
{
    Console.WriteLine("=== Invoice Service: Get Buyer Invoices ===");
    try
    {
        var buyerInvoices = await invoiceClient.GetBuyerInvoicesAsync(new InvoiceSearchFilter
        {
            UnId = invoiceSellerUnId,
            StartDate = DateTime.Today.AddDays(-30),
            EndDate = DateTime.Today,
            OperationStartDate = DateTime.Today.AddDays(-30).ToString("yyyy-MM"),
            OperationEndDate = DateTime.Today.ToString("yyyy-MM")
        });
        Console.WriteLine($"  Result: {buyerInvoices}");
    }
    catch (WayBillServiceException ex)
    {
        Console.WriteLine($"  Error: {ex.Message}");
    }
}

Console.WriteLine("\nTüm işlemler tamamlandı.");
