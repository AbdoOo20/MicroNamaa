using MicroNamaa.Domain.Enums;

namespace MicroNamaa.Application.Services.Audit;

/// <summary>Arabic names of the actions, records and fields shown in the audit log, and readable values for enum fields.</summary>
public static class AuditLabels
{
    public static string Action(string action) => action switch
    {
        "Create" => "إضافة",

        "Update" => "تعديل",

        "Delete" => "حذف",

        _ => action
    };

    public static string Verb(string action) => action switch
    {
        "Create" => "أضاف",

        "Update" => "عدّل",

        "Delete" => "حذف",

        _ => action
    };

    public static string Entity(string entityName) => entityName switch
    {
        "Merchant" => "المتجر",

        "MerchantApplication" => "طلب الاشتراك",

        "Branch" => "الفرع",

        "Register" => "نقطة البيع",

        "Category" => "التصنيف",

        "Product" => "المنتج",

        "Warehouse" => "المخزن",

        "Customer" => "العميل",

        "Supplier" => "المورد",

        "Promotion" => "العرض",

        "SalesInvoice" => "فاتورة البيع",

        "SalesReturn" => "المرتجع",

        "PurchaseOrder" => "طلب الشراء",

        "CustomerBalanceEntry" => "حركة حساب العميل",

        "SupplierBalanceEntry" => "حركة حساب المورد",

        "User" => "المستخدم",

        "StaffPermission" => "صلاحية الموظف",

        "Ticket" => "تذكرة الدعم",

        _ => entityName
    };

    private static readonly Dictionary<string, string> Fields = new(StringComparer.Ordinal)
    {
        ["Name"] = "الاسم",

        ["FullName"] = "الاسم",

        ["OwnerName"] = "اسم المالك",

        ["BusinessName"] = "اسم النشاط",

        ["Phone"] = "رقم الهاتف",

        ["PhoneNumber"] = "رقم الهاتف",

        ["Email"] = "البريد",

        ["UserName"] = "اسم الدخول",

        ["City"] = "المدينة",

        ["Address"] = "العنوان",

        ["Location"] = "الموقع",

        ["Notes"] = "ملاحظات",

        ["Note"] = "ملاحظة",

        ["Description"] = "الوصف",

        ["Status"] = "الحالة",

        ["IsActive"] = "مفعّل",

        ["Sku"] = "SKU",

        ["Barcode"] = "الباركود",

        ["Cost"] = "التكلفة",

        ["Price"] = "السعر",

        ["LowStockThreshold"] = "حد المخزون القليل",

        ["CategoryId"] = "التصنيف",

        ["ProductId"] = "المنتج",

        ["CustomerId"] = "العميل",

        ["SupplierId"] = "المورد",

        ["WarehouseId"] = "المخزن",

        ["DefaultWarehouseId"] = "مخزن البيع الافتراضي",

        ["BranchId"] = "الفرع",

        ["RegisterId"] = "نقطة البيع",

        ["CashierId"] = "أمين الصندوق",

        ["Capacity"] = "السعة",

        ["Balance"] = "الرصيد",

        ["CreditLimit"] = "حد الائتمان",

        ["LoyaltyPoints"] = "النقاط",

        ["ContactPerson"] = "مسؤول التواصل",

        ["TaxNumber"] = "الرقم الضريبي",

        ["TaxRate"] = "نسبة الضريبة",

        ["Number"] = "الرقم",

        ["Type"] = "النوع",

        ["Value"] = "القيمة",

        ["Scope"] = "النطاق",

        ["MinOrderAmount"] = "أقل قيمة للطلب",

        ["StartsAt"] = "يبدأ",

        ["EndsAt"] = "ينتهي",

        ["Amount"] = "المبلغ",

        ["BalanceAfter"] = "الرصيد بعدها",

        ["Reference"] = "المرجع",

        ["PaymentMethod"] = "طريقة الدفع",

        ["RefundMethod"] = "طريقة الاسترداد",

        ["Subtotal"] = "الإجمالي قبل الخصم",

        ["ItemsDiscount"] = "خصم الأصناف",

        ["OrderDiscount"] = "خصم الفاتورة",

        ["PointsDiscount"] = "خصم النقاط",

        ["PointsRedeemed"] = "النقاط المستخدمة",

        ["PointsEarned"] = "النقاط المكتسبة",

        ["TaxAmount"] = "الضريبة",

        ["Total"] = "الإجمالي",

        ["PaidAmount"] = "المدفوع",

        ["DueAmount"] = "المتبقي",

        ["TenderedAmount"] = "المبلغ المستلم",

        ["ChangeAmount"] = "الباقي المُعاد للعميل",

        ["ReturnedAmount"] = "المرتجع",

        ["TotalCost"] = "تكلفة البضاعة",

        ["Discount"] = "الخصم",

        ["ShippingCost"] = "الشحن",

        ["PaymentTerms"] = "شروط الدفع",

        ["OrderDate"] = "تاريخ الطلب",

        ["ExpectedAt"] = "التاريخ المتوقع",

        ["DueDate"] = "تاريخ الاستحقاق",

        ["DeliveredAt"] = "تاريخ الاستلام",

        ["CompletedAt"] = "تاريخ الإتمام",

        ["CancelledAt"] = "تاريخ الإلغاء",

        ["CancelReason"] = "سبب الإلغاء",

        ["Reason"] = "السبب",

        ["JobTitle"] = "المسمى الوظيفي",

        ["MonthlyTarget"] = "الهدف الشهري",

        ["SubscriptionEndsAt"] = "انتهاء الاشتراك",

        ["MaxBranches"] = "أقصى عدد فروع",

        ["MaxUsers"] = "أقصى عدد مستخدمين",

        ["AllowNegativeStock"] = "السماح بالمخزون السالب",

        ["DefaultLowStockThreshold"] = "حد المخزون القليل الافتراضي",

        ["LoyaltyEnabled"] = "نقاط الولاء",

        ["PointsPerCurrencyUnit"] = "نقاط لكل دينار",

        ["PointValue"] = "قيمة النقطة",

        ["MinPointsToRedeem"] = "أقل نقاط للاستخدام",

        ["ReceiptFooter"] = "تذييل الإيصال",

        ["SortOrder"] = "الترتيب",

        ["Subject"] = "الموضوع",

        ["Category"] = "التصنيف",

        ["Area"] = "القسم",

        ["Actions"] = "الصلاحيات",

        ["AdminNote"] = "ملاحظة الإدارة",

        ["ManualDiscountType"] = "نوع الخصم اليدوي",

        ["ManualDiscountValue"] = "قيمة الخصم اليدوي",

        ["PromotionName"] = "العرض",

        ["ClientKey"] = "رقم الجهاز",

        ["PointsReversed"] = "النقاط المرجعة",

        ["OpenedById"] = "مقدِّم التذكرة",

        ["AnsweredById"] = "المجيب",

        ["Answer"] = "الرد"
    };

    /// <summary>Fields that only matter to the system and are left out of Changes.</summary>
    public static readonly IReadOnlySet<string> Hidden = new HashSet<string>(StringComparer.Ordinal) { "Id", "MerchantId", "LockoutEnabled", "TwoFactorEnabled", "PhoneNumberConfirmed", "EmailConfirmed", "IsStaff", "PromotionId", "SalesInvoiceId", "SalesReturnId", "PurchaseOrderId", "PasswordHash", "SecurityStamp", "ConcurrencyStamp", "NormalizedUserName", "NormalizedEmail", "AccessFailedCount", "LockoutEnd", "RefreshTokenHash", "RefreshTokenExpiresAt" };

    public static string Field(string field) => Fields.GetValueOrDefault(field, field);

    /// <summary>The readable value of an enum field (saved as a number or as its name), or null when the field is not an enum.</summary>
    public static string? EnumValue(string entityName, string field, string value)
    {
        var type = EnumType(entityName, field);

        if (type is null || !Enum.TryParse(type, value, ignoreCase: true, out var parsed))
        {
            return null;
        }

        return Name((Enum)parsed);
    }

    private static Type? EnumType(string entityName, string field) => (entityName, field) switch
    {
        ("SalesInvoice", "Status") => typeof(SalesInvoiceStatus),

        ("PurchaseOrder", "Status") => typeof(PurchaseOrderStatus),

        ("Merchant", "Status") => typeof(MerchantStatus),

        ("MerchantApplication", "Status") => typeof(MerchantApplicationStatus),

        ("Ticket", "Status") => typeof(TicketStatus),

        ("Ticket", "Category") => typeof(TicketCategory),

        (_, "Status") => typeof(RecordStatus),

        (_, "PaymentMethod") => typeof(PaymentMethod),

        (_, "RefundMethod") => typeof(RefundMethod),

        ("Promotion", "Type") or (_, "ManualDiscountType") => typeof(DiscountType),

        ("Promotion", "Scope") => typeof(PromotionScope),

        ("CustomerBalanceEntry" or "SupplierBalanceEntry", "Type") => typeof(BalanceEntryType),

        _ => null
    };

    private static string Name(Enum value) => value switch
    {
        RecordStatus.Draft => "مسودة",

        RecordStatus.Active => "نشط",

        RecordStatus.Archived => "مؤرشف",

        SalesInvoiceStatus.Draft => "مسودة",

        SalesInvoiceStatus.Completed => "مكتملة",

        SalesInvoiceStatus.Cancelled => "ملغية",

        PurchaseOrderStatus.Draft => "مسودة",

        PurchaseOrderStatus.Pending => "قيد الانتظار",

        PurchaseOrderStatus.InTransit => "في الطريق",

        PurchaseOrderStatus.Delivered => "تم الاستلام",

        PurchaseOrderStatus.Cancelled => "ملغي",

        MerchantStatus.Active => "نشط",

        MerchantStatus.Suspended => "موقوف",

        MerchantApplicationStatus.Pending => "قيد المراجعة",

        MerchantApplicationStatus.Approved => "مقبول",

        MerchantApplicationStatus.Rejected => "مرفوض",

        TicketStatus.Open => "مفتوحة",

        TicketStatus.Answered => "تم الرد",

        TicketStatus.Closed => "مغلقة",

        TicketCategory.Technical => "مشكلة فنية",

        TicketCategory.Billing => "الفواتير والدفع",

        TicketCategory.Subscription => "الاشتراك",

        TicketCategory.FeatureRequest => "طلب ميزة",

        TicketCategory.General => "عام",

        PaymentMethod.Cash => "نقدًا",

        PaymentMethod.Card => "بطاقة",

        PaymentMethod.Deferred => "بالآجل",

        PaymentMethod.BankTransfer => "تحويل بنكي",

        RefundMethod.Cash => "نقدًا",

        RefundMethod.Card => "بطاقة",

        RefundMethod.CustomerBalance => "رصيد العميل",

        DiscountType.Percentage => "نسبة",

        DiscountType.FixedAmount => "مبلغ ثابت",

        PromotionScope.Order => "الفاتورة",

        PromotionScope.Product => "منتج",

        PromotionScope.Category => "تصنيف",

        BalanceEntryType.Invoice => "فاتورة",

        BalanceEntryType.Payment => "دفعة",

        BalanceEntryType.Return => "مرتجع",

        BalanceEntryType.Cancellation => "إلغاء",

        BalanceEntryType.Adjustment => "تسوية",

        _ => value.ToString()
    };
}
