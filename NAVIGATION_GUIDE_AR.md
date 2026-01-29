# 🗺️ خريطة التنقل بين الصفحات - دليل المستخدم

## 🏠 من صفحة Dashboard (لوحة التحكم)

### 1️⃣ صفحة قائمة الفواتير (Invoices List)
**الطريقة الأولى:**
- اضغط على زر "View All →" بجانب "Recent Invoices" في Dashboard

**الطريقة الثانية:**
- اكتب مباشرة في المتصفح:
```
http://localhost:4200/admin/invoices
```

### 2️⃣ صفحة إنشاء فاتورة جديدة (Create Invoice)
**الطريقة الأولى:**
- من صفحة Invoices List، اضغط على زر "+ Create Invoice"

**الطريقة الثانية:**
- اكتب مباشرة في المتصفح:
```
http://localhost:4200/admin/invoices/create
```

### 3️⃣ صفحة تفاصيل الفاتورة (Invoice Details - Admin View)
**الطريقة الأولى:**
- من صفحة Invoices List، اضغط على أي فاتورة لعرض تفاصيلها

**الطريقة الثانية:**
- اكتب مباشرة في المتصفح (مع تغيير الرقم):
```
http://localhost:4200/admin/invoices/1
```

---

## 👤 صفحات العميل (Customer Pages)

### 1️⃣ صفحة عرض الفاتورة للعميل (Customer Invoice View)
- استخدم التوكن (token) من قاعدة البيانات:
```
http://localhost:4200/invoice/8b448b09-98c6-467a-a74d-97f109167fd1
```
- هذا التوكن خاص بفاتورة #123 - Ahmed

### 2️⃣ صفحة نجاح الدفع (Payment Success)
```
http://localhost:4200/payment/success?invoiceNumber=%23123&amount=100
```

### 3️⃣ صفحة فشل الدفع (Payment Failed)
```
http://localhost:4200/payment/failed
```

---

## 🔧 حل مشاكل شائعة

### مشكلة الـ Status يظهر كأرقام بدل نص
**المشكلة:** في Dashboard تظهر الحالة كأرقام (0, 1, 2, 3, 4, 5) بدل (Draft, Issued, Pending, Paid, Failed, Cancelled)

**الحل:**
1. تأكد من ملف الـ Model:
   ```
   C:\Users\Mustafa\Desktop\BillingSystems\billing-system-ui\src\app\core\models\invoice.model.ts
   ```

2. يجب أن يكون الـ Enum كده:
   ```typescript
   export enum InvoiceStatus {
     Draft = 'Draft',
     Issued = 'Issued',
     Pending = 'Pending',
     Paid = 'Paid',
     Failed = 'Failed',
     Cancelled = 'Cancelled'
   }
   ```

3. لو لقيته كده (بدل نصوص):
   ```typescript
   export enum InvoiceStatus {
     Draft,
     Issued,
     Pending,
     Paid,
     Failed,
     Cancelled
   }
   ```
   غيّره للكود الأول وأعد تشغيل Angular:
   ```bash
   # أوقف السيرفر الحالي (Ctrl+C)
   # ثم أعد تشغيله
   ng serve
   ```

---

## 🎯 خطوات تجربة سريعة

### ✅ من Dashboard:
1. اضغط "View All →" للذهاب لصفحة Invoices List
2. اضغط "+ Create Invoice" لإنشاء فاتورة جديدة
3. اضغط على أي فاتورة لعرض تفاصيلها

### ✅ روابط مباشرة للتجربة:
```
Dashboard:          http://localhost:4200/admin/dashboard
Invoices List:       http://localhost:4200/admin/invoices
Create Invoice:      http://localhost:4200/admin/invoices/create
Invoice Details:     http://localhost:4200/admin/invoices/1
Customer Invoice:    http://localhost:4200/invoice/8b448b09-98c6-467a-a74d-97f109167fd1
Payment Success:     http://localhost:4200/payment/success
Payment Failed:      http://localhost:4200/payment/failed
```

---

## 🔄 تدفق العمل المتوقع

### تدفق الفاتورة:
1. **Admin** يسجل دخوله → Dashboard
2. **Admin** ينشئ فاتورة → Create Invoice
3. **Admin** يصدر الفاتورة → Issue Invoice
4. **Customer** يفتح رابط الفاتورة → Invoice View
5. **Customer** يدفع الفاتورة → Payment Processing
6. **System** يظهر صفحة النجاح/الفشل → Success/Failed Page

---

## 📝 ملاحظات هامة

- 🔐 كل صفحات الـ Admin محمية بتسجيل الدخول
- 🔗 روابطة الفواتير للعملاء عامة (لا تحتاج تسجيل دخول)
- 💳 صفحات الدفع متاحة للجميع
- 📊 Dashboard يعرض إحصائيات مباشرة
- 🔍 يمكن البحث والفلترة في صفحة Invoices List

---

## 🚀 اختصارات لوحة المفاتيح

- **Ctrl + K** للبحث السريع (إذا متوفر)
- **Esc** للرجوع للصفحة السابقة
- **F5** لتحديث الصفحة الحالية

---

**تم التحديث:** 29 يناير 2026  
**الإصدار:** 2.0  
**الإطار:** Angular 17 + .NET 10
