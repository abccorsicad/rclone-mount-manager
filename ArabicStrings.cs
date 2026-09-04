// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System.Collections.Generic;

namespace RcloneMountManager
{
    /// <summary>Arabic translation of every UI string. Mirrors DefaultStrings.cs key-for-key.</summary>
    public static class ArabicStrings
    {
        public static Dictionary<string, string> Build()
        {
            return new Dictionary<string, string>
            {
                { "_meta.language_name", "العربية" },

                { "common.ok", "موافق" },
                { "common.cancel", "إلغاء" },
                { "common.error", "خطأ" },
                { "common.missingdata", "بيانات ناقصة" },
                { "common.invaliddata", "بيانات غير صالحة" },
                { "common.yes", "نعم" },
                { "common.no", "لا" },
                { "common.filter.zip", "ملفات zip (*.zip)|*.zip" },
                { "common.close", "إغلاق" },

                { "mainform.title", "مدير تحميل rclone" },
                { "mainform.menu.file", "ملف" },
                { "mainform.menu.import", "استيراد..." },
                { "mainform.menu.export", "تصدير..." },
                { "mainform.menu.rclonepath", "مسار rclone.exe..." },
                { "mainform.menu.dependencies", "التحقق من المكوّنات (rclone/WinFsp)..." },
                { "mainform.menu.exit", "خروج" },
                { "mainform.menu.about", "حول" },
                { "mainform.menu.view", "عرض" },
                { "mainform.menu.columns", "الأعمدة" },
                { "mainform.menu.language", "اللغة" },

                { "mainform.column.name", "الاسم" },
                { "mainform.column.remote", "Remote" },
                { "mainform.column.type", "النوع" },
                { "mainform.column.mountpoint", "نقطة التحميل" },
                { "mainform.column.status", "آخر إجراء" },
                { "mainform.column.running", "تم التحميل" },

                { "mainform.button.new", "جديد" },
                { "mainform.button.mount", "تحميل" },
                { "mainform.button.unmount", "إلغاء التحميل" },
                { "mainform.button.edit", "تعديل" },
                { "mainform.button.delete", "حذف" },
                { "mainform.button.openpath", "فتح المسار" },
                { "mainform.button.rclonegui", "إعداد المتصفح" },
                { "mainform.button.unmountall", "إلغاء تحميل الكل" },
                { "mainform.unmountall.confirm", "سيتم إنهاء {0} من عمليات rclone النشطة، بغض النظر عن التحميل الذي تنتمي إليه. متابعة؟" },
                { "mainform.unmountall.none", "لا توجد عمليات rclone نشطة حاليًا." },
                { "mainform.rclonegui.failed", "تعذّر تشغيل rclone gui:\n{0}" },

                { "mainform.status.unconfigured", "غير معدّ" },
                { "mainform.status.active", "نشط" },
                { "mainform.status.inactive", "غير نشط" },
                { "mainform.status.remotemissing", "لم يتم العثور على Remote في rclone" },

                { "mainform.error.readremotes", "تعذّرت قراءة الـ remotes من rclone:\n{0}\n\nتحقق من مسار rclone.exe من ملف > مسار rclone.exe..." },

                { "mainform.delete.mountactive.title", "التحميل نشط" },
                { "mainform.delete.mountactive", "قم بإلغاء تحميل القرص أولاً: لا يمكن حذف تحميل نشط." },
                { "mainform.delete.confirm.title", "تأكيد الحذف" },
                { "mainform.delete.confirm", "حذف \"{0}\"؟\n\nستتم إزالته من قائمة هذا البرنامج ومن rclone (\"rclone config delete\"): لن تتمكن من تحميله مجددًا حتى تُعيد إعداده من الصفر. لن تتأثر الملفات في السحابة." },
                { "mainform.delete.rclonefailed", "فشل الحذف من rclone:\n{0}" },

                { "mainform.openpath.failed", "تعذّر فتح \"{0}\":\n{1}" },

                { "mainform.mount.startfailed", "تعذّر بدء التحميل:\n{0}" },
                { "mainform.mount.failed.title", "فشل التحميل" },
                { "mainform.mount.failed", "فشل تحميل \"{0}\" (تم إنهاء rclone، الرمز {1}).\n\n{2}" },
                { "mainform.mount.nodetails", "لا توجد تفاصيل متاحة." },
                { "mainform.mount.timeout.title", "فشل التحميل" },
                { "mainform.mount.timeout", "القرص \"{0}\" غير محمّل بعد مرور {1} ثانية. تحقق من صحة نقطة التحميل ومن وجود المجلدات اللازمة، ثم أعد المحاولة." },
                { "mainform.unmount.failed", "تعذّر إنهاء عملية التحميل:\n{0}" },

                { "mainform.export.title", "تصدير الإعدادات" },
                { "mainform.export.message", "سيحتوي الملف أيضًا على بيانات اعتماد التحميلات (كلمات المرور/المفاتيح، رموز OAuth)، محمية بكلمة المرور التي تحددها هنا. اختر كلمة مرور قوية." },
                { "mainform.export.done", "اكتمل التصدير." },
                { "mainform.export.failed", "فشل التصدير:\n{0}" },

                { "mainform.import.title", "استيراد الإعدادات" },
                { "mainform.import.confirm", "سيؤدي الاستيراد إلى استبدال قائمة تحميلات هذا البرنامج وملف إعدادات rclone المخصص ({0}): سيتم استبدال المحتوى الحالي بمحتوى النسخة الاحتياطية، بما في ذلك الـ remotes.\n\nمتابعة؟" },
                { "mainform.import.password.message", "أدخل كلمة مرور الملف المراد استيراده." },
                { "mainform.import.done", "تم استيراد التحميلات وإعدادات rclone." },
                { "mainform.import.done.noconfig", "تم استيراد التحميلات. لم تحتوِ النسخة الاحتياطية على إعدادات rclone: لم يتم تعديل الإعدادات الحالية." },
                { "mainform.import.failed", "فشل الاستيراد:\n{0}" },

                { "mainform.rclonepath.filter", "rclone.exe|rclone.exe|كل الملفات|*.*" },

                { "mainform.bootstrap.title", "إعدادات rclone مخصصة" },
                { "mainform.bootstrap.message", "يستخدم هذا البرنامج ملف إعدادات rclone مخصصًا (منفصلًا عن ملف النظام)، حتى يمكن تصديره/استيراده كنسخة احتياطية.\n\nتم العثور على rclone.conf للنظام يحتوي على remotes معدّة مسبقًا:\n{0}\n\nهل تريد نسخه كنقطة بداية؟" },
                { "mainform.bootstrap.copyfailed", "فشل النسخ:\n{0}" },

                { "mountedit.title.new", "تحميل جديد" },
                { "mountedit.title.edit", "تعديل التحميل: {0}" },

                { "mountedit.group.rclone", "rclone" },
                { "mountedit.group.cloudtype", "نوع السحابة وبيانات الاعتماد" },
                { "mountedit.group.mount", "التحميل" },

                { "mountedit.field.remoteid", "المعرّف الداخلي لـ rclone" },
                { "mountedit.field.displayname", "الاسم المعروض" },
                { "mountedit.field.service", "الخدمة" },
                { "mountedit.field.webdavurl", "رابط WebDAV" },
                { "mountedit.field.vendor", "المزوّد" },
                { "mountedit.field.user", "المستخدم" },
                { "mountedit.field.password", "كلمة المرور" },
                { "mountedit.field.host", "المضيف" },
                { "mountedit.field.port", "المنفذ" },
                { "mountedit.field.provider", "المزوّد" },
                { "mountedit.field.accesskey", "Access Key ID" },
                { "mountedit.field.secretkey", "Secret Access Key" },
                { "mountedit.field.endpoint", "Endpoint (غير AWS)" },
                { "mountedit.field.region", "المنطقة" },
                { "mountedit.field.notes", "ملاحظات" },

                { "mountedit.cloud.drive", "Google Drive (OAuth)" },
                { "mountedit.cloud.onedrive", "Microsoft OneDrive (OAuth)" },
                { "mountedit.cloud.dropbox", "Dropbox (OAuth)" },
                { "mountedit.cloud.webdav", "WebDAV / Nextcloud / ownCloud" },
                { "mountedit.cloud.sftp", "SFTP" },
                { "mountedit.cloud.ftp", "FTP" },
                { "mountedit.cloud.s3", "S3 / تخزين متوافق مع S3" },

                { "mountedit.oauth.hint", "مصادقة OAuth: يؤدي النقر على \"تسجيل الدخول\" إلى فتح نافذة rclone التي تقود إلى تسجيل الدخول في المتصفح." },
                { "mountedit.ftp.explicittls", "استخدام FTPS (TLS صريح)" },
                { "mountedit.ftp.nocheckcert", "عدم التحقق من شهادة الخادم" },

                { "mountedit.button.configure", "إعداد في rclone" },
                { "mountedit.button.login", "تسجيل الدخول (يفتح المتصفح)" },
                { "mountedit.button.advancedparams", "معاملات متقدمة..." },

                { "mountedit.mount.driveletter", "حرف محرك الأقراص" },
                { "mountedit.mount.folder", "مجلد NTFS" },
                { "mountedit.warning.driveinuse", "⚠ هذا القرص متصل بالفعل حاليًا" },
                { "mountedit.warning.folderexists", "⚠ المسار المختار موجود بالفعل" },
                { "mountedit.mount.networkmode", "إظهاره كمحرك أقراص شبكي في مستكشف الملفات (--network-mode)" },
                { "mountedit.mount.autostart", "البدء تلقائيًا عند تسجيل الدخول" },

                { "mountedit.remote.alreadyconfigured", "تم إعداد الـ remote مسبقًا في rclone." },
                { "mountedit.remote.alreadyconfigured.type", "تم إعداد الـ remote مسبقًا في rclone (النوع: {0})." },
                { "mountedit.remote.willusesame", "الـ remote موجود بالفعل في rclone: سيتم استخدام بيانات الاعتماد الحالية." },
                { "mountedit.remote.configured", "✓ تم إعداد الـ remote في rclone." },
                { "mountedit.remote.notcreated", "يبدو أن الـ remote لم يتم إنشاؤه: أعد المحاولة أو تحقق من البيانات المدخلة." },

                { "mountedit.error.needname", "أدخل المعرّف الداخلي للـ remote قبل إعداده." },
                { "mountedit.error.invalidname", "معرّف rclone الداخلي غير صالح: {0}" },
                { "mountedit.error.configurefailed", "فشل الإعداد:\n{0}" },
                { "mountedit.error.selectname", "اختر أو اكتب المعرّف الداخلي لـ remote rclone." },
                { "mountedit.error.configurefirst", "قم أولاً بإعداد الـ remote في rclone باستخدام الزر المخصص." },
                { "mountedit.error.needmountpoint", "أدخل نقطة التحميل." },

                { "advparams.title", "معاملات متقدمة" },
                { "advparams.field.preset", "إعداد مسبق للمعاملات" },
                { "advparams.field.vfsmode", "وضع ذاكرة تخزين VFS المؤقتة" },
                { "advparams.field.buffersize", "حجم المخزن المؤقت (--buffer-size)" },
                { "advparams.field.directio", "الإدخال/الإخراج المباشر (--direct-io)" },
                { "advparams.field.chunksize", "حجم كتلة القراءة (--vfs-read-chunk-size)" },
                { "advparams.field.chunksizelimit", "حد حجم الكتلة (--vfs-read-chunk-size-limit)" },
                { "advparams.field.cachemaxsize", "الحد الأقصى لحجم ذاكرة التخزين المؤقت (--vfs-cache-max-size)" },
                { "advparams.field.cachemaxage", "الحد الأقصى لعمر ذاكرة التخزين المؤقت (--vfs-cache-max-age)" },
                { "advparams.field.extraargs", "معاملات إضافية" },

                { "advparams.button.save", "حفظ" },
                { "advparams.button.saveas", "حفظ باسم..." },
                { "advparams.button.delete", "حذف" },

                { "advparams.presets.title", "الإعدادات المسبقة" },
                { "advparams.saved", "تم حفظ الإعداد المسبق \"{0}\"." },
                { "advparams.saveas.title", "حفظ باسم" },
                { "advparams.saveas.message", "اسم الإعداد المسبق الجديد:" },
                { "advparams.duplicatename.title", "اسم مكرر" },
                { "advparams.duplicatename", "يوجد بالفعل إعداد مسبق بهذا الاسم." },
                { "advparams.lastone", "لا يمكن حذف آخر إعداد مسبق متبقٍّ." },
                { "advparams.delete.confirm.title", "تأكيد الحذف" },
                { "advparams.delete.confirm", "حذف الإعداد المسبق \"{0}\"؟" },

                { "passwordprompt.password", "كلمة المرور" },
                { "passwordprompt.confirm", "تأكيد كلمة المرور" },
                { "passwordprompt.error.empty", "أدخل كلمة مرور." },
                { "passwordprompt.error.mismatch", "كلمتا المرور غير متطابقتين." },
                { "textprompt.error.empty", "أدخل قيمة." },

                { "dependencies.title", "مكوّنات إضافية" },
                { "dependencies.alreadyok", "rclone وWinFsp موجودان ويعملان." },
                { "dependencies.explain.title", "مكوّنات إضافية مطلوبة" },
                { "dependencies.explain.intro", "لكي تعمل هذه الواجهة بشكل صحيح، تحتاج إلى مكوّنين برمجيين:" },
                { "dependencies.explain.rclone", "1. rclone (رخصة MIT) – يدير الاتصال والمزامنة مع خدمات السحابة." },
                { "dependencies.explain.rclone.already", "1. rclone (رخصة MIT) – موجود بالفعل على هذا الجهاز: لن يتم تنزيله مجددًا." },
                { "dependencies.explain.winfsp", "2. WinFsp (رخصة GPLv3/FLOSS) – يتيح تحميل الأقراص السحابية مباشرة في مستكشف ويندوز." },
                { "dependencies.explain.winfsp.already", "2. WinFsp (رخصة GPLv3/FLOSS) – مثبّت بالفعل على هذا الجهاز: لن تتم إعادة تثبيته." },
                { "dependencies.explain.footer", "بالنقر على \"متابعة\"، سيقوم التطبيق بتنزيل rclone وتشغيل مثبّت WinFsp الرسمي." },
                { "dependencies.explain.footer.rcloneonly", "بالنقر على \"متابعة\"، سيقوم التطبيق بتنزيل rclone فقط (WinFsp مثبّت بالفعل)." },
                { "dependencies.explain.footer.winfsponly", "بالنقر على \"متابعة\"، سيقوم التطبيق بتشغيل مثبّت WinFsp الرسمي فقط (rclone موجود بالفعل)." },
                { "dependencies.explain.continue", "متابعة" },

                { "dependencies.progress.title", "تثبيت المكوّنات" },
                { "dependencies.progress.starting", "جارٍ التحضير..." },
                { "dependencies.progress.rclone", "جارٍ تنزيل rclone..." },
                { "dependencies.progress.winfsp", "جارٍ تنزيل WinFsp..." },
                { "dependencies.progress.winfsp.running", "جارٍ تشغيل مثبّت WinFsp..." },

                { "dependencies.rclone.exemissing", "لم يتم العثور على rclone.exe في الملف المضغوط الذي تم تنزيله." },
                { "dependencies.installfailed", "فشل التثبيت:\n{0}" },
                { "dependencies.installdone", "اكتمل التثبيت." },

                { "about.title", "حول" },
                { "about.program", "Rclone Mount Manager" },
                { "about.credits", "Matteo Trasi - ABC Corsi - 2026" },
                { "about.button.license", "قراءة الترخيص..." },

                { "license.title", "الترخيص" },
                { "license.notfound", "لم يتم العثور على LICENSE.txt بجانب البرنامج." },
                { "license.loaderror", "تعذّرت قراءة الترخيص:\n{0}" },
                { "license.button.rclone", "الموقع الرسمي لـ rclone" },
                { "license.button.winfsp", "الموقع الرسمي لـ WinFsp" },

                { "language.restart.title", "اللغة" },
                { "language.restart.message", "سيُعاد تشغيل البرنامج لتطبيق اللغة الجديدة." },

                { "mount.createfolder.title", "المجلد غير موجود" },
                { "mount.createfolder.message", "المجلد الذي يعلو نقطة التحميل غير موجود:\n{0}\n\nهل تريد إنشاءه؟" },
                { "mount.createfolder.create", "إنشاء" },
                { "mount.createfolder.ignore", "تجاهل" },
                { "mount.createfolder.failed", "تعذّر إنشاء المجلد:\n{0}" },
            };
        }
    }
}
