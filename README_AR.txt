مشروع نظام بطاقات التعريف التجريبية
Visual Basic .NET Windows Forms + Microsoft SQL Server

المكونات:
- IdentityCardDemo.sln: الحل الذي يفتح في Visual Studio.
- IdentityCardDemo.vbproj: مشروع VB.NET يستهدف .NET Framework 4.8.
- MainForm.vb و Program.vb: الشيفرة المصدرية للواجهة والوظائف.
- Database/InitializeDatabase.sql: إنشاء قاعدة البيانات والجدول والفهرس.
- App.config: إعداد الاتصال الافتراضي بـ SQL Server LocalDB.

متطلبات التشغيل:
1) Windows.
2) Visual Studio 2019 أو أحدث مع .NET desktop development.
3) .NET Framework 4.8 Developer Pack.
4) SQL Server Express LocalDB أو SQL Server مع SSMS.

إعداد قاعدة البيانات:
1) افتح SQL Server Management Studio (SSMS).
2) اتصل بـ (localdb)\MSSQLLocalDB، أو بخادم SQL Server الخاص بك.
3) افتح Database/InitializeDatabase.sql ونفّذه.
4) إذا كان اسم الخادم مختلفاً، افتح App.config وعدّل Data Source:
   - LocalDB: (localdb)\MSSQLLocalDB
   - SQL Express: .\SQLEXPRESS
   - خادم آخر: SERVERNAME أو SERVERNAME\INSTANCE
5) افتح IdentityCardDemo.sln في Visual Studio ثم Build ثم Start.

آلية العمل:
- أدخل رقم السجل والاسم الأول واسم الأب واللقب، وحدد الجنس وفصيلة الدم.
- يمكن اختيار صورة شخصية، وتُحفظ الصورة داخل SQL Server في العمود Photo.
- تتحدث معاينة البطاقة أثناء إدخال البيانات.
- اضغط طباعة واختر الطابعة.
- بعد إرسال مهمة الطباعة يتغير الزر إلى حفظ.
- اضغط حفظ لإضافة السجل إلى جدول PersonCards.
- استخدم البحث، أو انقر نقراً مزدوجاً على سجل في الجدول لاستعراضه.

ملاحظات فنية:
- الحقول الاختيارية تقبل الفراغ، أما رقم السجل والاسم الأول واسم الأب واللقب والجنس وفصيلة الدم فهي مطلوبة.
- رقم السجل فريد ولا يسمح بتكراره.
- الطباعة تعتمد على قبول Windows لمهمة الطباعة؛ تأكد من الطابعة قبل الحفظ.
- هذا إصدار أولي للمصدر، ويجب اختباره على جهاز Windows وSQL Server الفعلي قبل الاعتماد.
- البطاقة واجهة تعريف تجريبية مستقلة، وليست بطاقة هوية حكومية أو بديلاً عنها. لا يتضمن المشروع شعارات حكومية أو عناصر أمنية أو باركوداً رسمياً.
