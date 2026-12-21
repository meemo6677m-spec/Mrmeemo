# رفع سيرفر GSMCode.Pro على Altare (Docker App + MySQL)

الدليل ده بيشرح خطوة بخطوة إزاي تشغّل الـ PHP server بتاع الأداة على حساب Altare المجاني.
الطريقة: **GitHub** يبني صورة Docker تلقائيًا (PHP 8.3 + Apache) → ترفعها على GHCR → **Altare Docker App** تسحبها وتشغّلها → **Altare MySQL** قاعدة البيانات.

---

## الملفات اللي هترفعها على GitHub

كل الملفات جاهزة في فولدر `Altare-Deploy`:

```
Altare-Deploy\
├── .github\workflows\server-image.yml   ← يتبني تلقائيًا على GitHub Actions
├── server\                              ← فولدر السيرفر (PHP + Dockerfile + إعدادات)
├── schema.sql                           ← تعريف جدول serial_numbers (اختياري لو فعّلت AUTO_INIT)
└── README_ALTARE.md                     ← الدليل ده
```

> الريبو الحالي فيه نسخ قديمة من `api.php` و `CheckSN.php` في الجذر — مش مشكلة، الـ image بياخد الملفات من فولدر `server/` بس. لو حبيت تنضفها بعدين امسحها.

### 1) ارفع فولدر `server`
- افتح الريبو: `https://github.com/meemo6677m-spec/Mrmeemo`
- **Add file → Upload files**
- اسحب فولدر `server` كامل (من `Altare-Deploy\server`) وارميه في الصفحة → **Commit changes**.

### 2) أضف ملف الـ Workflow
- في الريبو: **Add file → Create new file**
- اكتب الاسم بالظبط: `.github/workflows/server-image.yml`
- الصق محتوى الملف `Altare-Deploy\.github\workflows\server-image.yml` → **Commit changes**.

أول ما تعمل Commit للخطوتين، الـ Workflow هيشتغل تلقائيًا (GitHub → تبويب **Actions** → "Build server image").
استنى لحد ما تظهر العلامة الخضراء ✅ (حوالي دقيقة أو دقيقتين).

### 3) خلّي صورة الـ Docker عامة (Public)
عشان Altare تسحبها من غير تسجيل دخول:
- اضغط على صورة حسابك فوق يمين ← **Your packages** (أو من البروفايل → تبويب **Packages**)
- اختار `mrmeemo-server` → **Package settings**
- تحت **Danger Zone** → **Change visibility** → **Public** → أكد الاسم.

اسم الصورة النهائي:
```
ghcr.io/meemo6677m-spec/mrmeemo-server:latest
```
> بديل لو عايز تسيبها Private: اعمل GitHub Token (Classic) بصلاحية `read:packages`، وفي Altare فعّل **Private registry** وحط اسم المستخدم والتوكن.

---

## إعداد Altare

### 4) اعمل قاعدة MySQL
- افتح `https://console.altare.gg/storage/mysql` → **Create database**
- الاسم مثلًا `gsmpro`، المنطقة الأقرب لك، أصغر حجم (المجاني: 256MB RAM / 1GB disk).
- **مش محتاج تعمل الجداول يدويًا** — السيرفر هيعملها لوحده (خطوة 6).

### 5) اعمل Docker App
- افتح `https://console.altare.gg/apps/new` → اختر **Docker image**
- **Image:** `ghcr.io/meemo6677m-spec/mrmeemo-server:latest` → اضغط **Check**
- الإعدادات:

| الحقل | القيمة |
|---|---|
| **Port** | `80` |
| **Data folder** | `/var/www/html/storage` |
| **Region** | الأقرب لك (مثلًا Europe / Frankfurt) |
| **Name** | مثلًا `gsmpro` (لو محجوز هيتزود بحروف/أرقام) |
| **Size** | أصغر مقاس مناسب |

- في **Variables** أضف:

| المتغير | القيمة |
|---|---|
| `GSMCODEPRO_STORAGE_DIR` | `/var/www/html/storage` |
| `GSMCODEPRO_DB_AUTO_INIT` | `1` |
| `GSMCODEPRO_PUBLIC_URL` | رابط التطبيق بعد الإنشاء، مثل `https://gsmpro.go.altare.global` |

- اضغط إنشاء، واستنى لحد ما الحالة تبقى **Running**.
- خُد الرابط اللي هيظهر لك بالشكل: `https://<name>.go.altare.global`.

> الـ Data folder هي المكان الوحيد اللي بيفضل محفوظ بعد أي إعادة نشر: `storage/ramdisk` و `storage/Passcode` و `storage/diags`.

### 6) اربط الـ MySQL بالتطبيق
- ارجع لصفحة قاعدة البيانات: **Storage → MySQL → gsmpro → Overview**
- اضغط **Connect to an app** → اختار التطبيق `gsmpro` → **Connect**
- ده هيضيف تلقائيًا المتغيرات `MYSQL_HOST` و `MYSQL_PORT` و `MYSQL_USER` و `MYSQL_PASSWORD` و `MYSQL_DATABASE` ويعمل إعادة نشر للتطبيق.
- السيرفر بيقرأ المتغيرات دي تلقائيًا، ويتصل بـ MySQL عبر TLS على البورت المخصص، وأول طلب هيعمل جدول `serial_numbers` لو مش موجود (بسبب `GSMCODEPRO_DB_AUTO_INIT=1`).
- بعد ما تتأكد إن كل حاجة شغالة، تقدر تشيل `GSMCODEPRO_DB_AUTO_INIT` من Variables (اختياري).

---

## الاختبار

1. افتح في المتصفح:
   ```
   https://<name>.go.altare.global/version.php
   ```
   المفروض يظهر: `7`

2. اختبر قاعدة البيانات:
   ```
   https://<name>.go.altare.global/CheckSN.php?service=1&serial=TEST123
   ```
   - لو ظهر **`UNAUTHORIZED`** (كود 200) → الاتصال بقاعدة البيانات شغال والجدول اتعمل ✅ (السيريال ده مش موجود في الجدول، وده الطبيعي).
   - لو ظهر **خطأ 503** → قاعدة البيانات مش متصلة؛ راجع Logs التطبيق في Altare (غالبًا المتغيرات أو `GSMCODEPRO_DB_AUTO_INIT`).

3. **عند العميل:** عدّل ملف `server.json` اللي بجانب `GSMCode.pro_AIO.exe`:
   ```json
   {
     "baseUrl": "https://<name>.go.altare.global/",
     "helloUrl": ""
   }
   ```
   كده الأداة هتوجه كل الطلبات للسيرفر الجديد بدون إعادة بناء.

4. لإضافة سيريال مسموح به (اختياري): شغّل SQL على قاعدة البيانات من أي MySQL client:
   ```sql
   INSERT INTO serial_numbers (serial, service_id, is_authorized)
   VALUES ('F2LXXXXXXXX', 1, 1);
   ```
   (اسم القاعدة/المستخدم/الباسورد/البروت من صفحة Overview في Altare.)

---

## بعد كده: أي تعديل في كود السيرفر
- عدّل الملفات في فولدر `server/` على GitHub → الـ Workflow يبني صورة جديدة تلقائيًا → من Altare افتح التطبيق واضغط **Redeploy** (أو فعّل **Update automatically** في إعدادات الصورة وهيسحب التحديث خلال 15 دقيقة).
- ملفات `storage/` مش بتتمسح مع إعادة النشر.

---

## متغيرات البيئة الاختيارية

| المتغير | الوظيفة |
|---|---|
| `GSMCodePro_DB_HOST` / `MYSQL_HOST` | هوست MySQL (الاثنان مدعومان، و`GSMCodePro_*` له الأولوية) |
| `GSMCodePro_DB_PORT` / `MYSQL_PORT` | بورت MySQL (الافتراضي 3306) |
| `GSMCodePro_DB_NAME` / `MYSQL_DATABASE` | اسم قاعدة البيانات |
| `GSMCodePro_DB_USER` / `MYSQL_USER` | مستخدم قاعدة البيانات |
| `GSMCodePro_DB_PASS` / `MYSQL_PASSWORD` | كلمة سر قاعدة البيانات |
| `GSMCodePro_DB_SSL_MODE` | `required` (افتراضي لأي هوست غير localhost) / `verify` / `none` |
| `GSMCodePro_DB_SSL_CA` | مسار شهادة CA للتحقق من شهادة السيرفر (يفعّل وضع `verify`) |
| `GSMCODEPRO_DB_AUTO_INIT` | `1` = إنشاء جدول `serial_numbers` تلقائيًا لو مش موجود |
| `GSMCODEPRO_STORAGE_DIR` | مسار التخزين الدائم (الافتراضي `/var/www/html/storage` في الصورة) |
| `GSMCODEPRO_PUBLIC_URL` | رابط التطبيق العام (يُستخدم لنداء `api.php` من `diags`) |
| `GSMCODEPRO_TELEGRAM_BOT_TOKEN` | توكن بوت تيليجرام (اختياري) |
| `GSMCODEPRO_TELEGRAM_GROUP_CHAT_ID` | ID الجروب (اختياري) |
| `GSMCODEPRO_TELEGRAM_PRIVATE_CHAT_ID` | ID المحادثة الخاصة (اختياري) |
| `GSMCODEPRO_TELEGRAM_THREAD_ID` | Thread ID (اختياري) |

> الأسرار كلها تتظبط في Altare Variables — مش مكتوبة في الكود ولا في صورة الـ Docker.

---

## ملاحظات وحدود لازم تعرفها

- **الخطة المجانية في Altare:** تطبيق واحد فقط (4GB RAM / 125% CPU / 15GB مساحة)، قاعدة MySQL واحدة (256MB RAM / 1GB)، 3 أيام باك أب. سيرفرات الويب مش بتنام وقت الخمول حسب صفحات المساعدة، لكن مفيش SLA مضمون على المجاني.
- **الملفات الناقصة في الريبو:** `AIO_UsbLiter8/hello-nochange/index.php` (الباك-إند الفعلي) وملفات الـ ramdisk / hello / diags ZIP مش موجودة في السورس؛ الـ image فيه الملفات الموجودة فعلًا بس. الأجزاء الناقصة دي محتاجة تتحط في مكانها أو ترفع في `storage` حسب الحالة.
- **رفع الملفات كبيرة الحجم:** php.ini مضبوط على 512MB كحد أقصى للـ upload.
- **الحماية:** فولدر `storage` ممنوع الوصول المباشر له عبر الويب (Apache `Require all denied`) — الملفات بتتقدم فقط من خلال سكربتات PHP.

---

## حل المشاكل الشائعة

| المشكلة | الحل |
|---|---|
| Actions فشل: `context ./server not found` | ارفع فولدر `server` على الريبو أولًا ثم أعد تشغيل الـ Workflow (Actions → Run workflow) |
| Altare مش عارف يسحب الصورة | تأكد إن الـ Package عامة (Public) أو حط بيانات Private registry |
| `/CheckSN.php` يرجع 503 | افتح Logs التطبيق في Altare؛ تأكد من Connect to app وإن `GSMCODEPRO_DB_AUTO_INIT=1` موجود وقت أول طلب |
| صفحة 404 على `/CheckSN.php` | غالبًا الصورة مش اتحدثت أو الـ app بيشاور على صورة غلط؛ اضغط Redeploy |
| الـ App مش بيفتح | راجع Logs؛ تأكد Port = 80 و Data folder = `/var/www/html/storage` |
| `errcode` SSL من MySQL | جرّب `GSMCodePro_DB_SSL_MODE=required`، أو نزّل شهادة القاعدة من Altare وحطها في الصورة واضبط `GSMCodePro_DB_SSL_CA` |

---

## تحديث محلي (لو حبيت تجرب قبل الرفع)
- نسخة السيرفر الأصلية موجودة في `GSMCode.Pro Data Server\` (تم تعديلها بنفس التعديلات).
- فولدر `Altare-Deploy\server\` هو نسخة الرفع على GitHub — أي تعديل في السيرفر اعمل نسخة منه هناك.
