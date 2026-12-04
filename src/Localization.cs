using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace QuickIpSwitcher
{
    internal static class Localization
    {
        public const string English = "en";
        public const string SimplifiedChinese = "zh-CN";
        public const string TraditionalChinese = "zh-TW";
        public const string Hindi = "hi";
        public const string Spanish = "es";
        public const string Arabic = "ar";
        public const string Japanese = "ja";
        public const string Korean = "ko";
        public const string French = "fr";
        public const string German = "de";
        public const string Russian = "ru";

        private const string TextTagPrefix = "i18n:";
        private static readonly Dictionary<string, string[]> Translations =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        private static string currentLanguage = English;

        static Localization()
        {
            Add("main_window_title",
                "Quick IP Switcher",
                "Quick IP Switcher",
                "Quick IP Switcher",
                "Quick IP Switcher",
                "Quick IP Switcher",
                "Quick IP Switcher");
            Add("subtitle",
                "Windows IPv4 Network Settings Switcher · Portable",
                "Windows IPv4 网络设置切换器 · 绿色版",
                "Windows IPv4 網路設定切換器 · 免安裝版",
                "Windows IPv4 नेटवर्क सेटिंग स्विचर · पोर्टेबल",
                "Conmutador de configuración de red IPv4 · Portátil",
                "مبدّل إعدادات شبكة IPv4 في Windows · نسخة محمولة");
            Add("admin_mode",
                "Administrator mode",
                "管理员模式",
                "系統管理員模式",
                "व्यवस्थापक मोड",
                "Modo administrador",
                "وضع المسؤول");
            Add("menu_file", "File", "文件", "檔案", "फ़ाइल", "Archivo", "ملف");
            Add("menu_save", "Save configuration", "保存配置", "儲存設定", "कॉन्फ़िगरेशन सहेजें", "Guardar configuración", "حفظ التكوين");
            Add("menu_exit", "Exit", "退出", "結束", "बाहर निकलें", "Salir", "خروج");
            Add("menu_settings", "Settings", "设置", "設定", "सेटिंग्स", "Configuración", "الإعدادات");
            Add("menu_app_settings", "Application settings...", "应用程序设置...", "應用程式設定...", "एप्लिकेशन सेटिंग्स...", "Configuración de la aplicación...", "إعدادات التطبيق...");
            Add("menu_delete_current", "Delete current SET", "删除当前 SET", "刪除目前 SET", "वर्तमान SET हटाएँ", "Eliminar conjunto actual", "حذف المجموعة الحالية");
            Add("menu_rename_current", "Rename current SET...", "重命名当前 SET...", "重新命名目前 SET...", "वर्तमान SET का नाम बदलें...", "Cambiar nombre del conjunto...", "إعادة تسمية المجموعة الحالية...");
            Add("menu_language", "Language / 语言", "语言 / Language", "語言 / Language", "भाषा / Language", "Idioma / Language", "اللغة / Language");
            Add("menu_help", "Help", "帮助", "說明", "सहायता", "Ayuda", "تعليمات");
            Add("menu_about", "About Quick IP Switcher", "关于 Quick IP Switcher", "關於 Quick IP Switcher", "Quick IP Switcher के बारे में", "Acerca de Quick IP Switcher", "حول Quick IP Switcher");
            Add("about_body",
                "Quick IP Switcher {0} Portable\r\n\r\nA Windows IPv4 configuration tool for Windows 7 and later.\r\nSupports automatic/static IP, subnet mask, default gateway, and DNS.\r\n\r\nConfiguration file:\r\n{1}",
                "Quick IP Switcher {0} 绿色版\r\n\r\n适用于 Windows 7 及以上的 IPv4 网络配置工具。\r\n支持自动/静态 IP、子网掩码、默认网关和 DNS 切换。\r\n\r\n配置文件保存在程序目录：\r\n{1}",
                "Quick IP Switcher {0} 免安裝版\r\n\r\n適用於 Windows 7 以上的 IPv4 網路設定工具。\r\n支援自動/靜態 IP、子網路遮罩、預設閘道和 DNS 切換。\r\n\r\n設定檔保存在程式目錄：\r\n{1}",
                "Quick IP Switcher {0} पोर्टेबल\r\n\r\nWindows 7 और उससे नए संस्करणों के लिए IPv4 नेटवर्क कॉन्फ़िगरेशन टूल।\r\nस्वचालित/स्थिर IP, सबनेट मास्क, डिफ़ॉल्ट गेटवे और DNS स्विचिंग समर्थित है।\r\n\r\nकॉन्फ़िगरेशन फ़ाइल:\r\n{1}",
                "Quick IP Switcher {0} Portátil\r\n\r\nHerramienta de configuración IPv4 para Windows 7 y versiones posteriores.\r\nCompatible con IP automática/estática, máscara de subred, puerta de enlace y DNS.\r\n\r\nArchivo de configuración:\r\n{1}",
                "Quick IP Switcher {0} نسخة محمولة\r\n\r\nأداة إعداد IPv4 لنظام Windows 7 والإصدارات الأحدث.\r\nتدعم عنوان IP التلقائي/الثابت وقناع الشبكة الفرعية والبوابة الافتراضية وDNS.\r\n\r\nملف التكوين:\r\n{1}");
            Add("about_title", "About", "关于", "關於", "के बारे में", "Acerca de", "حول");

            Add("profiles", "Profiles", "配置文件", "設定檔", "प्रोफ़ाइल", "Perfiles", "ملفات التعريف");
            Add("sets_count", "{0} / 30 SETS", "{0} / 30 个配置", "{0} / 30 個設定", "{0} / 30 सेट", "{0} / 30 CONJUNTOS", "{0} / 30 مجموعة");
            Add("button_apply", "Apply", "应用", "套用", "लागू करें", "Aplicar", "تطبيق");
            Add("button_add", "Add New", "添加新配置", "新增設定", "नया जोड़ें", "Añadir", "إضافة جديد");
            Add("button_load", "Load Current", "读取当前", "讀取目前", "वर्तमान पढ़ें", "Cargar actual", "قراءة الحالي");
            Add("button_delete", "Delete", "删除配置", "刪除設定", "हटाएँ", "Eliminar", "حذف");
            Add("button_rename", "Rename", "重命名配置", "重新命名", "नाम बदलें", "Renombrar", "إعادة تسمية");
            Add("button_settings", "Settings", "设置", "設定", "सेटिंग्स", "Ajustes", "الإعدادات");
            Add("button_exit", "Exit", "退出", "結束", "बाहर निकलें", "Salir", "خروج");
            Add("button_refresh", "Refresh", "刷新", "重新整理", "रीफ़्रेश", "Actualizar", "تحديث");

            Add("network_adapter", "Network adapter", "网络适配器", "網路卡", "नेटवर्क अडैप्टर", "Adaptador de red", "محول الشبكة");
            Add("ipv4_group", "IPv4 Address", "IPv4 地址", "IPv4 位址", "IPv4 पता", "Dirección IPv4", "عنوان IPv4");
            Add("configure_ip", "Configure IP address", "配置 IP 地址", "設定 IP 位址", "IP पता कॉन्फ़िगर करें", "Configurar dirección IP", "تكوين عنوان IP");
            Add("automatic_ip", "Obtain an IP address automatically (DHCP)", "自动获取 IP 地址（DHCP）", "自動取得 IP 位址（DHCP）", "स्वचालित रूप से IP पता प्राप्त करें (DHCP)", "Obtener dirección IP automáticamente (DHCP)", "الحصول على عنوان IP تلقائيًا (DHCP)");
            Add("static_ip", "Use the following static IP address", "使用下面的静态 IP 地址", "使用下列靜態 IP 位址", "निम्न स्थिर IP पता उपयोग करें", "Usar la siguiente dirección IP estática", "استخدام عنوان IP الثابت التالي");
            Add("ip_address", "IP address", "IP 地址", "IP 位址", "IP पता", "Dirección IP", "عنوان IP");
            Add("subnet_mask", "Subnet mask", "子网掩码", "子網路遮罩", "सबनेट मास्क", "Máscara de subred", "قناع الشبكة الفرعية");
            Add("default_gateway", "Default gateway", "默认网关", "預設閘道", "डिफ़ॉल्ट गेटवे", "Puerta de enlace predeterminada", "البوابة الافتراضية");
            Add("ip_hint", "The gateway may be blank. Static configuration disables DHCP for this adapter.", "网关可以留空。静态配置会关闭该网卡的 DHCP。", "閘道可留空。靜態設定會關閉此網路卡的 DHCP。", "गेटवे खाली छोड़ा जा सकता है। स्थिर कॉन्फ़िगरेशन इस अडैप्टर का DHCP बंद कर देगा।", "La puerta de enlace puede quedar vacía. La configuración estática desactiva DHCP para este adaptador.", "يمكن ترك البوابة فارغة. يؤدي التكوين الثابت إلى تعطيل DHCP لهذا المحول.");
            Add("dns_group", "DNS Servers", "DNS 服务器", "DNS 伺服器", "DNS सर्वर", "Servidores DNS", "خوادم DNS");
            Add("configure_dns", "Configure DNS servers", "配置 DNS 服务器", "設定 DNS 伺服器", "DNS सर्वर कॉन्फ़िगर करें", "Configurar servidores DNS", "تكوين خوادم DNS");
            Add("automatic_dns", "Obtain DNS server addresses automatically", "自动获取 DNS 服务器地址", "自動取得 DNS 伺服器位址", "DNS सर्वर पते स्वचालित रूप से प्राप्त करें", "Obtener direcciones DNS automáticamente", "الحصول على عناوين خوادم DNS تلقائيًا");
            Add("static_dns", "Use the following DNS server addresses", "使用下面的 DNS 服务器地址", "使用下列 DNS 伺服器位址", "निम्न DNS सर्वर पते उपयोग करें", "Usar las siguientes direcciones DNS", "استخدام عناوين خوادم DNS التالية");
            Add("preferred_dns", "Preferred DNS", "首选 DNS", "慣用 DNS", "पसंदीदा DNS", "DNS preferido", "DNS المفضل");
            Add("alternate_dns", "Alternate DNS", "备用 DNS", "其他 DNS", "वैकल्पिक DNS", "DNS alternativo", "DNS البديل");
            Add("dns_hint", "Alternate DNS may be blank. Manual DNS uses a static server list.", "备用 DNS 可以留空。手动 DNS 会使用静态服务器列表。", "其他 DNS 可留空。手動 DNS 會使用靜態伺服器清單。", "वैकल्पिक DNS खाली छोड़ा जा सकता है। मैन्युअल DNS स्थिर सर्वर सूची उपयोग करता है।", "El DNS alternativo puede quedar vacío. El DNS manual usa una lista estática.", "يمكن ترك DNS البديل فارغًا. يستخدم DNS اليدوي قائمة خوادم ثابتة.");
            Add("proxy_group", "Proxy Server", "代理服务器", "Proxy 伺服器", "प्रॉक्सी सर्वर", "Servidor proxy", "خادم الوكيل");
            Add("configure_proxy", "Configure proxy server", "配置代理服务器", "設定 Proxy 伺服器", "प्रॉक्सी सर्वर कॉन्फ़िगर करें", "Configurar servidor proxy", "تكوين خادم الوكيل");
            Add("use_proxy", "Use a proxy server for your LAN", "为局域网使用代理服务器", "為區域網路使用 Proxy 伺服器", "LAN के लिए प्रॉक्सी सर्वर उपयोग करें", "Usar un servidor proxy para la LAN", "استخدام خادم وكيل للشبكة المحلية");
            Add("proxy_no_proxy", "Do not use a proxy server", "不使用代理服务器", "不使用 Proxy 伺服器", "प्रॉक्सी सर्वर का उपयोग न करें", "No usar un servidor proxy", "عدم استخدام خادم وكيل");
            Add("proxy_manual", "Use the following proxy server", "使用下面的代理服务器", "使用下列 Proxy 伺服器", "निम्न प्रॉक्सी सर्वर का उपयोग करें", "Usar el siguiente servidor proxy", "استخدام خادم الوكيل التالي");
            Add("proxy_address", "Address", "地址", "位址", "पता", "Dirección", "العنوان");
            Add("proxy_port", "Port", "端口", "連接埠", "पोर्ट", "Puerto", "المنفذ");
            Add("proxy_hint", "Enter a host name or IP address without http://. The proxy setting applies to the current Windows user.", "只填写主机名或 IP 地址，不要包含 http://。代理设置应用于当前 Windows 用户。", "只填寫主機名稱或 IP 位址，不要包含 http://。Proxy 設定會套用到目前 Windows 使用者。", "http:// के बिना होस्ट नाम या IP पता दर्ज करें। प्रॉक्सी सेटिंग वर्तमान Windows उपयोगकर्ता पर लागू होती है।", "Introduce un host o IP sin http://. La configuración se aplica al usuario actual de Windows.", "أدخل اسم مضيف أو عنوان IP دون http://. ينطبق إعداد الوكيل على مستخدم Windows الحالي.");
            Add("footer_note", "Changes are written to Windows only when you click Apply.", "修改只会在点击“应用”后写入 Windows 网络设置。", "變更只會在點擊「套用」後寫入 Windows 網路設定。", "परिवर्तन केवल तब Windows में लिखे जाएंगे जब आप लागू करें पर क्लिक करेंगे।", "Los cambios solo se aplican a Windows al pulsar Aplicar.", "لن تُكتب التغييرات في Windows إلا عند النقر على تطبيق.");

            Add("status_ready", "Ready", "就绪", "就緒", "तैयार", "Listo", "جاهز");
            Add("status_no_adapter", "No configurable IPv4 network adapter was found.", "未检测到可配置的 IPv4 网络适配器。", "找不到可設定的 IPv4 網路卡。", "कोई कॉन्फ़िगर योग्य IPv4 नेटवर्क अडैप्टर नहीं मिला।", "No se encontró ningún adaptador IPv4 configurable.", "لم يتم العثور على محول شبكة IPv4 قابل للتكوين.");
            Add("status_adapters_refreshed", "Network adapter list refreshed.", "网络适配器列表已刷新。", "網路卡清單已重新整理。", "नेटवर्क अडैप्टर सूची रीफ़्रेश हुई।", "Lista de adaptadores actualizada.", "تم تحديث قائمة محولات الشبكة.");
            Add("status_current_adapter", "Current adapter: {0}", "当前网络适配器：{0}", "目前網路卡：{0}", "वर्तमान अडैप्टर: {0}", "Adaptador actual: {0}", "المحول الحالي: {0}");
            Add("status_current_edit", "Editing: {0}", "当前编辑：{0}", "目前編輯：{0}", "संपादित: {0}", "Editando: {0}", "جارٍ تحرير: {0}");
            Add("status_saved", "Configuration saved to {0}", "配置已保存到 {0}", "設定已儲存至 {0}", "कॉन्फ़िगरेशन {0} में सहेजा गया", "Configuración guardada en {0}", "تم حفظ التكوين في {0}");
            Add("status_dirty", "Configuration changed. Click Apply to update Windows.", "配置已修改，点击“应用”写入 Windows。", "設定已變更，點擊「套用」寫入 Windows。", "कॉन्फ़िगरेशन बदला गया। Windows में लागू करने के लिए लागू करें पर क्लिक करें।", "Configuración modificada. Pulsa Aplicar para actualizar Windows.", "تم تغيير التكوين. انقر على تطبيق لتحديث Windows.");
            Add("status_settings_saved", "Settings saved.", "设置已保存。", "設定已儲存。", "सेटिंग्स सहेजी गईं।", "Ajustes guardados.", "تم حفظ الإعدادات.");
            Add("status_applying", "Applying network settings and waiting for verification...", "正在应用网络设置并等待系统回读...", "正在套用網路設定並等待系統讀取...", "नेटवर्क सेटिंग्स लागू हो रही हैं और सत्यापन प्रतीक्षित है...", "Aplicando la configuración y verificando...", "جارٍ تطبيق إعدادات الشبكة وانتظار التحقق...");
            Add("status_success", "Applied successfully: {0}", "应用成功：{0}", "套用成功：{0}", "सफलतापूर्वक लागू: {0}", "Aplicado correctamente: {0}", "تم التطبيق بنجاح: {0}");
            Add("status_failed", "Apply failed. See the error message.", "应用失败，请查看提示信息。", "套用失敗，請查看錯誤訊息。", "लागू करना विफल। त्रुटि संदेश देखें।", "Error al aplicar. Consulta el mensaje.", "فشل التطبيق. راجع رسالة الخطأ.");
            Add("status_added", "Added {0}.", "已添加 {0}。", "已新增 {0}。", "{0} जोड़ा गया।", "Se añadió {0}.", "تمت إضافة {0}.");
            Add("status_renamed", "Renamed to “{0}”.", "已重命名为 “{0}”。", "已重新命名為「{0}」。", "नाम बदलकर “{0}” किया गया।", "Renombrado a «{0}».", "تمت إعادة التسمية إلى «{0}».");
            Add("status_deleted", "Deleted “{0}”.", "已删除 “{0}”。", "已刪除「{0}」。", "“{0}” हटाया गया।", "Se eliminó «{0}».", "تم حذف «{0}».");
            Add("status_read_current", "Read current settings from “{0}”.", "已读取 “{0}” 的当前网络设置。", "已讀取「{0}」的目前網路設定。", "“{0}” से वर्तमान सेटिंग्स पढ़ी गईं।", "Configuración actual leída de «{0}».", "تمت قراءة الإعدادات الحالية من «{0}».");
            Add("status_language_changed", "Language changed to {0}.", "语言已切换为{0}。", "語言已切換為{0}。", "भाषा {0} में बदली गई।", "Idioma cambiado a {0}.", "تم تغيير اللغة إلى {0}.");

            Add("select_adapter_first", "Select a network adapter first.", "请先选择网络适配器。", "請先選擇網路卡。", "पहले नेटवर्क अडैप्टर चुनें।", "Selecciona primero un adaptador de red.", "حدد محول الشبكة أولاً.");
            Add("at_least_one_config", "Select at least one of Configure IP, Configure DNS, or Configure proxy.", "请至少勾选“配置 IP 地址”“配置 DNS 服务器”或“配置代理服务器”中的一项。", "請至少勾選「設定 IP 位址」「設定 DNS 伺服器」或「設定 Proxy 伺服器」其中一項。", "IP, DNS या प्रॉक्सी में से कम से कम एक कॉन्फ़िगर करें।", "Selecciona al menos Configurar IP, Configurar DNS o Configurar proxy.", "حدد تكوين IP أو DNS أو الوكيل على الأقل.");
            Add("invalid_ip", "Enter a valid static IP address, for example 192.168.1.101.", "请输入有效的静态 IP 地址，例如 192.168.1.101。", "請輸入有效的靜態 IP 位址，例如 192.168.1.101。", "मान्य स्थिर IP पता दर्ज करें, जैसे 192.168.1.101।", "Introduce una dirección IP estática válida, por ejemplo 192.168.1.101.", "أدخل عنوان IP ثابتًا صالحًا، مثل 192.168.1.101.");
            Add("invalid_mask", "Enter a valid subnet mask, for example 255.255.255.0.", "请输入有效的子网掩码，例如 255.255.255.0。", "請輸入有效的子網路遮罩，例如 255.255.255.0。", "मान्य सबनेट मास्क दर्ज करें, जैसे 255.255.255.0।", "Introduce una máscara de subred válida, por ejemplo 255.255.255.0.", "أدخل قناع شبكة فرعية صالحًا، مثل 255.255.255.0.");
            Add("invalid_gateway", "The default gateway is invalid. Leave it blank or enter a value such as 192.168.1.1.", "默认网关格式无效。可以留空，或输入例如 192.168.1.1。", "預設閘道格式無效。可留空或輸入例如 192.168.1.1。", "डिफ़ॉल्ट गेटवे अमान्य है। इसे खाली छोड़ें या 192.168.1.1 जैसा मान दर्ज करें।", "La puerta de enlace no es válida. Déjala vacía o introduce, por ejemplo, 192.168.1.1.", "البوابة الافتراضية غير صالحة. اتركها فارغة أو أدخل قيمة مثل 192.168.1.1.");
            Add("invalid_preferred_dns", "Enter a valid preferred DNS address, for example 8.8.8.8.", "请输入有效的首选 DNS，例如 8.8.8.8。", "請輸入有效的慣用 DNS，例如 8.8.8.8。", "मान्य पसंदीदा DNS दर्ज करें, जैसे 8.8.8.8।", "Introduce un DNS preferido válido, por ejemplo 8.8.8.8.", "أدخل عنوان DNS مفضلاً صالحًا، مثل 8.8.8.8.");
            Add("invalid_alternate_dns", "The alternate DNS address is invalid. Leave it blank or enter a value such as 8.8.4.4.", "备用 DNS 格式无效。可以留空，或输入例如 8.8.4.4。", "其他 DNS 格式無效。可留空或輸入例如 8.8.4.4。", "वैकल्पिक DNS अमान्य है। इसे खाली छोड़ें या 8.8.4.4 जैसा मान दर्ज करें।", "El DNS alternativo no es válido. Déjalo vacío o introduce, por ejemplo, 8.8.4.4.", "عنوان DNS البديل غير صالح. اتركه فارغًا أو أدخل قيمة مثل 8.8.4.4.");
            Add("duplicate_dns", "Preferred and alternate DNS must be different.", "首选 DNS 和备用 DNS 不应相同。", "慣用 DNS 和其他 DNS 不應相同。", "पसंदीदा और वैकल्पिक DNS अलग होने चाहिए।", "El DNS preferido y el alternativo deben ser distintos.", "يجب أن يكون DNS المفضل والبديل مختلفين.");
            Add("invalid_proxy_address", "Enter a proxy host name or IP address without http://.", "请输入代理服务器主机名或 IP 地址，不要包含 http://。", "請輸入 Proxy 主機名稱或 IP 位址，不要包含 http://。", "http:// के बिना प्रॉक्सी होस्ट नाम या IP पता दर्ज करें।", "Introduce un host o IP de proxy sin http://.", "أدخل اسم مضيف أو عنوان IP للوكيل دون http://.");
            Add("invalid_proxy_port", "Enter a proxy port from 1 to 65535.", "请输入 1 到 65535 之间的代理端口。", "請輸入 1 到 65535 之間的 Proxy 連接埠。", "1 से 65535 तक प्रॉक्सी पोर्ट दर्ज करें।", "Introduce un puerto proxy entre 1 y 65535.", "أدخل منفذ وكيل بين 1 و65535.");
            Add("check_config_title", "Check configuration", "请检查配置", "請檢查設定", "कॉन्फ़िगरेशन जाँचें", "Revisar configuración", "تحقق من التكوين");
            Add("read_current_title", "Read current settings", "读取当前设置", "讀取目前設定", "वर्तमान सेटिंग्स पढ़ें", "Leer configuración actual", "قراءة الإعدادات الحالية");
            Add("read_confirm", "Reading the current network settings will overwrite unsaved IP/DNS values in “{0}”.\r\n\r\nContinue?", "读取当前网络设置会覆盖 “{0}” 中尚未保存的 IP/DNS 内容。\r\n\r\n是否继续？", "讀取目前網路設定會覆寫「{0}」中尚未儲存的 IP/DNS 內容。\r\n\r\n是否繼續？", "वर्तमान नेटवर्क सेटिंग्स पढ़ने से “{0}” में असहेजे IP/DNS मान बदल जाएंगे।\r\n\r\nजारी रखें?", "Leer la configuración actual sobrescribirá los valores IP/DNS no guardados de «{0}».\r\n\r\n¿Continuar?", "ستؤدي قراءة إعدادات الشبكة الحالية إلى استبدال قيم IP/DNS غير المحفوظة في «{0}».\r\n\r\nهل تريد المتابعة؟");
            Add("read_failed_title", "Read failed", "读取失败", "讀取失敗", "पढ़ना विफल", "Error de lectura", "فشلت القراءة");
            Add("read_failed_message", "Unable to read the current network settings:\r\n\r\n{0}", "无法读取当前网络设置：\r\n\r\n{0}", "無法讀取目前網路設定：\r\n\r\n{0}", "वर्तमान नेटवर्क सेटिंग्स पढ़ी नहीं जा सकीं:\r\n\r\n{0}", "No se pudo leer la configuración actual:\r\n\r\n{0}", "تعذرت قراءة إعدادات الشبكة الحالية:\r\n\r\n{0}");
            Add("max_sets_title", "Cannot add more", "无法继续添加", "無法繼續新增", "और नहीं जोड़ा जा सकता", "No se puede añadir más", "تعذرت الإضافة");
            Add("max_sets_message", "A maximum of 30 SETs can be stored.", "最多只能保存 30 个 SET。", "最多只能儲存 30 個 SET。", "अधिकतम 30 SET सहेजे जा सकते हैं।", "Se pueden guardar como máximo 30 conjuntos.", "يمكن حفظ 30 مجموعة كحد أقصى.");
            Add("duplicate_name_title", "Duplicate name", "名称重复", "名稱重複", "नाम पहले से मौजूद", "Nombre duplicado", "اسم مكرر");
            Add("duplicate_name_message", "Another SET already uses that name. Choose a different name.", "已经有同名 SET，请使用其他名称。", "已有同名 SET，請使用其他名稱。", "उस नाम का SET पहले से मौजूद है। दूसरा नाम चुनें।", "Ya existe otro conjunto con ese nombre. Elige otro.", "توجد مجموعة أخرى بهذا الاسم. اختر اسمًا آخر.");
            Add("delete_set_title", "Delete SET", "删除 SET", "刪除 SET", "SET हटाएँ", "Eliminar conjunto", "حذف المجموعة");
            Add("delete_set_message", "Delete “{0}”? This removes only the saved profile and does not change the current network.", "确定要删除 “{0}” 吗？此操作只删除本地预设，不会修改当前网络。", "確定要刪除「{0}」嗎？這只會刪除本機設定，不會變更目前網路。", "“{0}” हटाएँ? यह केवल सहेजी गई प्रोफ़ाइल हटाएगा और वर्तमान नेटवर्क नहीं बदलेगा।", "¿Eliminar «{0}»? Solo se elimina el perfil guardado; la red actual no cambia.", "هل تريد حذف «{0}»؟ يحذف هذا ملف التعريف المحفوظ فقط ولا يغيّر الشبكة الحالية.");
            Add("one_set_required_title", "Cannot delete", "无法删除", "無法刪除", "हटाया नहीं जा सकता", "No se puede eliminar", "تعذر الحذف");
            Add("one_set_required_message", "At least one SET must remain.", "至少需要保留一个 SET。", "至少需要保留一個 SET。", "कम से कम एक SET रहना आवश्यक है।", "Debe quedar al menos un conjunto.", "يجب الاحتفاظ بمجموعة واحدة على الأقل.");
            Add("save_failed_title", "Save failed", "保存失败", "儲存失敗", "सहेजना विफल", "Error al guardar", "فشل الحفظ");
            Add("save_failed_message", "Unable to save configuration:\r\n\r\n{0}", "无法保存配置：\r\n\r\n{0}", "無法儲存設定：\r\n\r\n{0}", "कॉन्फ़िगरेशन सहेजा नहीं जा सका:\r\n\r\n{0}", "No se pudo guardar la configuración:\r\n\r\n{0}", "تعذر حفظ التكوين:\r\n\r\n{0}");
            Add("save_failed_exit", "{0}\r\n\r\nExit anyway?", "{0}\r\n\r\n仍要退出吗？", "{0}\r\n\r\n仍要結束嗎？", "{0}\r\n\r\nफिर भी बाहर निकलें?", "{0}\r\n\r\n¿Salir de todos modos?", "{0}\r\n\r\nهل تريد الخروج على أي حال؟");
            Add("apply_success_title", "Applied", "应用成功", "套用成功", "लागू हुआ", "Aplicado", "تم التطبيق");
            Add("apply_success_message", "Network settings were applied successfully.\r\n\r\nAdapter: {0}\r\nIP mode: {1}\r\nDNS mode: {2}\r\nProxy mode: {3}\r\n\r\n{4}", "网络设置已成功应用。\r\n\r\n网络适配器：{0}\r\nIP 模式：{1}\r\nDNS 模式：{2}\r\n代理模式：{3}\r\n\r\n{4}", "網路設定已成功套用。\r\n\r\n網路卡：{0}\r\nIP 模式：{1}\r\nDNS 模式：{2}\r\nProxy 模式：{3}\r\n\r\n{4}", "नेटवर्क सेटिंग्स सफलतापूर्वक लागू हुईं।\r\n\r\nअडैप्टर: {0}\r\nIP मोड: {1}\r\nDNS मोड: {2}\r\nप्रॉक्सी मोड: {3}\r\n\r\n{4}", "La configuración se aplicó correctamente.\r\n\r\nAdaptador: {0}\r\nModo IP: {1}\r\nModo DNS: {2}\r\nModo proxy: {3}\r\n\r\n{4}", "تم تطبيق إعدادات الشبكة بنجاح.\r\n\r\nالمحول: {0}\r\nوضع IP: {1}\r\nوضع DNS: {2}\r\nوضع الوكيل: {3}\r\n\r\n{4}");
            Add("apply_failed_title", "Apply failed", "应用失败", "套用失敗", "लागू करना विफल", "Error al aplicar", "فشل التطبيق");
            Add("apply_failed_message", "Network settings could not be applied.\r\n\r\n{0}", "网络设置未能成功应用。\r\n\r\n{0}", "網路設定未能成功套用。\r\n\r\n{0}", "नेटवर्क सेटिंग्स लागू नहीं हो सकीं।\r\n\r\n{0}", "No se pudo aplicar la configuración de red.\r\n\r\n{0}", "تعذر تطبيق إعدادات الشبكة.\r\n\r\n{0}");
            Add("apply_exception_message", "An error occurred while applying network settings:\r\n\r\n{0}", "应用网络设置时发生错误：\r\n\r\n{0}", "套用網路設定時發生錯誤：\r\n\r\n{0}", "नेटवर्क सेटिंग्स लागू करते समय त्रुटि हुई:\r\n\r\n{0}", "Se produjo un error al aplicar la configuración:\r\n\r\n{0}", "حدث خطأ أثناء تطبيق إعدادات الشبكة:\r\n\r\n{0}");
            Add("mode_automatic", "Automatic", "自动获取", "自動取得", "स्वचालित", "Automático", "تلقائي");
            Add("mode_static", "Static", "静态地址", "靜態位址", "स्थिर", "Estática", "ثابت");
            Add("mode_manual", "Manual", "手动设置", "手動設定", "मैन्युअल", "Manual", "يدوي");
            Add("mode_unchanged", "Unchanged", "不修改", "不變更", "अपरिवर्तित", "Sin cambios", "دون تغيير");
            Add("mode_enabled", "Enabled", "启用", "啟用", "सक्षम", "Habilitado", "ممكّن");
            Add("mode_disabled", "Disabled", "禁用", "停用", "अक्षम", "Deshabilitado", "معطّل");
            Add("exit_confirm_title", "Confirm exit", "确认退出", "確認結束", "बाहर निकलने की पुष्टि", "Confirmar salida", "تأكيد الخروج");
            Add("exit_confirm_message", "Exit Quick IP Switcher?", "是否退出 Quick IP Switcher？", "是否結束 Quick IP Switcher？", "Quick IP Switcher से बाहर निकलें?", "¿Salir de Quick IP Switcher?", "هل تريد الخروج من Quick IP Switcher؟");
            Add("tooltip_add", "Add a new network profile.", "添加一个新的网络配置 SET。", "新增一個網路設定 SET。", "नई नेटवर्क प्रोफ़ाइल जोड़ें।", "Añadir un nuevo perfil de red.", "إضافة ملف تعريف شبكة جديد.");
            Add("tooltip_max", "The maximum of 30 SETs has been reached.", "已达到最多 30 个 SET 的上限。", "已達到最多 30 個 SET 的上限。", "अधिकतम 30 SET की सीमा पूरी हो गई है।", "Se alcanzó el máximo de 30 conjuntos.", "تم بلوغ الحد الأقصى وهو 30 مجموعة.");
            Add("context_rename", "Rename...", "重命名...", "重新命名...", "नाम बदलें...", "Cambiar nombre...", "إعادة تسمية...");
            Add("context_delete", "Delete", "删除", "刪除", "हटाएँ", "Eliminar", "حذف");

            Add("settings_window_title", "Settings - Quick IP Switcher", "设置 - Quick IP Switcher", "設定 - Quick IP Switcher", "सेटिंग्स - Quick IP Switcher", "Configuración - Quick IP Switcher", "الإعدادات - Quick IP Switcher");
            Add("settings_title", "Application Settings", "应用程序设置", "應用程式設定", "एप्लिकेशन सेटिंग्स", "Configuración de la aplicación", "إعدادات التطبيق");
            Add("settings_description", "Choose how configuration switching, loading, and exiting behave.", "调整配置切换、读取和退出时的提示行为。", "調整設定切換、讀取和結束時的提示行為。", "कॉन्फ़िगरेशन बदलने, पढ़ने और बाहर निकलने का व्यवहार चुनें।", "Elige cómo se comportan el cambio, la carga y la salida.", "اختر سلوك تبديل التكوين وتحميله والخروج.");
            Add("prompt_group", "Prompts", "操作提示", "操作提示", "संकेत", "Avisos", "المطالبات");
            Add("option_hide_success", "Do not show a message after a successful Apply", "应用成功后不显示提示", "套用成功後不顯示提示", "सफलतापूर्वक लागू होने पर संदेश न दिखाएँ", "No mostrar mensaje tras aplicar correctamente", "عدم عرض رسالة بعد التطبيق بنجاح");
            Add("option_ask_load", "Ask before loading current network settings", "加载当前网络设置前询问", "讀取目前網路設定前詢問", "वर्तमान नेटवर्क सेटिंग्स पढ़ने से पहले पूछें", "Preguntar antes de cargar la configuración actual", "السؤال قبل تحميل إعدادات الشبكة الحالية");
            Add("option_ask_exit", "Ask before exiting the application", "退出程序前询问", "結束程式前詢問", "ऐप बंद करने से पहले पूछें", "Preguntar antes de salir", "السؤال قبل الخروج من التطبيق");
            Add("close_behavior_group", "Close button behavior", "关闭按钮行为", "關閉按鈕行為", "बंद बटन का व्यवहार", "Comportamiento del botón cerrar", "سلوك زر الإغلاق");
            Add("option_close_to_tray", "Minimize to the notification area when the close button is clicked", "点击右上角关闭按钮时最小化到通知区域", "按一下右上角關閉按鈕時最小化到通知區域", "बंद बटन क्लिक करने पर सूचना क्षेत्र में छोटा करें", "Minimizar al área de notificación al cerrar", "التصغير إلى منطقة الإشعارات عند النقر على زر الإغلاق");
            Add("option_exit_on_close", "Exit the application when the close button is clicked", "点击右上角关闭按钮时直接退出程序", "按一下右上角關閉按鈕時直接結束程式", "बंद बटन क्लिक करने पर ऐप बंद करें", "Salir de la aplicación al cerrar", "الخروج من التطبيق عند النقر على زر الإغلاق");
            Add("startup_group", "Start with Windows", "随 Windows 启动", "隨 Windows 啟動", "Windows के साथ शुरू करें", "Iniciar con Windows", "البدء مع Windows");
            Add("auto_start", "Start Quick IP Switcher at sign-in", "开机时自动启动 Quick IP Switcher", "登入時自動啟動 Quick IP Switcher", "साइन-इन पर Quick IP Switcher शुरू करें", "Iniciar Quick IP Switcher al entrar", "بدء Quick IP Switcher عند تسجيل الدخول");
            Add("startup_elevated", "Start with administrator privileges at sign-in", "使用管理员权限开机自启", "使用系統管理員權限開機自啟", "साइन-इन पर व्यवस्थापक अधिकारों के साथ शुरू करें", "Iniciar con privilegios de administrador al entrar", "البدء بامتيازات المسؤول عند تسجيل الدخول");
            Add("startup_note", "Windows may show a UAC administrator prompt at sign-in.", "登录 Windows 时可能显示 UAC 管理员权限确认窗口。", "登入 Windows 時可能顯示 UAC 系統管理員權限確認視窗。", "साइन-इन पर Windows UAC व्यवस्थापक संकेत दिखा सकता है।", "Windows puede mostrar un aviso UAC al iniciar sesión.", "قد يعرض Windows مطالبة UAC للمسؤول عند تسجيل الدخول.");
            Add("save", "Save", "保存", "儲存", "सहेजें", "Guardar", "حفظ");
            Add("cancel", "Cancel", "取消", "取消", "रद्द करें", "Cancelar", "إلغاء");
            Add("startup_save_failed", "Unable to save startup setting:\r\n\r\n{0}", "无法保存启动设置：\r\n\r\n{0}", "無法儲存啟動設定：\r\n\r\n{0}", "स्टार्टअप सेटिंग सहेजी नहीं जा सकी:\r\n\r\n{0}", "No se pudo guardar el inicio automático:\r\n\r\n{0}", "تعذر حفظ إعداد بدء التشغيل:\r\n\r\n{0}");
            Add("settings_failed_title", "Settings failed", "设置失败", "設定失敗", "सेटिंग्स विफल", "Error de configuración", "فشل الإعداد");
            Add("startup_task_failed", "Unable to create the administrator auto-start task.", "无法创建管理员权限开机自启任务。", "無法建立系統管理員權限開機自啟工作。", "व्यवस्थापक ऑटो-स्टार्ट कार्य नहीं बनाया जा सका।", "No se pudo crear la tarea de inicio como administrador.", "تعذر إنشاء مهمة بدء التشغيل بامتيازات المسؤول.");
            Add("startup_task_timeout", "The scheduled-task command timed out.", "计划任务命令执行超时。", "排程工作命令逾時。", "शेड्यूल्ड-टास्क कमांड का समय समाप्त हुआ।", "Se agotó el tiempo del comando de tarea programada.", "انتهت مهلة أمر المهمة المجدولة.");
            Add("tray_open", "Open Quick IP Switcher", "打开 Quick IP Switcher", "開啟 Quick IP Switcher", "Quick IP Switcher खोलें", "Abrir Quick IP Switcher", "فتح Quick IP Switcher");
            Add("tray_exit", "Exit Quick IP Switcher", "退出 Quick IP Switcher", "結束 Quick IP Switcher", "Quick IP Switcher बंद करें", "Salir de Quick IP Switcher", "الخروج من Quick IP Switcher");
            Add("rename_window_title", "Rename Profile", "重命名配置文件", "重新命名設定檔", "प्रोफ़ाइल का नाम बदलें", "Cambiar nombre del perfil", "إعادة تسمية ملف التعريف");
            Add("rename_title", "Rename SET", "重命名 SET", "重新命名 SET", "SET का नाम बदलें", "Cambiar nombre del conjunto", "إعادة تسمية المجموعة");
            Add("rename_prompt", "Enter a new profile name (maximum 24 characters)", "输入新的配置文件名称（最多 24 个字符）", "輸入新的設定檔名稱（最多 24 個字元）", "नया प्रोफ़ाइल नाम दर्ज करें (अधिकतम 24 अक्षर)", "Introduce un nombre de perfil nuevo (máximo 24 caracteres)", "أدخل اسم ملف تعريف جديدًا (24 حرفًا كحد أقصى)");
            Add("name_empty", "The name cannot be empty.", "名称不能为空。", "名稱不能為空。", "नाम खाली नहीं हो सकता।", "El nombre no puede estar vacío.", "لا يمكن أن يكون الاسم فارغًا.");

            Add("network_no_adapter", "No network adapter was selected.", "没有选择网络适配器。", "未選擇網路卡。", "कोई नेटवर्क अडैप्टर नहीं चुना गया।", "No se seleccionó ningún adaptador.", "لم يتم تحديد محول شبكة.");
            Add("network_no_profile", "There is no configuration to apply.", "没有可应用的网络配置。", "沒有可套用的網路設定。", "लागू करने के लिए कोई कॉन्फ़िगरेशन नहीं है।", "No hay configuración para aplicar.", "لا يوجد تكوين لتطبيقه.");
            Add("network_choose_one", "Select IP configuration or DNS configuration.", "请至少勾选 IP 配置或 DNS 配置。", "請至少勾選 IP 設定或 DNS 設定。", "IP या DNS कॉन्फ़िगरेशन में से एक चुनें।", "Selecciona configuración de IP o DNS.", "حدد تكوين IP أو تكوين DNS.");
            Add("network_quote_error", "The adapter name contains an unsupported quotation mark.", "网络适配器名称中包含不支持的引号字符。", "網路卡名稱包含不支援的引號字元。", "अडैप्टर नाम में असमर्थित उद्धरण चिह्न है।", "El nombre del adaptador contiene comillas no compatibles.", "يحتوي اسم المحول على علامة اقتباس غير مدعومة.");
            Add("network_ip_failed", "IP address configuration failed.", "IP 地址设置命令执行失败。", "IP 位址設定命令執行失敗。", "IP पता कॉन्फ़िगरेशन विफल हुआ।", "Error al configurar la dirección IP.", "فشل تكوين عنوان IP.");
            Add("network_dns_failed", "DNS configuration failed.", "DNS 设置命令执行失败。", "DNS 設定命令執行失敗。", "DNS कॉन्फ़िगरेशन विफल हुआ।", "Error al configurar DNS.", "فشل تكوين DNS.");
            Add("network_verified", "System verification passed.", "系统回读校验通过。", "系統讀取驗證通過。", "सिस्टम सत्यापन सफल हुआ।", "La verificación del sistema fue correcta.", "نجح التحقق من النظام.");
            Add("network_not_updated", "Windows has not returned the updated network configuration.", "系统尚未返回更新后的网络配置。", "系統尚未傳回更新後的網路設定。", "Windows ने अद्यतन नेटवर्क कॉन्फ़िगरेशन नहीं लौटाया है।", "Windows aún no ha devuelto la configuración actualizada.", "لم يُرجع Windows تكوين الشبكة المحدّث بعد.");
            Add("network_system_output", "\r\n\r\nSystem output:\r\n{0}", "\r\n\r\n系统返回：\r\n{0}", "\r\n\r\n系統傳回：\r\n{0}", "\r\n\r\nसिस्टम आउटपुट:\r\n{0}", "\r\n\r\nSalida del sistema:\r\n{0}", "\r\n\r\nمخرجات النظام:\r\n{0}");
            Add("network_adapter_missing", "The command ran, but the adapter could not be found again.", "命令已执行，但无法重新找到该网络适配器。", "命令已執行，但無法重新找到該網路卡。", "कमांड चला, लेकिन अडैप्टर फिर से नहीं मिला।", "El comando se ejecutó, pero no se encontró el adaptador.", "تم تنفيذ الأمر، ولكن تعذر العثور على المحول مرة أخرى.");
            Add("network_partial_readback", "The command ran. Windows did not return complete verification data; check again with ipconfig.", "命令已执行。系统未提供完整回读数据，请用 ipconfig 再次确认。", "命令已執行。系統未提供完整讀取資料，請用 ipconfig 再次確認。", "कमांड चला। Windows ने पूर्ण सत्यापन डेटा नहीं दिया; ipconfig से फिर जाँचें।", "El comando se ejecutó. Windows no devolvió datos completos; comprueba con ipconfig.", "تم تنفيذ الأمر. لم يُرجع Windows بيانات تحقق كاملة؛ تحقق باستخدام ipconfig.");
            Add("network_verify_failed", "System verification failed: {0}", "系统回读校验未通过：{0}", "系統讀取驗證未通過：{0}", "सिस्टम सत्यापन विफल: {0}", "La verificación del sistema falló: {0}", "فشل التحقق من النظام: {0}");
            Add("network_dhcp_pending", "Automatic IP mode has not taken effect.", "IP 自动获取模式尚未生效。", "IP 自動取得模式尚未生效。", "स्वचालित IP मोड अभी लागू नहीं हुआ।", "El modo IP automático aún no está activo.", "لم يتم تفعيل وضع IP التلقائي بعد.");
            Add("network_auto_dns_still_static", "Windows is still using a static DNS override. The automatic DNS setting was not applied.", "Windows 仍在用静态 DNS 覆盖设置，自动获取 DNS 尚未生效。", "Windows 仍在使用靜態 DNS 覆寫設定，自動取得 DNS 尚未生效。", "Windows अभी भी स्थिर DNS ओवरराइड उपयोग कर रहा है। स्वचालित DNS लागू नहीं हुआ।", "Windows sigue usando un DNS estático. El DNS automático no se aplicó.", "لا يزال Windows يستخدم تجاوز DNS ثابتًا. لم يتم تطبيق DNS التلقائي.");
            Add("network_static_ip_missing", "Windows has not reported static IP {0}.", "系统尚未回读到静态 IP 地址 {0}。", "系統尚未讀取到靜態 IP 位址 {0}。", "Windows ने स्थिर IP {0} नहीं दिखाया।", "Windows aún no informa de la IP estática {0}.", "لم يُبلغ Windows عن عنوان IP الثابت {0} بعد.");
            Add("network_mask_missing", "Windows has not reported subnet mask {0}.", "系统尚未回读到预期的子网掩码 {0}。", "系統尚未讀取到預期的子網路遮罩 {0}。", "Windows ने सबनेट मास्क {0} नहीं दिखाया।", "Windows aún no informa de la máscara {0}.", "لم يُبلغ Windows عن قناع الشبكة {0} بعد.");
            Add("network_gateway_missing", "Windows has not reported default gateway {0}.", "系统尚未回读到默认网关 {0}。", "系統尚未讀取到預設閘道 {0}。", "Windows ने डिफ़ॉल्ट गेटवे {0} नहीं दिखाया।", "Windows aún no informa de la puerta de enlace {0}.", "لم يُبلغ Windows عن البوابة الافتراضية {0} بعد.");
            Add("network_preferred_dns_missing", "Windows has not reported preferred DNS {0}.", "系统尚未回读到首选 DNS {0}。", "系統尚未讀取到慣用 DNS {0}。", "Windows ने पसंदीदा DNS {0} नहीं दिखाया।", "Windows aún no informa del DNS preferido {0}.", "لم يُبلغ Windows عن DNS المفضل {0} بعد.");
            Add("network_alternate_dns_missing", "Windows has not reported alternate DNS {0}.", "系统尚未回读到备用 DNS {0}。", "系統尚未讀取到其他 DNS {0}。", "Windows ने वैकल्पिक DNS {0} नहीं दिखाया।", "Windows aún no informa del DNS alternativo {0}.", "لم يُبلغ Windows عن DNS البديل {0} بعد.");
            Add("network_command_timeout", "The netsh command timed out.", "netsh 命令执行超时。", "netsh 命令執行逾時。", "netsh कमांड का समय समाप्त हुआ।", "Se agotó el tiempo del comando netsh.", "انتهت مهلة أمر netsh.");
            Add("network_return_code", "netsh returned error code {0}.", "netsh 返回错误代码 {0}。", "netsh 傳回錯誤碼 {0}。", "netsh ने त्रुटि कोड {0} लौटाया।", "netsh devolvió el código de error {0}.", "أرجع netsh رمز الخطأ {0}.");
            Add("network_command_failed", "{0} command failed.", "{0} 设置命令执行失败。", "{0} 設定命令執行失敗。", "{0} कमांड विफल हुआ।", "Error en el comando {0}.", "فشل أمر {0}.");
            Add("proxy_registry_failed", "Unable to open the current user's Internet proxy settings.", "无法打开当前用户的 Internet 代理设置。", "無法開啟目前使用者的 Internet Proxy 設定。", "वर्तमान उपयोगकर्ता की इंटरनेट प्रॉक्सी सेटिंग नहीं खोली जा सकी।", "No se pudo abrir la configuración de proxy del usuario actual.", "تعذر فتح إعدادات وكيل الإنترنت للمستخدم الحالي.");
            Add("proxy_verify_failed", "Windows did not confirm the requested proxy setting.", "Windows 未确认代理设置已生效。", "Windows 未確認 Proxy 設定已生效。", "Windows ने अनुरोधित प्रॉक्सी सेटिंग की पुष्टि नहीं की।", "Windows no confirmó la configuración de proxy solicitada.", "لم يؤكد Windows إعداد الوكيل المطلوب.");
            Add("proxy_apply_success", "Proxy setting applied.", "代理设置已应用。", "Proxy 設定已套用。", "प्रॉक्सी सेटिंग लागू हुई।", "Configuración de proxy aplicada.", "تم تطبيق إعداد الوكيل.");
            Add("proxy_apply_failed", "Unable to apply proxy settings:\r\n{0}", "无法应用代理设置：\r\n{0}", "無法套用 Proxy 設定：\r\n{0}", "प्रॉक्सी सेटिंग लागू नहीं हो सकी:\r\n{0}", "No se pudo aplicar la configuración de proxy:\r\n{0}", "تعذر تطبيق إعدادات الوكيل:\r\n{0}");
            Add("section_ip", "IP", "IP 地址", "IP 位址", "IP", "IP", "IP");
            Add("section_dns", "DNS", "DNS", "DNS", "DNS", "DNS", "DNS");
            Add("startup_registry_failed", "Unable to open the current user's startup registry key.", "无法打开当前用户的启动项注册表。", "無法開啟目前使用者的啟動登錄機碼。", "वर्तमान उपयोगकर्ता की स्टार्टअप रजिस्ट्री नहीं खोली जा सकी।", "No se pudo abrir el registro de inicio del usuario.", "تعذر فتح مفتاح التسجيل لبدء التشغيل للمستخدم الحالي.");

            Extend("main_window_title", "Quick IP Switcher", "Quick IP Switcher", "Quick IP Switcher", "Quick IP Switcher", "Quick IP Switcher");
            Extend("subtitle", "Windows IPv4 ネットワーク設定切り替えツール · ポータブル", "Windows IPv4 네트워크 설정 전환기 · 포터블", "Commutateur de configuration réseau IPv4 · Portable", "Windows IPv4-Netzwerkeinstellungen · Portabel", "Переключатель сетевых настроек IPv4 · Портативная версия");
            Extend("admin_mode", "管理者モード", "관리자 모드", "Mode administrateur", "Administratormodus", "Режим администратора");
            Extend("menu_file", "ファイル", "파일", "Fichier", "Datei", "Файл");
            Extend("menu_save", "設定を保存", "구성 저장", "Enregistrer la configuration", "Konfiguration speichern", "Сохранить настройки");
            Extend("menu_exit", "終了", "종료", "Quitter", "Beenden", "Выход");
            Extend("menu_settings", "設定", "설정", "Paramètres", "Einstellungen", "Настройки");
            Extend("menu_app_settings", "アプリ設定...", "애플리케이션 설정...", "Paramètres de l'application...", "Anwendungseinstellungen...", "Параметры приложения...");
            Extend("menu_delete_current", "現在のSETを削除", "현재 SET 삭제", "Supprimer le SET actuel", "Aktuelles SET löschen", "Удалить текущий SET");
            Extend("menu_rename_current", "現在のSET名を変更...", "현재 SET 이름 바꾸기...", "Renommer le SET actuel...", "Aktuelles SET umbenennen...", "Переименовать текущий SET...");
            Extend("menu_language", "言語 / Language", "언어 / Language", "Langue / Language", "Sprache / Language", "Язык / Language");
            Extend("menu_help", "ヘルプ", "도움말", "Aide", "Hilfe", "Справка");
            Extend("menu_about", "Quick IP Switcher について", "Quick IP Switcher 정보", "À propos de Quick IP Switcher", "Info über Quick IP Switcher", "О Quick IP Switcher");
            Extend("about_body", "Quick IP Switcher {0} ポータブル\r\n\r\nWindows 7 以降向けの IPv4 設定ツールです。\r\n自動/固定 IP、サブネットマスク、既定ゲートウェイ、DNS 切り替えに対応します。\r\n\r\n設定ファイル:\r\n{1}", "Quick IP Switcher {0} 포터블\r\n\r\nWindows 7 이상용 IPv4 구성 도구입니다.\r\n자동/고정 IP, 서브넷 마스크, 기본 게이트웨이 및 DNS 전환을 지원합니다.\r\n\r\n구성 파일:\r\n{1}", "Quick IP Switcher {0} portable\r\n\r\nOutil de configuration IPv4 pour Windows 7 et versions ultérieures.\r\nPrise en charge des IP automatiques/statiques, du masque de sous-réseau, de la passerelle et du DNS.\r\n\r\nFichier de configuration :\r\n{1}", "Quick IP Switcher {0} portabel\r\n\r\nIPv4-Konfigurationstool für Windows 7 und neuer.\r\nUnterstützt automatische/statische IP, Subnetzmaske, Standardgateway und DNS.\r\n\r\nKonfigurationsdatei:\r\n{1}", "Quick IP Switcher {0} портативная версия\r\n\r\nСредство настройки IPv4 для Windows 7 и новее.\r\nПоддерживает автоматический/статический IP, маску подсети, шлюз и DNS.\r\n\r\nФайл настроек:\r\n{1}");
            Extend("about_title", "情報", "정보", "À propos", "Info", "О программе");
            Extend("profiles", "プロファイル", "프로필", "Profils", "Profile", "Профили");
            Extend("sets_count", "{0} / 30 SET", "{0} / 30 SET", "{0} / 30 ENSEMBLES", "{0} / 30 SETS", "{0} / 30 НАБОРОВ");
            Extend("button_apply", "適用", "적용", "Appliquer", "Übernehmen", "Применить");
            Extend("button_add", "新規追加", "새로 추가", "Ajouter", "Hinzufügen", "Добавить");
            Extend("button_load", "現在値を読込", "현재 값 불러오기", "Charger l'actuel", "Aktuell laden", "Загрузить текущий");
            Extend("button_delete", "削除", "삭제", "Supprimer", "Löschen", "Удалить");
            Extend("button_rename", "名前変更", "이름 바꾸기", "Renommer", "Umbenennen", "Переименовать");
            Extend("button_settings", "設定", "설정", "Paramètres", "Einstellungen", "Настройки");
            Extend("button_exit", "終了", "종료", "Quitter", "Beenden", "Выход");
            Extend("button_refresh", "更新", "새로 고침", "Actualiser", "Aktualisieren", "Обновить");
            Extend("network_adapter", "ネットワークアダプター", "네트워크 어댑터", "Adaptateur réseau", "Netzwerkadapter", "Сетевой адаптер");
            Extend("ipv4_group", "IPv4 アドレス", "IPv4 주소", "Adresse IPv4", "IPv4-Adresse", "Адрес IPv4");
            Extend("configure_ip", "IP アドレスを設定", "IP 주소 구성", "Configurer l'adresse IP", "IP-Adresse konfigurieren", "Настроить IP-адрес");
            Extend("automatic_ip", "IP アドレスを自動的に取得 (DHCP)", "자동으로 IP 주소 받기 (DHCP)", "Obtenir automatiquement une adresse IP (DHCP)", "IP-Adresse automatisch beziehen (DHCP)", "Получать IP-адрес автоматически (DHCP)");
            Extend("static_ip", "次の固定 IP アドレスを使用", "다음 고정 IP 주소 사용", "Utiliser l'adresse IP statique suivante", "Folgende statische IP-Adresse verwenden", "Использовать следующий статический IP-адрес");
            Extend("ip_address", "IP アドレス", "IP 주소", "Adresse IP", "IP-Adresse", "IP-адрес");
            Extend("subnet_mask", "サブネットマスク", "서브넷 마스크", "Masque de sous-réseau", "Subnetzmaske", "Маска подсети");
            Extend("default_gateway", "既定ゲートウェイ", "기본 게이트웨이", "Passerelle par défaut", "Standardgateway", "Шлюз по умолчанию");
            Extend("ip_hint", "ゲートウェイは空欄でも構いません。固定設定ではこのアダプターの DHCP が無効になります。", "게이트웨이는 비워 둘 수 있습니다. 고정 구성은 이 어댑터의 DHCP를 끕니다.", "La passerelle peut rester vide. La configuration statique désactive DHCP pour cet adaptateur.", "Das Gateway kann leer bleiben. Die statische Konfiguration deaktiviert DHCP für diesen Adapter.", "Шлюз можно оставить пустым. Статическая настройка отключит DHCP для этого адаптера.");
            Extend("dns_group", "DNS サーバー", "DNS 서버", "Serveurs DNS", "DNS-Server", "DNS-серверы");
            Extend("configure_dns", "DNS サーバーを設定", "DNS 서버 구성", "Configurer les serveurs DNS", "DNS-Server konfigurieren", "Настроить DNS-серверы");
            Extend("automatic_dns", "DNS サーバーアドレスを自動的に取得", "DNS 서버 주소 자동으로 받기", "Obtenir automatiquement les adresses DNS", "DNS-Serveradressen automatisch beziehen", "Получать адреса DNS автоматически");
            Extend("static_dns", "次の DNS サーバーアドレスを使用", "다음 DNS 서버 주소 사용", "Utiliser les adresses DNS suivantes", "Folgende DNS-Serveradressen verwenden", "Использовать следующие адреса DNS");
            Extend("preferred_dns", "優先 DNS", "기본 DNS", "DNS préféré", "Bevorzugter DNS", "Основной DNS");
            Extend("alternate_dns", "代替 DNS", "대체 DNS", "DNS auxiliaire", "Alternativer DNS", "Дополнительный DNS");
            Extend("dns_hint", "代替 DNS は空欄でも構いません。手動 DNS では固定サーバー一覧を使用します。", "대체 DNS는 비워 둘 수 있습니다. 수동 DNS는 고정 서버 목록을 사용합니다.", "Le DNS auxiliaire peut rester vide. Le DNS manuel utilise une liste statique.", "Der alternative DNS kann leer bleiben. Manuelles DNS verwendet eine statische Serverliste.", "Дополнительный DNS можно оставить пустым. Ручной DNS использует статический список.");
            Extend("proxy_group", "プロキシ サーバー", "프록시 서버", "Serveur proxy", "Proxyserver", "Прокси-сервер");
            Extend("configure_proxy", "プロキシ サーバーを設定", "프록시 서버 구성", "Configurer le serveur proxy", "Proxyserver konfigurieren", "Настроить прокси-сервер");
            Extend("use_proxy", "LAN にプロキシ サーバーを使用", "LAN에 프록시 서버 사용", "Utiliser un serveur proxy pour le réseau local", "Proxyserver für LAN verwenden", "Использовать прокси-сервер для локальной сети");
            Extend("proxy_no_proxy", "プロキシ サーバーを使用しない", "프록시 서버 사용 안 함", "Ne pas utiliser de serveur proxy", "Keinen Proxyserver verwenden", "Не использовать прокси-сервер");
            Extend("proxy_manual", "次のプロキシ サーバーを使用する", "다음 프록시 서버 사용", "Utiliser le serveur proxy suivant", "Folgenden Proxyserver verwenden", "Использовать следующий прокси-сервер");
            Extend("proxy_address", "アドレス", "주소", "Adresse", "Adresse", "Адрес");
            Extend("proxy_port", "ポート", "포트", "Port", "Port", "Порт");
            Extend("proxy_hint", "http:// を含めず、ホスト名または IP アドレスを入力してください。プロキシ設定は現在の Windows ユーザーに適用されます。", "http:// 없이 호스트 이름 또는 IP 주소를 입력하세요. 프록시 설정은 현재 Windows 사용자에게 적용됩니다.", "Entrez un hôte ou une adresse IP sans http://. Le proxy s'applique à l'utilisateur Windows actuel.", "Hostname oder IP-Adresse ohne http:// eingeben. Die Proxy-Einstellung gilt für den aktuellen Windows-Benutzer.", "Введите имя узла или IP-адрес без http://. Прокси применяется к текущему пользователю Windows.");
            Extend("footer_note", "変更は「適用」をクリックしたときだけ Windows に書き込まれます。", "변경 사항은 적용을 클릭할 때만 Windows에 기록됩니다.", "Les modifications ne sont appliquées à Windows qu'en cliquant sur Appliquer.", "Änderungen werden erst beim Klicken auf Übernehmen auf Windows angewendet.", "Изменения применяются к Windows только после нажатия «Применить».");
            Extend("status_ready", "準備完了", "준비됨", "Prêt", "Bereit", "Готово");
            Extend("status_no_adapter", "設定可能な IPv4 ネットワークアダプターが見つかりません。", "구성 가능한 IPv4 네트워크 어댑터를 찾을 수 없습니다.", "Aucun adaptateur IPv4 configurable trouvé.", "Kein konfigurierbarer IPv4-Netzwerkadapter gefunden.", "Настраиваемый сетевой адаптер IPv4 не найден.");
            Extend("status_adapters_refreshed", "ネットワークアダプター一覧を更新しました。", "네트워크 어댑터 목록을 새로 고쳤습니다.", "Liste des adaptateurs actualisée.", "Netzwerkadapterliste aktualisiert.", "Список сетевых адаптеров обновлён.");
            Extend("status_current_adapter", "現在のアダプター: {0}", "현재 어댑터: {0}", "Adaptateur actuel : {0}", "Aktueller Adapter: {0}", "Текущий адаптер: {0}");
            Extend("status_current_edit", "編集中: {0}", "편집 중: {0}", "Modification : {0}", "Bearbeiten: {0}", "Редактирование: {0}");
            Extend("status_saved", "設定を保存しました: {0}", "구성을 저장했습니다: {0}", "Configuration enregistrée dans {0}", "Konfiguration gespeichert: {0}", "Настройки сохранены в {0}");
            Extend("status_dirty", "設定が変更されました。「適用」で Windows に反映してください。", "구성이 변경되었습니다. 적용을 눌러 Windows에 반영하세요.", "Configuration modifiée. Cliquez sur Appliquer.", "Konfiguration geändert. Zum Anwenden auf Übernehmen klicken.", "Настройки изменены. Нажмите «Применить».");
            Extend("status_settings_saved", "設定を保存しました。", "설정을 저장했습니다.", "Paramètres enregistrés.", "Einstellungen gespeichert.", "Параметры сохранены.");
            Extend("status_applying", "ネットワーク設定を適用し、確認しています...", "네트워크 설정을 적용하고 확인하는 중...", "Application et vérification des paramètres...", "Netzwerkeinstellungen werden angewendet und geprüft...", "Применение и проверка сетевых настроек...");
            Extend("status_success", "適用しました: {0}", "적용 성공: {0}", "Appliqué : {0}", "Erfolgreich angewendet: {0}", "Успешно применено: {0}");
            Extend("status_failed", "適用に失敗しました。エラーを確認してください。", "적용하지 못했습니다. 오류 메시지를 확인하세요.", "Échec de l'application. Consultez le message.", "Anwenden fehlgeschlagen. Fehlermeldung prüfen.", "Не удалось применить. См. сообщение.");
            Extend("status_added", "{0} を追加しました。", "{0}을(를) 추가했습니다.", "{0} ajouté.", "{0} hinzugefügt.", "Добавлен {0}.");
            Extend("status_renamed", "「{0}」に名前を変更しました。", "이름을 “{0}”(으)로 변경했습니다.", "Renommé en « {0} ».", "Umbenannt in „{0}“.", "Переименовано в «{0}».");
            Extend("status_deleted", "「{0}」を削除しました。", "“{0}”을(를) 삭제했습니다.", "« {0} » supprimé.", "„{0}“ gelöscht.", "«{0}» удалён.");
            Extend("status_read_current", "「{0}」の現在の設定を読み込みました。", "“{0}”의 현재 설정을 불러왔습니다.", "Paramètres actuels lus depuis « {0} ».", "Aktuelle Einstellungen von „{0}“ gelesen.", "Текущие настройки «{0}» загружены.");
            Extend("status_language_changed", "言語を{0}に変更しました。", "언어를 {0}(으)로 변경했습니다.", "Langue changée en {0}.", "Sprache auf {0} geändert.", "Язык изменён на {0}.");
            Extend("select_adapter_first", "先にネットワークアダプターを選択してください。", "먼저 네트워크 어댑터를 선택하세요.", "Sélectionnez d'abord un adaptateur réseau.", "Zuerst einen Netzwerkadapter auswählen.", "Сначала выберите сетевой адаптер.");
            Extend("at_least_one_config", "IP、DNS、プロキシのいずれかを設定してください。", "IP, DNS 또는 프록시 중 하나 이상을 구성하세요.", "Configurez au moins l'IP, le DNS ou le proxy.", "Mindestens IP, DNS oder Proxy konfigurieren.", "Настройте хотя бы IP, DNS или прокси.");
            Extend("invalid_ip", "有効な固定 IP アドレスを入力してください（例: 192.168.1.101）。", "올바른 고정 IP 주소를 입력하세요(예: 192.168.1.101).", "Saisissez une adresse IP statique valide, par exemple 192.168.1.101.", "Gültige statische IP-Adresse eingeben, z. B. 192.168.1.101.", "Введите допустимый статический IP, например 192.168.1.101.");
            Extend("invalid_mask", "有効なサブネットマスクを入力してください（例: 255.255.255.0）。", "올바른 서브넷 마스크를 입력하세요(예: 255.255.255.0).", "Saisissez un masque de sous-réseau valide, par exemple 255.255.255.0.", "Gültige Subnetzmaske eingeben, z. B. 255.255.255.0.", "Введите допустимую маску подсети, например 255.255.255.0.");
            Extend("invalid_gateway", "既定ゲートウェイが無効です。空欄または 192.168.1.1 などを入力してください。", "기본 게이트웨이가 올바르지 않습니다. 비워 두거나 192.168.1.1처럼 입력하세요.", "La passerelle n'est pas valide. Laissez vide ou saisissez 192.168.1.1.", "Das Gateway ist ungültig. Leer lassen oder z. B. 192.168.1.1 eingeben.", "Шлюз недопустим. Оставьте пустым или введите 192.168.1.1.");
            Extend("invalid_preferred_dns", "有効な優先 DNS を入力してください（例: 8.8.8.8）。", "올바른 기본 DNS를 입력하세요(예: 8.8.8.8).", "Saisissez un DNS préféré valide, par exemple 8.8.8.8.", "Gültigen bevorzugten DNS eingeben, z. B. 8.8.8.8.", "Введите допустимый основной DNS, например 8.8.8.8.");
            Extend("invalid_alternate_dns", "代替 DNS が無効です。空欄または 8.8.4.4 などを入力してください。", "대체 DNS가 올바르지 않습니다. 비워 두거나 8.8.4.4처럼 입력하세요.", "Le DNS auxiliaire n'est pas valide. Laissez vide ou saisissez 8.8.4.4.", "Der alternative DNS ist ungültig. Leer lassen oder z. B. 8.8.4.4 eingeben.", "Дополнительный DNS недопустим. Оставьте пустым или введите 8.8.4.4.");
            Extend("duplicate_dns", "優先 DNS と代替 DNS は別のアドレスにしてください。", "기본 및 대체 DNS는 서로 달라야 합니다.", "Les DNS préféré et auxiliaire doivent être différents.", "Bevorzugter und alternativer DNS müssen sich unterscheiden.", "Основной и дополнительный DNS должны различаться.");
            Extend("invalid_proxy_address", "http:// を除いたプロキシ ホスト名または IP アドレスを入力してください。", "http:// 없이 프록시 호스트 이름 또는 IP 주소를 입력하세요.", "Entrez un hôte ou une IP proxy sans http://.", "Proxy-Hostname oder IP-Adresse ohne http:// eingeben.", "Введите имя прокси-узла или IP-адрес без http://.");
            Extend("invalid_proxy_port", "1～65535 のプロキシ ポートを入力してください。", "1~65535 사이의 프록시 포트를 입력하세요.", "Entrez un port proxy entre 1 et 65535.", "Proxy-Port zwischen 1 und 65535 eingeben.", "Введите порт прокси от 1 до 65535.");
            Extend("check_config_title", "設定を確認", "구성 확인", "Vérifier la configuration", "Konfiguration prüfen", "Проверка настроек");
            Extend("read_current_title", "現在の設定を読み込む", "현재 설정 불러오기", "Lire les paramètres actuels", "Aktuelle Einstellungen lesen", "Загрузить текущие настройки");
            Extend("read_confirm", "現在のネットワーク設定を読み込むと、「{0}」の未保存の IP/DNS 値が上書きされます。\r\n\r\n続行しますか？", "현재 네트워크 설정을 읽으면 “{0}”의 저장되지 않은 IP/DNS 값이 덮어써집니다.\r\n\r\n계속하시겠습니까?", "La lecture des paramètres actuels remplacera les valeurs IP/DNS non enregistrées de « {0} ».\r\n\r\nContinuer ?", "Beim Lesen werden nicht gespeicherte IP-/DNS-Werte von „{0}“ überschrieben.\r\n\r\nFortfahren?", "Текущие настройки заменят несохранённые значения IP/DNS в «{0}».\r\n\r\nПродолжить?");
            Extend("read_failed_title", "読み込み失敗", "불러오기 실패", "Échec de lecture", "Lesen fehlgeschlagen", "Ошибка загрузки");
            Extend("read_failed_message", "現在のネットワーク設定を読み込めません:\r\n\r\n{0}", "현재 네트워크 설정을 불러올 수 없습니다:\r\n\r\n{0}", "Impossible de lire les paramètres réseau :\r\n\r\n{0}", "Netzwerkeinstellungen konnten nicht gelesen werden:\r\n\r\n{0}", "Не удалось загрузить сетевые настройки:\r\n\r\n{0}");
            Extend("max_sets_title", "追加できません", "더 추가할 수 없음", "Ajout impossible", "Kein weiteres Hinzufügen", "Нельзя добавить");
            Extend("max_sets_message", "保存できる SET は最大 30 個です。", "저장할 수 있는 SET는 최대 30개입니다.", "30 ensembles maximum peuvent être enregistrés.", "Es können höchstens 30 SETs gespeichert werden.", "Можно сохранить не более 30 наборов.");
            Extend("duplicate_name_title", "名前が重複", "이름 중복", "Nom en double", "Doppelter Name", "Повторяющееся имя");
            Extend("duplicate_name_message", "同じ名前の SET が既にあります。別の名前を使用してください。", "같은 이름의 SET가 이미 있습니다. 다른 이름을 사용하세요.", "Un autre SET porte déjà ce nom. Choisissez un autre nom.", "Ein anderes SET verwendet diesen Namen bereits.", "Другой SET уже использует это имя.");
            Extend("delete_set_title", "SET を削除", "SET 삭제", "Supprimer le SET", "SET löschen", "Удалить SET");
            Extend("delete_set_message", "「{0}」を削除しますか？保存済みプロファイルだけが削除され、現在のネットワークは変更されません。", "“{0}”을(를) 삭제하시겠습니까? 저장된 프로필만 삭제되며 현재 네트워크는 변경되지 않습니다.", "Supprimer « {0} » ? Seul le profil enregistré est supprimé ; le réseau actuel n'est pas modifié.", "„{0}“ löschen? Nur das gespeicherte Profil wird entfernt; das aktuelle Netzwerk bleibt unverändert.", "Удалить «{0}»? Будет удалён только сохранённый профиль, текущая сеть не изменится.");
            Extend("one_set_required_title", "削除できません", "삭제할 수 없음", "Suppression impossible", "Löschen nicht möglich", "Нельзя удалить");
            Extend("one_set_required_message", "少なくとも 1 つの SET を残す必要があります。", "SET를 하나 이상 유지해야 합니다.", "Au moins un SET doit être conservé.", "Mindestens ein SET muss erhalten bleiben.", "Нужно оставить хотя бы один SET.");
            Extend("save_failed_title", "保存失敗", "저장 실패", "Échec d'enregistrement", "Speichern fehlgeschlagen", "Ошибка сохранения");
            Extend("save_failed_message", "設定を保存できません:\r\n\r\n{0}", "구성을 저장할 수 없습니다:\r\n\r\n{0}", "Impossible d'enregistrer la configuration :\r\n\r\n{0}", "Konfiguration konnte nicht gespeichert werden:\r\n\r\n{0}", "Не удалось сохранить настройки:\r\n\r\n{0}");
            Extend("save_failed_exit", "{0}\r\n\r\n終了しますか？", "{0}\r\n\r\n그래도 종료하시겠습니까?", "{0}\r\n\r\nQuitter quand même ?", "{0}\r\n\r\nTrotzdem beenden?", "{0}\r\n\r\nВсё равно выйти?");
            Extend("apply_success_title", "適用完了", "적용됨", "Appliqué", "Angewendet", "Применено");
            Extend("apply_success_message", "ネットワーク設定を適用しました。\r\n\r\nアダプター: {0}\r\nIP モード: {1}\r\nDNS モード: {2}\r\nプロキシ モード: {3}\r\n\r\n{4}", "네트워크 설정을 적용했습니다.\r\n\r\n어댑터: {0}\r\nIP 모드: {1}\r\nDNS 모드: {2}\r\n프록시 모드: {3}\r\n\r\n{4}", "Paramètres réseau appliqués.\r\n\r\nAdaptateur : {0}\r\nMode IP : {1}\r\nMode DNS : {2}\r\nMode proxy : {3}\r\n\r\n{4}", "Netzwerkeinstellungen wurden angewendet.\r\n\r\nAdapter: {0}\r\nIP-Modus: {1}\r\nDNS-Modus: {2}\r\nProxy-Modus: {3}\r\n\r\n{4}", "Сетевые настройки применены.\r\n\r\nАдаптер: {0}\r\nРежим IP: {1}\r\nРежим DNS: {2}\r\nРежим прокси: {3}\r\n\r\n{4}");
            Extend("apply_failed_title", "適用失敗", "적용 실패", "Échec de l'application", "Anwenden fehlgeschlagen", "Ошибка применения");
            Extend("apply_failed_message", "ネットワーク設定を適用できませんでした。\r\n\r\n{0}", "네트워크 설정을 적용할 수 없습니다.\r\n\r\n{0}", "Impossible d'appliquer les paramètres réseau.\r\n\r\n{0}", "Netzwerkeinstellungen konnten nicht angewendet werden.\r\n\r\n{0}", "Не удалось применить сетевые настройки.\r\n\r\n{0}");
            Extend("apply_exception_message", "ネットワーク設定の適用中にエラーが発生しました:\r\n\r\n{0}", "네트워크 설정을 적용하는 중 오류가 발생했습니다:\r\n\r\n{0}", "Erreur lors de l'application des paramètres :\r\n\r\n{0}", "Fehler beim Anwenden der Netzwerkeinstellungen:\r\n\r\n{0}", "Ошибка при применении сетевых настроек:\r\n\r\n{0}");
            Extend("mode_automatic", "自動", "자동", "Automatique", "Automatisch", "Автоматически");
            Extend("mode_static", "固定", "고정", "Statique", "Statisch", "Статический");
            Extend("mode_manual", "手動", "수동", "Manuel", "Manuell", "Вручную");
            Extend("mode_unchanged", "変更なし", "변경 안 함", "Inchangé", "Unverändert", "Без изменений");
            Extend("mode_enabled", "有効", "사용", "Activé", "Aktiviert", "Включено");
            Extend("mode_disabled", "無効", "사용 안 함", "Désactivé", "Deaktiviert", "Отключено");
            Extend("exit_confirm_title", "終了の確認", "종료 확인", "Confirmer la sortie", "Beenden bestätigen", "Подтверждение выхода");
            Extend("exit_confirm_message", "Quick IP Switcher を終了しますか？", "Quick IP Switcher를 종료하시겠습니까?", "Quitter Quick IP Switcher ?", "Quick IP Switcher beenden?", "Выйти из Quick IP Switcher?");
            Extend("tooltip_add", "新しいネットワークプロファイルを追加します。", "새 네트워크 프로필을 추가합니다.", "Ajouter un profil réseau.", "Neues Netzwerkprofil hinzufügen.", "Добавить новый сетевой профиль.");
            Extend("tooltip_max", "SET の上限 30 個に達しました。", "SET 최대 30개에 도달했습니다.", "La limite de 30 ensembles est atteinte.", "Das Maximum von 30 SETs ist erreicht.", "Достигнут предел 30 наборов.");
            Extend("context_rename", "名前変更...", "이름 바꾸기...", "Renommer...", "Umbenennen...", "Переименовать...");
            Extend("context_delete", "削除", "삭제", "Supprimer", "Löschen", "Удалить");
            Extend("tray_open", "Quick IP Switcher を開く", "Quick IP Switcher 열기", "Ouvrir Quick IP Switcher", "Quick IP Switcher öffnen", "Открыть Quick IP Switcher");
            Extend("tray_exit", "Quick IP Switcher を終了", "Quick IP Switcher 종료", "Quitter Quick IP Switcher", "Quick IP Switcher beenden", "Выйти из Quick IP Switcher");
            Extend("settings_window_title", "設定 - Quick IP Switcher", "설정 - Quick IP Switcher", "Paramètres - Quick IP Switcher", "Einstellungen - Quick IP Switcher", "Настройки - Quick IP Switcher");
            Extend("settings_title", "アプリケーション設定", "애플리케이션 설정", "Paramètres de l'application", "Anwendungseinstellungen", "Параметры приложения");
            Extend("settings_description", "設定の切り替え、読み込み、終了時の動作を選択します。", "구성 전환, 불러오기 및 종료 동작을 선택합니다.", "Choisissez le comportement de changement, lecture et sortie.", "Verhalten beim Wechseln, Laden und Beenden wählen.", "Выберите поведение при переключении, загрузке и выходе.");
            Extend("prompt_group", "確認", "알림", "Invites", "Abfragen", "Запросы");
            Extend("option_hide_success", "正常に適用した後にメッセージを表示しない", "성공적으로 적용한 후 메시지 표시 안 함", "Ne pas afficher de message après une application réussie", "Nach erfolgreichem Anwenden keine Meldung anzeigen", "Не показывать сообщение после успешного применения");
            Extend("option_ask_load", "現在のネットワーク設定を読み込む前に確認", "현재 네트워크 설정을 불러오기 전에 확인", "Demander avant de charger les paramètres actuels", "Vor dem Laden aktueller Netzwerkeinstellungen fragen", "Спрашивать перед загрузкой текущих настроек");
            Extend("option_ask_exit", "アプリ終了前に確認", "앱 종료 전에 확인", "Demander avant de quitter", "Vor dem Beenden fragen", "Спрашивать перед выходом");
            Extend("close_behavior_group", "閉じるボタンの動作", "닫기 버튼 동작", "Comportement du bouton Fermer", "Verhalten der Schließen-Schaltfläche", "Поведение кнопки закрытия");
            Extend("option_close_to_tray", "閉じるボタンを押したら通知領域に最小化", "닫기 버튼을 누르면 알림 영역으로 최소화", "Réduire dans la zone de notification lors de la fermeture", "Beim Schließen in den Infobereich minimieren", "Сворачивать в область уведомлений при закрытии");
            Extend("option_exit_on_close", "閉じるボタンを押したらアプリを終了", "닫기 버튼을 누르면 앱 종료", "Quitter l'application lors de la fermeture", "Beim Schließen die Anwendung beenden", "Завершать приложение при закрытии");
            Extend("startup_group", "Windows と共に起動", "Windows 시작 시 실행", "Démarrer avec Windows", "Mit Windows starten", "Запускать вместе с Windows");
            Extend("auto_start", "サインイン時に Quick IP Switcher を起動", "로그인 시 Quick IP Switcher 시작", "Démarrer Quick IP Switcher à l'ouverture de session", "Quick IP Switcher bei Anmeldung starten", "Запускать Quick IP Switcher при входе");
            Extend("startup_elevated", "サインイン時に管理者権限で起動", "로그인 시 관리자 권한으로 시작", "Démarrer avec les privilèges administrateur à l'ouverture de session", "Bei der Anmeldung mit Administratorrechten starten", "Запускать при входе с правами администратора");
            Extend("startup_note", "サインイン時に Windows の UAC 管理者確認が表示される場合があります。", "로그인 시 Windows UAC 관리자 확인이 표시될 수 있습니다.", "Windows peut afficher une demande UAC à l'ouverture de session.", "Windows kann bei der Anmeldung eine UAC-Abfrage anzeigen.", "Windows может запросить подтверждение UAC при входе.");
            Extend("save", "保存", "저장", "Enregistrer", "Speichern", "Сохранить");
            Extend("cancel", "キャンセル", "취소", "Annuler", "Abbrechen", "Отмена");
            Extend("startup_save_failed", "スタートアップ設定を保存できません:\r\n\r\n{0}", "시작 설정을 저장할 수 없습니다:\r\n\r\n{0}", "Impossible d'enregistrer le démarrage automatique :\r\n\r\n{0}", "Starteinstellung konnte nicht gespeichert werden:\r\n\r\n{0}", "Не удалось сохранить параметр автозапуска:\r\n\r\n{0}");
            Extend("settings_failed_title", "設定エラー", "설정 실패", "Échec des paramètres", "Einstellungsfehler", "Ошибка настроек");
            Extend("startup_task_failed", "管理者権限の自動起動タスクを作成できません。", "관리자 권한 자동 시작 작업을 만들 수 없습니다.", "Impossible de créer la tâche de démarrage administrateur.", "Die Administrator-Autostartaufgabe konnte nicht erstellt werden.", "Не удалось создать задачу автозапуска с правами администратора.");
            Extend("startup_task_timeout", "タスク スケジューラのコマンドがタイムアウトしました。", "작업 스케줄러 명령 시간이 초과되었습니다.", "Délai dépassé pour la commande du Planificateur de tâches.", "Zeitüberschreitung beim Aufgabenplanungsbefehl.", "Истекло время ожидания команды планировщика заданий.");
            Extend("rename_window_title", "プロファイル名の変更", "프로필 이름 바꾸기", "Renommer le profil", "Profil umbenennen", "Переименование профиля");
            Extend("rename_title", "SET 名を変更", "SET 이름 바꾸기", "Renommer le SET", "SET umbenennen", "Переименовать SET");
            Extend("rename_prompt", "新しいプロファイル名を入力してください（最大 24 文字）", "새 프로필 이름을 입력하세요(최대 24자).", "Saisissez un nouveau nom de profil (24 caractères maximum)", "Neuen Profilnamen eingeben (maximal 24 Zeichen)", "Введите новое имя профиля (не более 24 символов)");
            Extend("name_empty", "名前を空にすることはできません。", "이름은 비워 둘 수 없습니다.", "Le nom ne peut pas être vide.", "Der Name darf nicht leer sein.", "Имя не может быть пустым.");
            Extend("network_no_adapter", "ネットワークアダプターが選択されていません。", "네트워크 어댑터가 선택되지 않았습니다.", "Aucun adaptateur réseau sélectionné.", "Kein Netzwerkadapter ausgewählt.", "Сетевой адаптер не выбран.");
            Extend("network_no_profile", "適用する設定がありません。", "적용할 구성이 없습니다.", "Aucune configuration à appliquer.", "Keine Konfiguration zum Anwenden.", "Нет настроек для применения.");
            Extend("network_choose_one", "IP 設定または DNS 設定を選択してください。", "IP 또는 DNS 구성을 선택하세요.", "Sélectionnez la configuration IP ou DNS.", "IP- oder DNS-Konfiguration auswählen.", "Выберите настройку IP или DNS.");
            Extend("network_quote_error", "アダプター名に未対応の引用符文字が含まれています。", "어댑터 이름에 지원되지 않는 따옴표가 있습니다.", "Le nom de l'adaptateur contient un guillemet non pris en charge.", "Der Adaptername enthält ein nicht unterstütztes Anführungszeichen.", "Имя адаптера содержит недопустимую кавычку.");
            Extend("network_ip_failed", "IP アドレスの設定に失敗しました。", "IP 주소 구성에 실패했습니다.", "Échec de la configuration IP.", "IP-Adresskonfiguration fehlgeschlagen.", "Не удалось настроить IP-адрес.");
            Extend("network_dns_failed", "DNS の設定に失敗しました。", "DNS 구성에 실패했습니다.", "Échec de la configuration DNS.", "DNS-Konfiguration fehlgeschlagen.", "Не удалось настроить DNS.");
            Extend("network_verified", "システム検証に成功しました。", "시스템 확인을 통과했습니다.", "Vérification système réussie.", "Systemprüfung erfolgreich.", "Проверка системы пройдена.");
            Extend("network_system_output", "\r\n\r\nシステム出力:\r\n{0}", "\r\n\r\n시스템 출력:\r\n{0}", "\r\n\r\nSortie système :\r\n{0}", "\r\n\r\nSystemausgabe:\r\n{0}", "\r\n\r\nВывод системы:\r\n{0}");
            Extend("network_adapter_missing", "コマンドは実行されましたが、アダプターを再検出できません。", "명령을 실행했지만 어댑터를 다시 찾을 수 없습니다.", "La commande a été exécutée, mais l'adaptateur est introuvable.", "Der Befehl wurde ausgeführt, der Adapter ist jedoch nicht mehr auffindbar.", "Команда выполнена, но адаптер не найден повторно.");
            Extend("network_partial_readback", "コマンドは実行されましたが、完全な検証データが返されませんでした。ipconfig で確認してください。", "명령을 실행했지만 전체 확인 데이터가 반환되지 않았습니다. ipconfig로 확인하세요.", "La commande a été exécutée sans données de vérification complètes. Vérifiez avec ipconfig.", "Der Befehl wurde ohne vollständige Prüfdaten ausgeführt. Mit ipconfig prüfen.", "Команда выполнена без полных данных проверки. Проверьте через ipconfig.");
            Extend("network_verify_failed", "システム検証に失敗しました: {0}", "시스템 확인 실패: {0}", "Échec de la vérification système : {0}", "Systemprüfung fehlgeschlagen: {0}", "Проверка системы не пройдена: {0}");
            Extend("network_dhcp_pending", "IP 自動取得モードがまだ有効になっていません。", "자동 IP 모드가 아직 적용되지 않았습니다.", "Le mode IP automatique n'est pas encore actif.", "Der automatische IP-Modus ist noch nicht aktiv.", "Автоматический режим IP ещё не применён.");
            Extend("network_auto_dns_still_static", "Windows は静的 DNS 上書きをまだ使用しています。自動 DNS は適用されていません。", "Windows에서 고정 DNS 재정의가 계속 사용 중입니다. 자동 DNS가 적용되지 않았습니다.", "Windows utilise encore un DNS statique. Le DNS automatique n'a pas été appliqué.", "Windows verwendet noch einen statischen DNS. Automatisches DNS wurde nicht angewendet.", "Windows всё ещё использует статический DNS. Автоматический DNS не применён.");
            Extend("network_static_ip_missing", "Windows から固定 IP {0} が返されていません。", "Windows에서 고정 IP {0}이(가) 보고되지 않았습니다.", "Windows ne signale pas l'IP statique {0}.", "Windows meldet die statische IP {0} nicht.", "Windows не сообщает статический IP {0}.");
            Extend("network_mask_missing", "Windows からサブネットマスク {0} が返されていません。", "Windows에서 서브넷 마스크 {0}이(가) 보고되지 않았습니다.", "Windows ne signale pas le masque {0}.", "Windows meldet die Subnetzmaske {0} nicht.", "Windows не сообщает маску подсети {0}.");
            Extend("network_gateway_missing", "Windows から既定ゲートウェイ {0} が返されていません。", "Windows에서 기본 게이트웨이 {0}이(가) 보고되지 않았습니다.", "Windows ne signale pas la passerelle {0}.", "Windows meldet das Gateway {0} nicht.", "Windows не сообщает шлюз {0}.");
            Extend("network_preferred_dns_missing", "Windows から優先 DNS {0} が返されていません。", "Windows에서 기본 DNS {0}이(가) 보고되지 않았습니다.", "Windows ne signale pas le DNS préféré {0}.", "Windows meldet den bevorzugten DNS {0} nicht.", "Windows не сообщает основной DNS {0}.");
            Extend("network_alternate_dns_missing", "Windows から代替 DNS {0} が返されていません。", "Windows에서 대체 DNS {0}이(가) 보고되지 않았습니다.", "Windows ne signale pas le DNS auxiliaire {0}.", "Windows meldet den alternativen DNS {0} nicht.", "Windows не сообщает дополнительный DNS {0}.");
            Extend("network_command_timeout", "netsh コマンドがタイムアウトしました。", "netsh 명령 시간이 초과되었습니다.", "Délai dépassé pour la commande netsh.", "Zeitüberschreitung beim netsh-Befehl.", "Истекло время ожидания netsh.");
            Extend("network_return_code", "netsh がエラー コード {0} を返しました。", "netsh에서 오류 코드 {0}을(를) 반환했습니다.", "netsh a retourné le code d'erreur {0}.", "netsh gab Fehlercode {0} zurück.", "netsh вернул код ошибки {0}.");
            Extend("network_command_failed", "{0} コマンドに失敗しました。", "{0} 명령이 실패했습니다.", "Échec de la commande {0}.", "Befehl {0} fehlgeschlagen.", "Ошибка команды {0}.");
            Extend("proxy_registry_failed", "現在のユーザーのインターネット プロキシ設定を開けません。", "현재 사용자의 인터넷 프록시 설정을 열 수 없습니다.", "Impossible d'ouvrir les paramètres proxy Internet de l'utilisateur.", "Die Internet-Proxy-Einstellungen des Benutzers können nicht geöffnet werden.", "Не удалось открыть параметры интернет-прокси пользователя.");
            Extend("proxy_verify_failed", "Windows は要求されたプロキシ設定を確認できませんでした。", "Windows에서 요청한 프록시 설정을 확인하지 못했습니다.", "Windows n'a pas confirmé le paramètre proxy demandé.", "Windows hat die angeforderte Proxy-Einstellung nicht bestätigt.", "Windows не подтвердил требуемую настройку прокси.");
            Extend("proxy_apply_success", "プロキシ設定を適用しました。", "프록시 설정을 적용했습니다.", "Paramètre proxy appliqué.", "Proxy-Einstellung angewendet.", "Настройка прокси применена.");
            Extend("proxy_apply_failed", "プロキシ設定を適用できません:\r\n{0}", "프록시 설정을 적용할 수 없습니다:\r\n{0}", "Impossible d'appliquer le proxy :\r\n{0}", "Proxy-Einstellungen konnten nicht angewendet werden:\r\n{0}", "Не удалось применить настройки прокси:\r\n{0}");
            Extend("network_not_updated", "Windows から更新後のネットワーク設定が返されていません。", "Windows에서 업데이트된 네트워크 구성을 반환하지 않았습니다.", "Windows n'a pas renvoyé la configuration mise à jour.", "Windows hat die aktualisierte Netzwerkkonfiguration nicht zurückgegeben.", "Windows не вернул обновлённые сетевые настройки.");
            Extend("section_ip", "IP", "IP", "IP", "IP", "IP");
            Extend("section_dns", "DNS", "DNS", "DNS", "DNS", "DNS");
            Extend("startup_registry_failed", "現在のユーザーのスタートアップ レジストリ キーを開けません。", "현재 사용자의 시작 레지스트리 키를 열 수 없습니다.", "Impossible d'ouvrir la clé de démarrage de l'utilisateur.", "Der Startregistrierungsschlüssel des Benutzers kann nicht geöffnet werden.", "Не удалось открыть ключ автозапуска пользователя.");
        }

        public static string CurrentLanguage
        {
            get { return currentLanguage; }
        }

        public static bool IsRightToLeft
        {
            get { return string.Equals(currentLanguage, Arabic, StringComparison.OrdinalIgnoreCase); }
        }

        public static string NormalizeLanguage(string language)
        {
            if (string.Equals(language, SimplifiedChinese, StringComparison.OrdinalIgnoreCase))
            {
                return SimplifiedChinese;
            }
            if (string.Equals(language, TraditionalChinese, StringComparison.OrdinalIgnoreCase))
            {
                return TraditionalChinese;
            }
            if (string.Equals(language, Hindi, StringComparison.OrdinalIgnoreCase))
            {
                return Hindi;
            }
            if (string.Equals(language, Spanish, StringComparison.OrdinalIgnoreCase))
            {
                return Spanish;
            }
            if (string.Equals(language, Arabic, StringComparison.OrdinalIgnoreCase))
            {
                return Arabic;
            }
            if (string.Equals(language, Japanese, StringComparison.OrdinalIgnoreCase))
            {
                return Japanese;
            }
            if (string.Equals(language, Korean, StringComparison.OrdinalIgnoreCase))
            {
                return Korean;
            }
            if (string.Equals(language, French, StringComparison.OrdinalIgnoreCase))
            {
                return French;
            }
            if (string.Equals(language, German, StringComparison.OrdinalIgnoreCase))
            {
                return German;
            }
            if (string.Equals(language, Russian, StringComparison.OrdinalIgnoreCase))
            {
                return Russian;
            }
            return English;
        }

        public static void SetLanguage(string language)
        {
            currentLanguage = NormalizeLanguage(language);
        }

        public static string T(string key)
        {
            string[] values;
            if (!Translations.TryGetValue(key, out values))
            {
                return key;
            }

            int index;
            if (currentLanguage == SimplifiedChinese)
            {
                index = 1;
            }
            else if (currentLanguage == TraditionalChinese)
            {
                index = 2;
            }
            else if (currentLanguage == Hindi)
            {
                index = 3;
            }
            else if (currentLanguage == Spanish)
            {
                index = 4;
            }
            else if (currentLanguage == Arabic)
            {
                index = 5;
            }
            else if (currentLanguage == Japanese)
            {
                index = 6;
            }
            else if (currentLanguage == Korean)
            {
                index = 7;
            }
            else if (currentLanguage == French)
            {
                index = 8;
            }
            else if (currentLanguage == German)
            {
                index = 9;
            }
            else if (currentLanguage == Russian)
            {
                index = 10;
            }
            else
            {
                index = 0;
            }
            string text = values[index] ?? string.Empty;
            if (RequiresFieldColon(key))
            {
                return text.TrimEnd().EndsWith(":", StringComparison.Ordinal)
                    ? text
                    : text + ":";
            }
            return text;
        }

        private static bool RequiresFieldColon(string key)
        {
            return string.Equals(key, "ip_address", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(key, "subnet_mask", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(key, "default_gateway", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(key, "preferred_dns", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(key, "alternate_dns", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(key, "proxy_address", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(key, "proxy_port", StringComparison.OrdinalIgnoreCase);
        }

        public static string F(string key, params object[] values)
        {
            return string.Format(T(key), values);
        }

        public static TControl Bind<TControl>(TControl control, string key)
            where TControl : Control
        {
            control.Tag = TextTagPrefix + key;
            control.Text = Localization.T(key);
            return control;
        }

        public static ToolStripItem BindItem(ToolStripItem item, string key)
        {
            item.Tag = TextTagPrefix + key;
            item.Text = T(key);
            return item;
        }

        public static void Apply(Control root)
        {
            ApplyControl(root);
        }

        public static Font CreateFont(Font source)
        {
            string family = "Segoe UI";
            if (currentLanguage == SimplifiedChinese ||
                currentLanguage == TraditionalChinese)
            {
                family = currentLanguage == TraditionalChinese
                    ? "Microsoft JhengHei UI"
                    : "Microsoft YaHei UI";
            }
            else if (currentLanguage == Hindi)
            {
                family = "Nirmala UI";
            }
            else if (currentLanguage == Arabic)
            {
                family = "Tahoma";
            }
            else if (currentLanguage == Japanese)
            {
                family = "Meiryo UI";
            }
            else if (currentLanguage == Korean)
            {
                family = "Malgun Gothic";
            }

            string[] fallbacks = currentLanguage == TraditionalChinese
                ? new string[] { family, "Microsoft JhengHei", "Microsoft YaHei UI", "Segoe UI" }
                : currentLanguage == SimplifiedChinese
                    ? new string[] { family, "Microsoft YaHei", "Segoe UI" }
                    : currentLanguage == Hindi
                        ? new string[] { "Mangal", "Nirmala UI", family, "Arial Unicode MS" }
                        : currentLanguage == Arabic
                            ? new string[] { "Tahoma", "Arial", "Segoe UI" }
                            : currentLanguage == Japanese
                                ? new string[] { "Meiryo UI", "Meiryo", "Yu Gothic UI", "Microsoft YaHei UI", "Arial" }
                                : currentLanguage == Korean
                                    ? new string[] { "Malgun Gothic", "Gulim", "Arial" }
                            : new string[] { family, "Tahoma", "Arial" };

            for (int i = 0; i < fallbacks.Length; i++)
            {
                if (!IsFontInstalled(fallbacks[i]))
                {
                    continue;
                }

                try
                {
                    Font font = new Font(fallbacks[i], source.Size, source.Style);
                    if (font.Name.Length > 0)
                    {
                        return font;
                    }
                }
                catch
                {
                }
            }
            return source;
        }

        private static bool IsFontInstalled(string family)
        {
            try
            {
                using (InstalledFontCollection fonts = new InstalledFontCollection())
                {
                    for (int i = 0; i < fonts.Families.Length; i++)
                    {
                        if (string.Equals(
                            fonts.Families[i].Name,
                            family,
                            StringComparison.CurrentCultureIgnoreCase))
                        {
                            return true;
                        }
                    }
                }
            }
            catch
            {
            }
            return false;
        }

        private static void ApplyControl(Control control)
        {
            string key = GetTextKey(control.Tag);
            if (!string.IsNullOrEmpty(key))
            {
                control.Text = T(key);
                control.Font = CreateFont(control.Font);
                if (control is Label ||
                    control is Button ||
                    control is CheckBox ||
                    control is RadioButton)
                {
                    control.RightToLeft = IsRightToLeft
                        ? RightToLeft.Yes
                        : RightToLeft.No;
                }
            }

            ToolStrip toolStrip = control as ToolStrip;
            if (toolStrip != null)
            {
                ApplyItems(toolStrip.Items);
            }

            for (int i = 0; i < control.Controls.Count; i++)
            {
                ApplyControl(control.Controls[i]);
            }
        }

        private static void ApplyItems(ToolStripItemCollection items)
        {
            for (int i = 0; i < items.Count; i++)
            {
                ToolStripItem item = items[i];
                string key = GetTextKey(item.Tag);
                if (!string.IsNullOrEmpty(key))
                {
                    item.Text = T(key);
                }
                if (item is ToolStripMenuItem)
                {
                    ApplyItems(((ToolStripMenuItem)item).DropDownItems);
                }
            }
        }

        private static string GetTextKey(object tag)
        {
            string text = tag as string;
            if (text == null || !text.StartsWith(TextTagPrefix, StringComparison.Ordinal))
            {
                return string.Empty;
            }
            return text.Substring(TextTagPrefix.Length);
        }

        private static void Add(
            string key,
            string english,
            string simplifiedChinese,
            string traditionalChinese,
            string hindi,
            string spanish,
            string arabic)
        {
            Translations.Add(key, new string[]
            {
                english,
                simplifiedChinese,
                traditionalChinese,
                hindi,
                spanish,
                arabic,
                english,
                english,
                english,
                english,
                english
            });
        }

        private static void Extend(
            string key,
            string japanese,
            string korean,
            string french,
            string german,
            string russian)
        {
            string[] values;
            if (!Translations.TryGetValue(key, out values))
            {
                return;
            }

            values[6] = japanese;
            values[7] = korean;
            values[8] = french;
            values[9] = german;
            values[10] = russian;
        }
    }
}
