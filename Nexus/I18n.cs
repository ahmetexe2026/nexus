using System;
using System.Collections.Generic;

namespace Nexus;

internal static class I18n
{
	public static string Lang = "tr";

	private static Dictionary<string, string> map;

	private static string[] keysByLen;

	private static readonly Dictionary<string, string> cache = new Dictionary<string, string>();

	private static string cacheLang = "";

	private static readonly object lk = new object();

	private static readonly string[] P = new string[]
	{
		"Kontrol Paneli", "Dashboard", "Fan & Soğutma", "Fans & Cooling", "GPU & Overclock", "GPU & Overclock", "Klavye Işığı", "Keyboard Light", "Optimizasyon", "Optimization",
		"Başlangıç", "Startup", "Ayarlar", "Settings", "PERFORMANS MERKEZİ", "PERFORMANCE CENTER", "NEXUS Performans Merkezi", "NEXUS Performance Center", "Başlangıç Uygulamaları", "Startup Apps",
		"Bir mod seç: Windows güç planı + HP BIOS termal modu + GPU gücü birlikte ayarlanır.", "Pick a mode: Windows power plan + HP BIOS thermal mode + GPU power are set together.", "CANLI DURUM", "LIVE STATUS", "Telemetri oyun açıkken durur — FPS'e dokunmaz", "Telemetry pauses while gaming — no FPS impact", "AKTİF MOD", "ACTIVE MODE", "Yönetici yetkisi aktif", "Administrator rights active",
		"HP BIOS bağlı", "HP BIOS connected", "OMEN tuşu: aç / gizle  ·  kapatınca tepside çalışır", "OMEN key: show / hide  ·  keeps running in tray when closed", "DURUM", "STATUS", "Hazır", "Ready", "Oyun yok", "No game",
		"Oyunda: ", "In game: ", "Oyun algılama: ", "Game detection: ", "Fan: ", "Fan: ", "  ·  Oyun alg.: ", "  ·  Game det.: ", "açık", "on",
		"kapalı", "off", "Sessiz", "Quiet", "Dengeli", "Balanced", "Performans", "Performance", "Maksimum", "Maximum",
		"PİL · SERİN · SESSİZ", "BATTERY · COOL · QUIET", "GÜNLÜK KULLANIM", "EVERYDAY USE", "OYUN · İÇERİK", "GAMING · CREATING", "ADAPTÖR TAKILI OLMALI", "CHARGER REQUIRED", "Turbo kapalı, CPU en fazla 15 W, GPU temel güçte. Pil ömrü, serinlik, düşük fan sesi.", "Turbo off, CPU capped at 15 W, GPU at base power. Battery life, cool, quiet.",
		"CPU en fazla 20 W, akıllı boost + Dynamic Boost. Tarayıcı, ofis, video, hafif oyun.", "CPU capped at 20 W, smart boost + Dynamic Boost. Browser, office, video, light games.", "CPU en fazla 30 W, HP performans termal modu, GPU tam güç (cTGP + Dynamic Boost).", "CPU capped at 30 W, HP performance thermal mode, full GPU power (cTGP + Dynamic Boost).", "CPU 15 W · Boost kapalı · GPU temel", "CPU 15 W · Boost off · GPU base", "CPU 20 W · EPP 50 · DB açık", "CPU 20 W · EPP 50 · DB on", "CPU 30 W · BIOS perf · GPU maks", "CPU 30 W · BIOS perf · GPU max",
		", CPU sınırı yok (PawnIO)", ", no CPU cap (PawnIO)", "Her şey tavanda: GPU tam güç, CPU uyanık, fanlar MAX (ayarlanabilir).", "Everything maxed: full GPU power, CPU awake, fans MAX (configurable).", "Boost kapalı · GPU temel", "Boost off · GPU base", "Boost · EPP 40 · DB açık", "Boost · EPP 40 · DB on", "BIOS perf · GPU maks · EPP 15", "BIOS perf · GPU max · EPP 15",
		"EPP 0 · Min %100 · Fan MAX", "EPP 0 · Min 100% · Fan MAX", "AKTİF", "ACTIVE", "UYGULANIYOR", "APPLYING", " modu uygulanıyor…", " mode applying…", " modu uygulandı", " mode applied",
		"Windows varsayılanı", "Windows default", "  ·  BIOS ", "  ·  BIOS ", "performans", "performance", "varsayılan", "default", ", GPU ", ", GPU ",
		"maksimum", "maximum", "temel", "base", "  ·  Uyarı: pilde çalışıyorsun", "  ·  Warning: running on battery", "Hata: ", "Error: ", "Performans modu uygulandı  ·  BIOS performans, GPU maksimum", "Performance mode applied  ·  BIOS performance, GPU maximum",
		"Turbo kapalı, en fazla 3,4 GHz. CPU 20 W (pilde 2,5 GHz, 12 W), GPU temel güç, 60 W/72°C.", "Turbo off, up to 3.4 GHz. CPU 20 W (2.5 GHz, 12 W on battery), GPU base power, 60 W/72°C.", "3,4 GHz · 20 W · GPU 60 W/72°C", "3.4 GHz · 20 W · GPU 60 W/72°C", "Turbo kapalı, 3,0–3,8 GHz. CPU HP gücünde (pilde 15 W), 80°C. GPU 80 W/75°C.", "Turbo off, 3.0–3.8 GHz. CPU at HP power (15 W on battery), 80°C. GPU 80 W/75°C.", "3,8 GHz · 80°C · GPU 80 W/75°C", "3.8 GHz · 80°C · GPU 80 W/75°C", "Turbo açık, BIOS performans. CPU 45 W/80°C, GPU tam güç (cTGP + Dynamic Boost).", "Turbo on, BIOS performance. CPU 45 W/80°C, full GPU power (cTGP + Dynamic Boost).",
		"Turbo · 45 W/80°C · GPU tam/83°C", "Turbo · 45 W/80°C · GPU full/83°C", "Tüm çekirdekler tam hıza kilitli, CPU watt sınırı yok (100°C), GPU en yüksek saatte, fanlar MAX.", "All cores locked to full speed, no CPU watt limit (100°C), GPU at its highest clock, fans MAX.", "Tam hız · 100°C · watt sınırı yok", "Full speed · 100°C · no watt limit", ", CPU watt sınırı yok · maks ", ", CPU no watt limit · max ", "watt sınırı yok", "no watt limit",
		", GPU maks ", ", GPU max ", "GPU maks ", "GPU max ", "sınır: ", "limit: ", " · sınır ", " · limit ", "CPU KULLANIM", "CPU USAGE",
		"CPU FREKANS", "CPU CLOCK", "BELLEK", "MEMORY", "FANLAR", "FANS", "GPU KULLANIM", "GPU USAGE", "GPU SICAKLIK", "GPU TEMP",
		"GPU GÜÇ", "GPU POWER", "GPU SAAT", "GPU CLOCK", " iş parçacığı", " threads", "taban ", "base ", "en hızlı çekirdek · ort. ", "fastest core · avg ",
		"Uykuda", "Asleep", "pil tasarrufu", "battery saver", "NVML yok", "no NVML", "BIOS yok", "no BIOS", "normal", "normal",
		"ılık", "warm", "SICAK", "HOT", "sıcak", "hot", "bellek ", "memory ", "Adaptör  ·  %", "Charger  ·  %",
		"Pilde  ·  %", "Battery  ·  %", "AKILLI MOD (AI)", "SMART MODE (AI)", "Kapalı — modu sen seçiyorsun", "Off — you pick the mode", "Akıllı Mod (AI)", "Smart Mode (AI)", "İzleniyor… (birkaç saniye içinde karar verir)", "Watching… (decides within a few seconds)",
		"İzleniyor: ", "Watching: ", " (bu panel)", " (this panel)", "Akıllı Mod açık: mod ve fanlar otomatik yönetilecek", "Smart Mode on: mode and fans are managed automatically", "Akıllı Mod kapalı", "Smart Mode off", "Oyun: ", "Game: ",
		" (tam ekran)", " (fullscreen)", " → Maksimum", " → Maximum", " → Performans", " → Performance", "Pilde oyun: ", "Game on battery: ", "Pilde yoğun iş → Dengeli", "Heavy work on battery → Balanced",
		"Pilde → Sessiz (pil tasarrufu)", "On battery → Quiet (battery saver)", " → Sessiz (pil koruma)", " → Quiet (battery protection)", "Pil %", "Battery %", "Öğrenilen: ", "Learned: ", "Yoğun iş (CPU %", "Heavy work (CPU %",
		"Boşta → Dengeli", "Idle → Balanced", "  ·  ısı koruması: fanlar MAX", "  ·  heat protection: fans MAX", "GPU maks. güç", "GPU max power", "GPU Dynamic Boost", "GPU Dynamic Boost", "GPU temel güç", "GPU base power",
		"AI öğrendi: ", "AI learned: ", " (bu uygulamaya dönünce otomatik)", " (applied automatically when you return to it)", "AI yönetiyor · ", "AI managing · ", "Ön plandaki uygulamayı, tam ekranı, CPU/GPU yükünü, sıcaklığı ve pili izler; modu ve fanları kendisi seçer. Elle seçtiğin modu uygulamaya göre öğrenir.", "Watches the foreground app, fullscreen, CPU/GPU load, temperature and battery; picks the mode and fans itself. Learns the mode you pick per app.", "HP BIOS üzerinden doğrudan fan kontrolü. Ayarlar 60 sn'de bir tazelenir (BIOS 120 sn'de geri alır).", "Direct fan control through the HP BIOS. Refreshed every 60 s (the BIOS reverts after 120 s).",
		"CPU FANI", "CPU FAN", "GPU FANI", "GPU FAN", "FAN MODU", "FAN MODE", "maks ~", "max ~", "HP BIOS fan kontrolü hazır", "HP BIOS fan control ready",
		"HP BIOS erişimi yok", "No HP BIOS access", "BIOS kontrol ediliyor…", "Checking BIOS…", "HP BIOS fan kontrolü kullanılamıyor", "HP BIOS fan control unavailable", "Otomatik", "Auto", "otomatik", "auto",
		"Manuel", "Manual", "manuel", "manual", "Akıllı Eğri", "Smart Curve", "eğri", "curve", "BIOS eğrisi · fanlar durmaz", "BIOS curve · fans never stop",
		"uykuda (pil tasarrufu)", "asleep (battery saver)", "GPU uykuda", "GPU asleep", "Fanlar HP BIOS'un kendi eğrisiyle çalışır. HP'nin eğrisi düşük sıcaklıkta fanları tamamen durduruyor; NEXUS bunu engeller: fanlar durursa en düşük kademede (~1800 / 2100 rpm) döndürür, 65°C üstünde kontrolü tekrar BIOS'a bırakır.\n\n", "Fans follow the HP BIOS curve. HP's curve stops the fans completely at low temperature; NEXUS prevents this: if the fans stop it spins them at the lowest step (~1800 / 2100 rpm) and hands control back to the BIOS above 65°C.\n\n", "Fanlar BIOS otomatik kontrolünde (durma engelli)", "Fans on BIOS auto control (stop prevented)", "Tüm fanlar tam hız ~5500 rpm", "All fans full speed ~5500 rpm",
		"CPU / GPU fanını sabit hıza al", "Lock CPU / GPU fan speed", "Sıcaklığa göre senin eğrin", "Your curve by temperature", "MANUEL HIZ", "MANUAL SPEED", "CPU fanı", "CPU fan", "GPU fanı", "GPU fan",
		"İkisini eşitle", "Match both", "Fanlar HP BIOS'un kendi eğrisiyle çalışır (fabrika davranışı).\n\n", "Fans run on the HP BIOS curve (factory behaviour).\n\n", "İpucu: Performans/Maksimum modda BIOS zaten daha agresif soğutur. Oyunda sıcaklık 85°C üstüne çıkıyorsa ", "Tip: in Performance/Maximum the BIOS already cools more aggressively. If games go above 85°C, use ", "\"Akıllı Eğri\" veya \"Maksimum\" kullan; GPU daha uzun süre yüksek boost'ta kalır = daha stabil FPS.", "\"Smart Curve\" or \"Maximum\"; the GPU holds high boost longer = steadier FPS.", "Tüm fanlar tam hızda (yaklaşık 5500 rpm). En serin ve en gürültülü ayar.\n\n", "All fans at full speed (about 5500 rpm). Coolest and loudest setting.\n\n",
		"Uzun oyun oturumlarında GPU/CPU'nun ısıdan dolayı hız düşürmesini (throttling) en aza indirir.\n", "Minimises GPU/CPU thermal throttling in long sessions.\n", "Uygulama kapanınca fanlar otomatik olarak BIOS kontrolüne geri döner.", "When the app exits, fans return to BIOS control automatically.", "Maksimum mod aktif → fanlar şu an MAX (Ayarlar'dan değiştirilebilir)", "Maximum mode active → fans are MAX now (changeable in Settings)", "Fanlar BIOS otomatik kontrolünde", "Fans under BIOS auto control", "Fanlar MAKSİMUM", "Fans MAXIMUM",
		" (pilde: manuel tam hız)", " (on battery: manual full speed)", "Hedef: CPU ", "Target: CPU ", "Fanlar: Maksimum", "Fans: Maximum", "Fanlar: Otomatik", "Fans: Auto", "Ekran kartı güç limiti (HP BIOS) ve saat ofsetleri (NVIDIA NVAPI). Afterburner gerekmez.", "GPU power limit (HP BIOS) and clock offsets (NVIDIA NVAPI). No Afterburner needed.",
		"GPU GÜÇ LİMİTİ (TGP)", "GPU POWER LIMIT (TGP)", "cTGP = HP'nin özel güç sınırı, Dynamic Boost = CPU'dan GPU'ya güç aktarımı. İkisi açıkken ekran kartı en yüksek watt'ı çeker = en çok FPS. Modlar bunu otomatik ayarlar, burada elle değiştirebilirsin.", "cTGP = HP's custom power limit, Dynamic Boost = shifts power from CPU to GPU. With both on the GPU draws the most watts = most FPS. Modes set this automatically; you can override it here.", "Temel", "Base", "cTGP kapalı · DB kapalı", "cTGP off · DB off", "cTGP kapalı · DB açık", "cTGP off · DB on",
		"cTGP açık · DB açık", "cTGP on · DB on", "Şu an: ", "Now: ", "AÇIK", "ON", "okunamadı", "unreadable", "OVERCLOCK (P0 SAAT OFSETİ)", "OVERCLOCK (P0 CLOCK OFFSET)",
		"Önce \"Güvenli\" ile başla, oyunda çökme/artefakt yoksa artır. Ofsetler yeniden başlatınca sıfırlanır; \"açılışta uygula\" açıksa uygulama tekrar uygular.", "Start with \"Safe\", raise it if there are no crashes/artifacts. Offsets reset on reboot; with \"apply at startup\" the app re-applies them.", "Çekirdek saati", "Core clock", "Bellek saati", "Memory clock", "Stok", "Stock", "Güvenli", "Safe",
		"Agresif", "Aggressive", "Uygula", "Apply", "Sıfırla", "Reset", "Açılışta uygula", "Apply at startup", "Şu an: çekirdek ", "Now: core ",
		" · bellek ", " · memory ", "NVAPI hazır · OC yapılabilir", "NVAPI ready · OC available", "NVAPI kontrol ediliyor…", "Checking NVAPI…", "NVAPI okunamadı", "NVAPI unreadable", "NVAPI yok", "No NVAPI",
		"MSI AFTERBURNER ÇAKIŞMASI", "MSI AFTERBURNER CONFLICT", "Devre dışı bırak", "Disable", "Afterburner yüklü değil, çakışma yok.", "Afterburner not installed, no conflict.", "Afterburner ÇALIŞIYOR", "Afterburner RUNNING", "Afterburner kapalı", "Afterburner closed",
		", Windows açılışında başlıyor", ", starts with Windows", ". Açılışta GPU'ya ", ". At startup it applies ", " OC uyguluyor.", " OC to the GPU.", " Kendi eğrisi bu uygulamanın OC'sinin üstüne eklenir; ikisini aynı anda kullanma.", " Its curve stacks on top of this app's OC; don't use both.", "Afterburner stoka döndürülüp kapatılacak ve Windows açılışında başlamayacak. OC artık bu uygulamadan yapılacak. Devam?", "Afterburner will be reset to stock, closed and removed from startup. OC will be done in this app. Continue?",
		"Afterburner devre dışı bırakıldı", "Afterburner disabled", "OC uygulandı: çekirdek ", "OC applied: core ", " / bellek ", " / memory ", "OC uygulanamadı: ", "OC failed: ", "GPU güç limiti güncellendi (sonraki mod seçimine kadar geçerli)", "GPU power limit updated (until the next mode change)",
		"GPU güç limiti ayarlanamadı (kod ", "GPU power limit failed (code ", "Victus 16 tek bölge RGB, doğrudan HP BIOS üzerinden. Oyunda efekt durur, takılma olmaz.", "Victus 16 single-zone RGB, directly via the HP BIOS. Effects pause in games, no stutter.", "ÖNİZLEME  ·  Victus tek bölge RGB (tüm klavye aynı renkte yanar)", "PREVIEW  ·  Victus single-zone RGB (whole keyboard lights one colour)", "Sabit", "Static", "Renk 1", "Colour 1",
		"Nefes", "Breathing", "Söner / yanar", "Fades in / out", "Kalp Atışı", "Heartbeat", "Tuk-tuk nabız", "Double pulse", "Flaş", "Strobe",
		"Hızlı çakma", "Fast flashes", "İki Renk", "Two Colours", "Renk 1 ↔ Renk 2", "Colour 1 ↔ Colour 2", "Renk Döngüsü", "Colour Cycle", "Gökkuşağı", "Rainbow",
		"Ateş", "Fire", "Titreyen alev", "Flickering flame", "Mum", "Candle", "Sıcak titreşim", "Warm flicker", "Okyanus", "Ocean",
		"Mavi dalgalar", "Blue waves", "Polis", "Police", "Kırmızı / mavi", "Red / blue", "CPU Sıcaklık", "CPU Temp", "GPU Sıcaklık", "GPU Temp",
		"Yeşil → kırmızı", "Green → red", "Kapalı", "Off", "Işık kapalı", "Light off", "RENK", "COLOUR", "Renk 1  (ana)", "Colour 1  (main)",
		"Renk 2  (İki Renk efekti)", "Colour 2  (Two Colours effect)", "Özel renk…", "Custom colour…", "OMEN teması", "OMEN theme", "Parlaklık", "Brightness", "Efekt hızı", "Effect speed",
		"yavaş", "slow", "orta", "medium", "hızlı", "fast", "Oyunda efekti durdur", "Pause effect in games", "Oyun algılanınca efekt yazmayı bırakır, klavye sabit renkte kalır. Takılmayı önler, açık kalması önerilir.", "Stops writing effects while a game runs; the keyboard keeps a static colour. Prevents stutter, keep it on.",
		"OMEN LIGHT STUDIO", "OMEN LIGHT STUDIO", "Light Studio'yu kaldır", "Remove Light Studio", "Şu an klavyeyi Light Studio yönetiyor. Bir efekt veya renk seçince bu uygulama devralır.", "Light Studio controls the keyboard now. Pick an effect or colour and this app takes over.", "Yüklü. Bu uygulama klavyeyi yönettiği için Light Studio durduruldu; kaldırırsan açılışta tekrar başlamaz.", "Installed. Paused because this app controls the keyboard; remove it so it doesn't start again.", "OMEN Light Studio kaldırılacak; klavye ışığı artık bu uygulamadan yönetilecek (efektler dahil). Microsoft Store'dan tekrar kurulabilir. Devam edilsin mi?", "OMEN Light Studio will be removed; this app will control the keyboard light (including effects). It can be reinstalled from the Microsoft Store. Continue?",
		"OMEN Light Studio kaldırıldı, klavye ışığı bu uygulamada", "OMEN Light Studio removed, keyboard light is now in this app", "Klavye ışığına erişilemiyor (HP BIOS)", "Keyboard light unavailable (HP BIOS)", "Klavye ışığı: HP BIOS erişimi yok", "Keyboard light: no HP BIOS access", "Bilgisayarın tüm FPS'i etkileyen ayarları. Tek tıkla uygulanır, hepsi geri alınabilir.", "Every setting that affects FPS. One click to apply, all reversible.", "Yenile", "Refresh",
		"KONTROL…", "CHECKING…", "ÇALIŞIYOR", "RUNNING", "Uygulandı: ", "Applied: ", "Başarısız: ", "Failed: ", "HATA", "ERROR",
		"OMEN Gaming Hub'ı kaldır (bu uygulama yerine geçer)", "Remove OMEN Gaming Hub (this app replaces it)", "OGH, arka plan servisi ve oyun içi katmanı (OMEN Overlay) FPS yer, aynı BIOS'u kullandığı için fan ayarlarıyla çakışır. Uygulama, servis ve görevler kaldırılır.", "OGH, its service and in-game overlay cost FPS and fight over the same BIOS fan settings. App, service and tasks are removed.", "OMEN Gaming Hub kaldırılacak; HP Omen HSA servisi devre dışı kalacak ve OMEN Overlay görevleri silinecek.\n\nFan, performans modu, GPU gücü ve OMEN tuşu bu uygulamadan yönetilecek. İstersen Microsoft Store'dan tekrar kurabilirsin.\n\nDevam edilsin mi?", "OMEN Gaming Hub will be removed; the HP Omen HSA service will be disabled and OMEN Overlay tasks deleted.\n\nFans, performance mode, GPU power and the OMEN key will be handled by this app. You can reinstall it from the Microsoft Store.\n\nContinue?", "YÜKLÜ", "INSTALLED", "SERVİS AÇIK", "SERVICE ON",
		"Kaldır", "Remove", "KALDIRILDI", "REMOVED", "Geri yükle", "Restore", "NVIDIA genel 3D ayarları (en yüksek FPS)", "NVIDIA global 3D settings (max FPS)", "NVIDIA App / Denetim Masası genel profili: güç yönetimi maksimum performans, düşük gecikme açık, doku filtreleme yüksek performans, V-Sync kapalı, FPS sınırı yok, gölgelendirici önbelleği sınırsız.", "NVIDIA App / Control Panel global profile: power management max performance, low latency on, texture filtering high performance, V-Sync off, no FPS cap, unlimited shader cache.",
		"OPTİMUM ", "OPTIMAL ", " AYARLI", " SET", "Varsayılana dön", "Restore defaults", "NVAPI YOK", "NO NVAPI", "Ekran yenileme hızı", "Display refresh rate",
		"Oyunda en yüksek Hz (240), pilde / günlük kullanımda 60 Hz pil ömrünü uzatır. Tek tıkla ikisi arasında geçiş yapar.", "Highest Hz (240) for gaming, 60 Hz saves battery for daily use. One click switches between them.", " Hz · EN YÜKSEK", " Hz · HIGHEST", "60 Hz yap", "Set 60 Hz", " Hz yap", " Hz", "OKUNAMADI", "UNREADABLE",
		"GPU modu: Discrete (MUX)", "GPU mode: Discrete (MUX)", "Ekranı doğrudan NVIDIA karta bağlar; Radeon üzerinden kopyalama olmaz, CS2 gibi oyunlarda FPS artar ve gecikme düşer. Pil ömrü kısalır. Yeniden başlatma gerekir.", "Connects the display directly to the NVIDIA GPU; no copy through the Radeon, more FPS and lower latency in games like CS2. Shorter battery life. Needs a restart.", "GPU modu değiştirilecek. Değişiklik yeniden başlattıktan sonra geçerli olur. Devam edilsin mi?", "The GPU mode will change. It takes effect after a restart. Continue?", "BIOS YOK", "NO BIOS", "DESTEKLENMİYOR", "NOT SUPPORTED",
		"Hibrite dön", "Back to hybrid", "Discrete yap", "Set Discrete", "HİBRİT", "HYBRID", "CS2 → RTX 4070 (yüksek performanslı GPU)", "CS2 → RTX 4070 (high-performance GPU)", "Windows Grafik ayarında cs2.exe'yi NVIDIA GPU'ya sabitler; dahili Radeon'da çalışıp FPS düşmesini önler.", "Pins cs2.exe to the NVIDIA GPU in Windows Graphics settings so it never runs on the Radeon.",
		"CS2 BULUNAMADI", "CS2 NOT FOUND", "ÖNERİLİR", "RECOMMENDED", "Geri al", "Undo", "CS2 için Windows güç kısıtlamasını kapat", "Disable Windows power throttling for CS2", "CS2'nin EcoQoS ile yavaşlatılmasını engeller (powercfg /powerthrottling).", "Stops Windows from slowing CS2 with EcoQoS (powercfg /powerthrottling).",
		"Xbox arka plan kaydını kapat (Game DVR)", "Disable Xbox background recording (Game DVR)", "Oyun sırasında sürekli arka planda video kaydını kapatır. FPS ve kare süresi tutarlılığını artırır.", "Turns off constant background video capture while gaming. Better FPS and frame-time consistency.", "KAPALI", "OFF", "Geri aç", "Turn back on", "Kapat", "Turn off",
		"Aç", "Turn on", "Windows Oyun Modu", "Windows Game Mode", "Oyun açıkken arka plan güncellemelerini ve bildirimleri kısar. Açık kalması önerilir.", "Limits background updates and notifications while gaming. Keep it on.", "Donanım hızlandırmalı GPU zamanlama (HAGS)", "Hardware-accelerated GPU scheduling (HAGS)", "Kare gecikmesini azaltır, DLSS Frame Generation için gerekli. Yeniden başlatma gerekir.", "Lowers frame latency, required for DLSS Frame Generation. Needs a restart.",
		"Fare ivmesi (CS2 nişan tutarlılığı)", "Mouse acceleration (CS2 aim consistency)", "\"İşaretçi hassasiyetini artır\" kapalıyken fare hareketi 1:1 olur; nişan kas hafızası tutarlı kalır.", "With \"Enhance pointer precision\" off, mouse movement is 1:1 so aim muscle memory stays consistent.", "Bellek Bütünlüğü (VBS / HVCI)", "Memory Integrity (VBS / HVCI)", "Açıkken oyunlarda %5-10 FPS kaybı olabilir. Bir güvenlik özelliğidir: kapatıp kapatmamak senin kararın. Windows Güvenliği'nde açılır.", "Can cost 5-10% FPS in games. It is a security feature: turning it off is your call. Opens in Windows Security.", "Ayarı aç", "Open setting",
		"MSI Afterburner açılış OC'si", "MSI Afterburner startup OC", "Afterburner Windows açılışında GPU'ya OC uyguluyorsa bu uygulamanın OC'siyle çakışır. GPU sayfasından devre dışı bırakabilirsin.", "If Afterburner applies an OC at startup it conflicts with this app's OC. Disable it on the GPU page.", "YÜKLÜ DEĞİL", "NOT INSTALLED", "STOK", "STOCK", "Stoka döndür", "Reset to stock",
		"GPU saat kilidini sıfırla", "Reset GPU clock lock", "nvidia-smi ile konmuş saat kilitlerini kaldırır; ekran kartı tekrar serbest boost yapar.", "Removes clock locks set with nvidia-smi so the GPU boosts freely again.", "ARAÇ", "TOOL", "Eski VictusMiniControl kalıntılarını temizle", "Clean up old VictusMiniControl leftovers", "Eski başlangıç görevini ve eski güç planlarını siler, Dengeli planın bozulmuş değerlerini düzeltir.", "Deletes the old startup task and power plans and fixes broken Balanced plan values.",
		"BULUNDU", "FOUND", "Temizle", "Clean", "TEMİZ", "CLEAN", "Windows güç planlarını fabrikaya döndür", "Reset Windows power plans to factory", "Tüm güç planlarını Windows varsayılanına sıfırlar. Bir mod seçince uygulama planlarını yeniden oluşturur.", "Resets all power plans to Windows defaults. The app recreates its plans when you pick a mode.",
		"Tüm Windows güç planları fabrika ayarlarına dönecek. Devam edilsin mi?", "All Windows power plans will return to factory settings. Continue?", "Fabrikaya dön", "Factory reset", "Windows açılışında çalışan programlar. Kapatılanlar RAM ve CPU'yu oyuna bırakır.", "Programs that run at Windows startup. Disabled ones leave RAM and CPU for games.", "gerekli", "required", "oyunda gereksiz", "not needed for gaming",
		" açılışta başlayacak", " will start at login", " artık açılışta başlamayacak", " will no longer start at login", "Otomasyon, OMEN tuşu ve başlangıç seçenekleri.", "Automation, OMEN key and startup options.", "ARAYÜZ TEMASI", "INTERFACE THEME", "aktif", "active",
		"DİL / LANGUAGE", "DİL / LANGUAGE", "Ghost Kırmızı", "Ghost Red", "Neon Mavi", "Neon Blue", "Mor Gece", "Purple Night", "Zümrüt", "Emerald",
		"Gün Batımı", "Sunset", "Sakura", "Sakura", "Siyah Beyaz", "Black & White", "Siyah", "Black", "Beyaz", "White",
		"Altın", "Gold", "Windows açılışında başlat", "Start with Windows", "Oturum açılınca tepside, yönetici olarak sessizce başlar (pilde de). OMEN tuşu için gerekli.", "Starts silently in the tray as admin at login (on battery too). Required for the OMEN key.", "OMEN tuşu bu uygulamayı açsın", "OMEN key opens this app", "Klavyedeki OMEN tuşu paneli açar / gizler. OMEN Gaming Hub'ı kaldırırsan yalnızca bu uygulama açılır.", "The OMEN key shows / hides the panel. With OMEN Gaming Hub removed, only this app opens.",
		"Oyun açılınca otomatik MAKSİMUM", "Auto MAXIMUM when a game starts", "Listeden bir oyun algılanınca (adaptör takılıysa) Maksimum moda geçer, oyun kapanınca önceki moda döner.", "When a listed game starts (on the charger) it switches to Maximum and back when the game closes.", "Maksimum modunda fanlar MAX", "Fans MAX in Maximum mode", "Maksimum moddayken fanlar tam hızda döner (en serin, en stabil boost). Kapalıysa Fan sayfasındaki mod kullanılır.", "In Maximum mode fans run at full speed (coolest, steadiest boost). When off, the Fans page mode is used.", "CPU watt sınırı (Sessiz 15 W · Dengeli 20 W · Performans 30 W)", "CPU watt cap (Quiet 15 W · Balanced 20 W · Performance 30 W)",
		"CPU SICAKLIK", "CPU TEMP", "CPU GÜÇ", "CPU POWER", "CPU Güç", "CPU Power", "ÇALIŞMA ŞEKLİ", "HOW IT WORKS", "Plana göre", "Follow plan",
		"Sabit watt", "Fixed watts", "AI yönetsin", "Let AI manage", "Sessiz 15 · Dengeli 20 · Performans 30 W", "Quiet 15 · Balanced 20 · Performance 30 W", "Seçtiğin watt tüm modlarda", "Your wattage in every mode", "Yüke ve sıcaklığa göre otomatik", "Automatic by load and temperature",
		"WATT SEÇ", "PICK WATTS", "MOD PLANI", "MODE PLAN", "Plana dön", "Back to plan", "GÜVENLİ", "SAFE", "PERFORMANS", "PERFORMANCE",
		"SOĞUTUCU ŞART", "COOLER NEEDED", "Ölçülüyor…", "Measuring…", "Rastgele", "Random", "Lav", "Lava", "Gün Batımı", "Sunset",
		"Kuzey Işığı", "Aurora", "Neon", "Neon", "Fırtına", "Storm", "Matrix", "Matrix", "CPU Yükü", "CPU Load",
		"Yeni renk geçişi", "New colour fade", "Akan kızıl", "Flowing red", "Turuncu → mor", "Orange → purple", "Yeşil ↔ mor", "Green ↔ purple", "Camgöbeği / pembe", "Cyan / pink",
		"Şimşek çakar", "Lightning", "Yeşil kod", "Green code", "Yüke göre nabız", "Pulses with load", "AI: pilde ekranı 60 Hz yap", "AI: 60 Hz display on battery", "ortalama ", "avg ",
		"sabit ", "fixed ", " · maks ", " · max ", "sınır ", "limit ", "uykuda (pil tasarrufu)", "asleep (battery saver)", "Yalnızca Akıllı Mod açıkken çalışır. Kullanmak için önce Kontrol Paneli'nden Akıllı Modu aç.", "Works only with Smart Mode on. Turn Smart Mode on in the Dashboard first.",
		"Akıllı Mod şu an direksiyonda", "Smart Mode is driving right now", "Akıllı Modu kapat ve seç", "Turn Smart Mode off and pick", "ÖNERİLEN", "RECOMMENDED", "· rapor için tıkla", "· click for report", "AI Raporu", "AI Report",
		"Tam ekran", "Full screen", "Pencere", "Window", "Oyun & Performans", "Gaming & Performance", "İnternet Boost", "Internet Boost", "Alan Boşaltma", "Free Up Space",
		"Temalar", "Themes", "CPU & GPU Güç", "CPU & GPU Power", "DİL", "LANGUAGE", "AKTİF MOD", "ACTIVE MODE", "CANLI DURUM", "LIVE STATUS",
		"Koyu mod", "Dark mode", "Açık mod", "Light mode", "KOYU TEMALAR", "DARK THEMES", "AÇIK TEMALAR", "LIGHT THEMES", "GÖRÜNÜM MODU", "APPEARANCE",
		"Evet", "Yes", "Hayır", "No", "Tamam", "OK", "Vazgeç", "Cancel", "Sistem", "System",
		"Ağ", "Network", "Kontroller", "Controls", "Açılış animasyonu", "Startup animation", "Animasyon sesleri", "Animation sounds", "Kapanış animasyonu", "Close animation",
		"Açılış ve kapanış animasyonlarına eşlik eden sinematik sesler (darbeler, yıldırım, kül). Kapalıysa animasyonlar sessiz oynar.", "Cinematic sounds for the open and close animations. When off, the animations play silently.", "Pencereyi kapatınca yıldırım düşer, pencere yanıp kül olarak savrulur (yaklaşık 2 sn).", "When you close the window, lightning strikes and it burns away into drifting ash (about 2 s).", "Açılış sesi", "Startup sound", "Animasyona eşlik eden sinematik ses (darbeler, yıldırım, akor). Kapalıysa animasyon sessiz oynar.", "Cinematic sound for the intro (impacts, thunder, chord). When off, the intro plays silently.", "AI KİLİTLİ", "AI LOCKED",
		"AI SEÇTİ", "AI PICKED", "AI KAPALI", "AI OFF", "AI: arka plan uygulamalarını verimli çalıştır", "AI: run background apps efficiently", "Uygulama açılırken 7 saniyelik NEXUS giriş animasyonu (tıkla / tuşa bas: geç). Tepside başlarken gösterilmez.", "7-second NEXUS intro when the app opens (click / press a key to skip). Not shown when starting in the tray.", "Ön planda olmayan uygulamalar Windows Verimlilik moduna (EcoQoS) alınır. İndirme / disk işi yapanlara, oyunlara ve sisteme dokunulmaz.", "Apps not in the foreground run in Windows Efficiency mode (EcoQoS). Downloads / disk work, games and the system are left alone.",
		"Akıllı Mod açıkken pile geçince (oyun yoksa) ekranı 60 Hz'e alır, adaptör takılınca en yüksek Hz'e döner. Pil ömrünü belirgin uzatır.", "With Smart Mode on, switches the display to 60 Hz on battery (no game) and back to max Hz on the charger. Noticeably longer battery life.", "Plana göre", "Follow plan", "Sabit watt", "Fixed watts", "AI yönetsin", "Let AI manage", "Plana dön", "Back to plan",
		"ÇALIŞMA ŞEKLİ", "HOW IT WORKS", "Her mod kendi watt'ı", "Each mode uses its own watts", "Yüke ve ısıya göre, en verimli", "By load and heat, most efficient", "Zorla tam hız (sabit watt seçiliyken)", "Force full speed (with fixed watts)", "Oyun açılınca profili otomatik uygula", "Apply the profile automatically when a game starts",
		"Oyun ekle…", "Add game…", "SON OYUN OTURUMU", "LAST GAME SESSION", "BOOST MODU", "BOOST MODE", "Kapalı", "Off", "Özelleştir", "Customize",
		"Yenile", "Refresh", "Normal", "Normal", "Öncelik", "Priority", "Sınırla", "Limit", "İNDİRME", "DOWNLOAD",
		"YÜKLEME", "UPLOAD", "GECİKME", "LATENCY", "SİNYAL", "SIGNAL", "BAĞLANTI", "LINK", "TEMİZLENEBİLECEKLER", "CAN BE CLEANED",
		"Seçilenleri temizle", "Clean selected", "Yeniden tara", "Rescan", "Windows Disk Temizleme", "Windows Disk Cleanup", "EFEKTLER  ·  ilk satır en iyileri", "EFFECTS  ·  the best are in the first row", "Müzik", "Music",
		"Ekran Rengi", "Screen Colour", "Plazma", "Plasma", "Gökkuşağı Nefes", "Rainbow Breath", "Yıldızlar", "Stars", "Performans", "Performance",
		"EKRAN BELLEĞİ", "VIDEO MEMORY", "CPU GÜCÜ (WATT)", "CPU POWER (WATTS)", "EKRAN KARTI HIZ AŞIRTMA", "GRAPHICS OVERCLOCK", "HIZLI İŞLEMLER", "QUICK ACTIONS", "Serin ve sessiz", "Cool and quiet",
		"Günlük kullanım", "Everyday use", "Oyun ve iş", "Games and work", "En yüksek güç", "Highest power", "Shift+F2 / Esc ile kapat", "Close with Shift+F2 / Esc", "OTURUM İSTATİSTİKLERİ", "SESSION STATISTICS",
		"EN ÇOK BELLEK KULLANANLAR", "TOP MEMORY USERS", "SİSTEM DURUMU", "SYSTEM STATUS", "SÜRÜCÜLER", "DRIVES", "Belleği boşalt", "Free memory", "BAĞLANTI AYRINTILARI", "CONNECTION DETAILS",
		"Akıllı Modu aç", "Turn Smart Mode on", "Akıllı Modu kapat", "Turn Smart Mode off", "Klavye ışığı aç / kapa", "Keyboard light on / off", "Ekran 60 / en yüksek Hz", "Display 60 / max Hz", "Ryzen SMU üzerinden işlemcinin çekebileceği gücü ve sıcaklığı (75 / 85 / 90°C) sınırlar; HP geri alırsa 3 sn'de bir yeniden uygular. Maksimum modda sınır yoktur.", "Limits CPU power and temperature (75 / 85 / 90°C) through the Ryzen SMU; re-applied every 3 s if HP reverts it. No cap in Maximum mode.",
		"Oyunda OMEN Light Studio'yu duraklat", "Pause OMEN Light Studio in games", "Oyun açılınca klavye ışığı uygulaması durur (klavye son rengini korur, takılma yapmaz); oyun kapanınca efektler geri gelir.", "The keyboard light app stops while gaming (keyboard keeps its colour, no stutter); effects return when the game closes.", "Oyun sırasında GPU OC", "GPU OC while gaming", "Oyun algılanınca GPU sayfasındaki OC değerleri uygulanır, oyun kapanınca stoka döner.", "When a game starts the GPU page OC is applied, back to stock when it closes.", "Adaptör çıkınca otomatik SESSİZ", "Auto QUIET when unplugged",
		"Pile geçince Sessiz moda, adaptör takılınca önceki moda döner.", "Switches to Quiet on battery and back to the previous mode on the charger.", "Canlı telemetri", "Live telemetry", "Panel açıkken CPU/GPU/fan değerlerini gösterir. Oyun sırasında ve pencere gizliyken zaten durur.", "Shows CPU/GPU/fan values while the panel is open. Pauses while gaming and when hidden.", "Windows açılışında başlatma etkin", "Start with Windows enabled", "Windows açılışında başlatma kapatıldı", "Start with Windows disabled",
		"Başlangıç görevi ayarlanamadı", "Could not set the startup task", "PİL SAĞLIĞI", "BATTERY HEALTH", "Pil sağlığı ölçülüyor…", "Measuring battery health…", "Pil sağlığı: %", "Battery health: %", " (fabrika kapasitesine göre)", " (vs. factory capacity)",
		"Pil sağlığı okunamadı", "Battery health unreadable", "HP Adaptive Battery Extender", "HP Adaptive Battery Extender", "Adaptörde uzun süre kalınca HP şarjı kendisi ~%80'de sınırlar (BIOS ayarı).", "When plugged in for long periods HP limits the charge to ~80% itself (BIOS setting).", "Adaptörde uzun süre kalınca HP şarjı kendisi ~%80'de sınırlar · durum: ", "When plugged in for long periods HP limits the charge to ~80% itself · status: ", "AKTİF (sınırlıyor)", "ACTIVE (limiting)",
		"beklemede", "standby", "BIOS ayarı okunamadı.", "BIOS setting unreadable.", " (yeniden başlatınca kesinleşir)", " (final after a restart)", "açıldı", "enabled", "kapatıldı", "disabled",
		"BIOS ayarı değiştirilemedi (kod ", "BIOS setting could not be changed (code ", "Şarj uyarısı: pil bu seviyeye gelince haber ver", "Charge alert: notify me at this level", "Uyarı kapalı.", "Alert off.", "Pilde çalışıyor (%", "Running on battery (%", " — uyarı seviyesi (%", " — alert level (%",
		") aşıldı: adaptörü çıkarabilirsin.", ") reached: you can unplug the charger.", "Şarj oluyor: %", "Charging: %", "'e gelince haber verilecek.", " — you'll be notified then.", "Pil sağlığı için adaptörü çıkarabilirsin (uyarı seviyesi %", "You can unplug the charger for battery health (alert level %", "OYUN LİSTESİ  (exe adları, virgülle ayır)", "GAME LIST  (exe names, comma separated)",
		"Oyun listesi kaydedildi", "Game list saved", "MAKSİMUM FPS İÇİN İPUÇLARI", "TIPS FOR MAXIMUM FPS", "•  Pilde FPS 30'a kilitleniyorsa: NVIDIA Uygulaması → Grafik → \"Pil Güçlendirme / Battery Boost\" KAPALI olmalı.\n", "•  FPS locked to 30 on battery: NVIDIA App → Graphics → \"Battery Boost\" must be OFF.\n", "•  En yüksek FPS: adaptör takılı + Maksimum mod + GPU gücü Maksimum + ekran en yüksek Hz.\n", "•  Highest FPS: charger in + Maximum mode + GPU power Maximum + display at highest Hz.\n", "•  CS2 başlatma seçenekleri (Steam → CS2 → Özellikler):  -novid +fps_max 0\n", "•  CS2 launch options (Steam → CS2 → Properties):  -novid +fps_max 0\n",
		"•  NVIDIA Denetim Masası → 3D ayarları → Güç yönetimi: \"Maksimum performansı tercih et\", Düşük gecikme: Açık.", "•  NVIDIA Control Panel → 3D settings → Power management: \"Prefer maximum performance\", Low latency: On.", "Paneli aç", "Open panel", "Çıkış", "Exit", "Uygulama tepside çalışmaya devam ediyor. OMEN tuşu ile tekrar açabilirsin.", "The app keeps running in the tray. Press the OMEN key to open it again.", " algılandı → MAKSİMUM", " detected → MAXIMUM",
		"Oyun analizi", "Game analysis", "GPU darboğazı (GPU tam yükte: daha fazla FPS için GPU OC / ayarları düşür)", "GPU bottleneck (GPU fully loaded: GPU OC / lower settings for more FPS)", "CPU darboğazı (tek çekirdek dolu: GPU OC FPS'i artırmaz, CPU gücü / oyun ayarları önemli)", "CPU bottleneck (one core saturated: GPU OC won't help, CPU power / game settings matter)", "Darboğaz yok gibi (FPS sınırı, V-Sync veya oyun motoru sınırı olabilir)", "No clear bottleneck (FPS cap, V-Sync or engine limit)", ": ort. GPU %", ": avg GPU %",
		", en yoğun çekirdek %", ", busiest core %", ", CPU %", ", CPU %", " | CPU ort. ", " | CPU avg ", " — ISIDAN KISILIYOR (sürenin %", " — THERMAL THROTTLING (%", "'inde ≥95°C): soğutma / termal macun", "% of the time ≥95°C): cooling / thermal paste",
		"Güç planı etkinleştirilemedi (kod ", "Power plan could not be activated (code ", "OYUN LİSTESİ", "GAME LIST", "Bu oyunlar açılınca NEXUS Maksimum moda geçer (Akıllı Mod tam ekran oyunları ayrıca kendisi de tanır).", "NEXUS switches to Maximum when these games start (Smart Mode also detects fullscreen games by itself).", "Oyun ekle…", "Add game…", "Seçileni kaldır", "Remove selected",
		"Oyunun .exe dosyasını seç", "Choose the game's .exe file", "Oyun (*.exe)", "Game (*.exe)", "Önce listeden bir oyun seç", "Select a game in the list first", "Stok 0/0 · Güvenli +100/+500 · Performans +150/+800 · Agresif +200/+1000 MHz (çekirdek / bellek) — butonlar hemen uygular", "Stock 0/0 · Safe +100/+500 · Performance +150/+800 · Aggressive +200/+1000 MHz (core / memory) — buttons apply instantly", "Bu değişiklik bilgisayar yeniden başlatılınca geçerli olur. Açık işlerini kaydet.", "This change takes effect after the computer restarts. Save your open work.",
		"Şimdi yeniden başlat", "Restart now", "Daha sonra", "Later", "Bilgisayar yeniden başlatılıyor…", "Restarting the computer…", "Değişiklik bir sonraki yeniden başlatmada geçerli olacak", "The change will apply at the next restart", "CPU SICAKLIK", "CPU TEMP",
		"PawnIO yok", "no PawnIO", "OMEN ile ilgili her şeyi kaldır (NEXUS yerine geçer)", "Remove everything OMEN (NEXUS replaces it)", "OMEN Gaming Hub, OMEN Light Studio, HP Omen HSA servisi ve OMEN Overlay / Install Monitor görevlerini kaldırır. Fan, mod, GPU, klavye ışığı ve OMEN tuşu NEXUS'ta.", "Removes OMEN Gaming Hub, OMEN Light Studio, the HP Omen HSA service and the OMEN Overlay / Install Monitor tasks. Fans, modes, GPU, keyboard light and the OMEN key live in NEXUS.", "OMEN Gaming Hub, OMEN Light Studio, HP Omen servisi ve OMEN görevleri kaldırılacak.\n\nBunların hepsini NEXUS yönetir (fan, performans modu, GPU gücü, klavye ışığı, OMEN tuşu). Microsoft Store'dan tekrar kurulabilir.\n\nDevam edilsin mi?", "OMEN Gaming Hub, OMEN Light Studio, the HP Omen service and OMEN tasks will be removed.\n\nNEXUS handles all of it (fans, performance mode, GPU power, keyboard light, OMEN key). They can be reinstalled from the Microsoft Store.\n\nContinue?", " BİLEŞEN BULUNDU", " COMPONENTS FOUND",
		"Hepsini kaldır", "Remove all", "Otomatik bellek temizleme (oyunlar için)", "Automatic memory cleanup (for games)", "Oyun açılınca ve oyun sırasında boş RAM azalınca Windows'un bekleme belleğini boşaltır; uzun oyunlarda takılmayı ve RAM dolmasını azaltır.", "Clears the Windows standby memory when a game starts and when free RAM runs low while gaming; reduces stutter and RAM filling up in long sessions.",
		"CPU EN HIZLI ÇEKİRDEK", "CPU FASTEST CORE", "CPU en hızlı çekirdek", "CPU fastest core",
		"Windows Enerji Tasarrufu açık: CPU 2,5 GHz'te kalıyor · Win + A ile kapat", "Windows Energy Saver is on: CPU stays at 2.5 GHz · turn it off with Win + A",
		"Windows Enerji Tasarrufu açık olduğu için CPU tam hıza çıkamıyor. Win + A tuşlarına basıp Enerji tasarrufu düğmesini kapat.", "The CPU cannot reach full speed because Windows Energy Saver is on. Press Win + A and turn off Energy saver.",
		"Windows Enerji Tasarrufu açık", "Windows Energy Saver is on", "Enerji Tasarrufu açık", "Energy Saver is on",
		"HP BIOS · bu Victus modelinde deneysel", "HP BIOS · experimental on this Victus model",
		"Turbo açık, BIOS performans. CPU 25 W/80°C, GPU tam güç.", "Turbo on, BIOS performance. CPU 25 W/80°C, full GPU power.", "Turbo · 25 W/80°C · GPU tam", "Turbo · 25 W/80°C · GPU full",
		"Tüm çekirdekler uyanık, CPU en fazla 35 W (95°C), GPU en yüksek saatte, fanlar MAX.", "All cores awake, CPU up to 35 W (95°C), GPU at its highest clock, fans MAX.", "Turbo · 35 W/95°C · GPU tam", "Turbo · 35 W/95°C · GPU full",
		"Tüm çekirdekler uyanık, CPU en fazla 65 W (95°C), GPU en yüksek saatte, fanlar MAX.", "All cores awake, CPU up to 65 W (95°C), GPU at its highest clock, fans MAX.", "Turbo · 65 W/95°C · GPU tam", "Turbo · 65 W/95°C · GPU full",
		"  ·  BIOS modu kabul etmedi", "  ·  BIOS rejected the mode", ", CPU en fazla ", ", CPU up to ", "en düşük hız", "lowest speed",
		"Dengeli eğri · serinken en düşük hız", "Balanced curve · lowest speed when cool",
		"Serinken (CPU 38°C altı) fanlar durur ya da en düşük hıza iner, 42°C'de NEXUS hızı yeniden yükseltir · CPU 92°C / GPU 85°C'de her modda tam hız", "When cool (CPU below 38°C) the fans stop or drop to the lowest speed and speed up again at 42°C · full speed in every mode at CPU 92°C / GPU 85°C",
		"Sessiz: 48°C altında fanlar durur ya da en düşük hıza iner, 52–55°C arasında en fazla 2500 rpm'e çıkar. 55°C üstünde güvenlik için normal eğriye geçer, soğuyunca yine sessize döner.\n\nDevir yükselirken hemen, düşerken 20 sn bekleyerek değişir: fan sesi inip çıkmaz. Gece, film, tarayıcı ve hafif işler için.", "Quiet: below 48°C the fans stop or drop to the lowest speed, between 52–55°C they go up to 2500 rpm at most. Above 55°C it switches to the normal curve for safety and returns to quiet when cool.\n\nSpeed rises at once and falls after 20 s, so the fan noise does not go up and down. For nights, films, browsing and light work.",
		"NEXUS'un dengeli eğrisi: serinken en düşük hız, 55°C üstünde sıcaklıkla birlikte artar (65°C'de %70, 85°C'de tam hız). Devir düşerken 20 sn bekler, fan sesi inip çıkmaz.\n\nİpucu: Oyunda sıcaklık 80°C üstüne çıkıyorsa \"Akıllı Eğri\" veya \"Maksimum\" kullan; GPU daha uzun süre yüksek boost'ta kalır = daha stabil FPS.", "NEXUS' balanced curve: lowest speed when cool, rising with temperature above 55°C (70% at 65°C, full speed at 85°C). It waits 20 s before slowing down, so the noise stays steady.\n\nTip: if games go above 80°C, use \"Smart Curve\" or \"Maximum\"; the GPU stays at high boost longer = more stable FPS.",
		"Otomatik · CPU ", "Auto · CPU ", "Bu modelde fan hızı BIOS'ta: yalnız Otomatik ve Maksimum", "Fan speed is up to the BIOS on this model: Auto and Maximum only",
		"Bu modelde fanlar yönetilmiyor", "Fans are not controlled on this model", "Yalnız Otomatik / Maksimum", "Auto / Maximum only", "HP BIOS · yalnız Otomatik / Maksimum", "HP BIOS · Auto / Maximum only",
		"HP BIOS · model tanındı, deneysel", "HP BIOS · model recognised, experimental", "OMEN masaüstünde fanlar bu yoldan yönetilmiyor", "Fans of OMEN desktops are not controlled this way", "Klavye ışığı (RGB)", "Keyboard light (RGB)",
		"Adaptör yetersiz: HP BIOS takılı adaptörün gücünü az buluyor, performans düşer", "Weak charger: the HP BIOS says the connected charger is underpowered, performance will drop",
		"HP BIOS takılı adaptörü yetersiz buluyor. İşlemci ve ekran kartı yavaşlayabilir. Laptopun kendi adaptörünü kullan, prizi ve fişi kontrol et.", "The HP BIOS considers the connected charger underpowered. The CPU and GPU may slow down. Use the laptop's own charger and check the socket and plug.",
		"Fan testi ve rapor", "Fan test & report", "Fan testi", "Fan test", "Fan testi: %", "Fan test: %", "Fan testi oyun açıkken yapılmaz", "The fan test does not run while a game is open", "Testi başlat", "Start test",
		"Fanlar yaklaşık 35 saniye boyunca yavaş, hızlı ve tam hızda çalışacak. Sesin değişip değişmediğine dikkat et; sonunda soracağım.\n\nSonuç, donanım bilgisiyle birlikte masaüstüne rapor olarak kaydedilir.", "The fans will run slow, fast and at full speed for about 35 seconds. Listen for the change; you will be asked at the end.\n\nThe result is saved to the desktop as a report together with the hardware info.",
		"Fanların hızlanıp yavaşladığını duydun mu?", "Did you hear the fans speed up and slow down?", "Hız ayarı ve tam hız çalışıyor görünüyor", "Speed control and full speed seem to work", "Yalnız tam hız çalışıyor, hız ayarı çalışmıyor", "Only full speed works, speed control does not",
		"Hız ayarı çalışıyor, tam hız komutu çalışmıyor", "Speed control works, the full speed command does not", "Fan devri okunamadı, yalnız sesten anlaşılır", "Fan speed could not be read, only the sound tells", "Fanlar komutlara tepki vermedi", "The fans did not react to the commands",
		"İşlemci çok ısındı, test kesildi. Bilgisayar boştayken yeniden dene", "The CPU got too hot and the test was stopped. Try again when the PC is idle", "Test yapılamadı", "The test could not run", "Rapor masaüstüne kaydedildi: NEXUS_rapor.txt", "Report saved to the desktop: NEXUS_rapor.txt",
		"Program başına hangi grafik işlemcinin kullanılacağı (Windows ayarı). Değişiklik program yeniden açılınca geçerli olur. Wallpaper Engine'i NVIDIA karta almak dahili grafiği boşaltır, işlemciye daha çok güç kalır.", "Which GPU each program uses (a Windows setting). Takes effect when the program is reopened. Moving Wallpaper Engine to the NVIDIA GPU frees the integrated graphics and leaves more power for the CPU.",
		"Dahili (AMD)", "Integrated (AMD)",
		"Listedeki bir oyun açılınca NEXUS Maksimum'a geçer (AI açıksa AI seçer), Wallpaper Engine duraklar ve oyun NVIDIA'da çalışır.", "When a listed game starts, NEXUS switches to Maximum (or the AI picks if it is on), Wallpaper Engine pauses and the game runs on NVIDIA.",
		"Liste boş · \"Oyun tara\" ile bilgisayardaki oyunları bul", "The list is empty · use \"Scan games\" to find the games on this PC",
		"Watt'ı sabitle, mod planına bırak ya da AI yönetsin. Watt düştükçe sistem serinler ve pil uzar.", "Lock the wattage, leave it to the mode or let the AI manage it. Lower wattage means a cooler system and longer battery life.",
		"Soğutucu şart", "Needs a cooler",
		"AI yönetiyor", "AI is managing",
		"elle bir watt seçersen AI GPU yönetimini bırakır", "if you pick a wattage, the AI stops managing the GPU",
		"Oyun açılınca mod, watt, OC, fan, öncelik ve ağ birlikte ayarlanır.  Oyun içi panel: Shift+F2", "Mode, wattage, OC, fans, priority and network are set together when a game starts.  In-game panel: Shift+F2",
		"Oyuna ve seçtiğin uygulamalara ağ önceliği verir, arka planda internet yiyen uygulamaları sınırlar.", "Prioritises your game and picked apps, limits apps that eat bandwidth.",
		"Gereksiz dosyaları bul ve sil. Belgelerine, fotoğraflarına ve oyunlarına dokunmaz.", "Find and delete unneeded files. Your documents, photos and games are not touched.",
		"Kare Oluşturma", "Frame Generation",
		"Seçtiğin oyunlarda ek kare üretimi · Lossless Scaling (LSFG 3) · her ekran kartında", "Extra frames in the games you pick · Lossless Scaling (LSFG 3) · on any GPU",
		"Oyun listesi boş · Ayarlar > Oyunlar > \"Oyun tara\" ile oyunlarını bul", "The game list is empty · find your games in Settings > Games > \"Scan games\"",
		"Lossless Scaling bulunamadı · Steam'den kurulu olmalı", "Lossless Scaling was not found · it must be installed from Steam",
		"Fare DPI", "Mouse DPI",
		"Oyun içi hassasiyet", "In-game sensitivity",
		"Pil kalkanı (NEXUS × AEGIS) aç / kapat", "Battery shield (NEXUS × AEGIS) on / off",
		"İpucu: koyu bir tema seçince koyu modun teması o olur, açık tema seçince açık modunki. Ay / güneş düğmesi ikisini hatırlar.", "Tip: a dark theme becomes the dark mode's theme, a light theme the light mode's. The moon / sun button remembers both.",
		"AI seçti", "picked by AI",
		"Fanları NEXUS × AI yönetiyor · şu an: ", "NEXUS × AI is managing the fans · now: ",
		"Serinken fanlar durur ya da en düşük hıza iner (~1800 / 2100 rpm); 60°C altında Sessiz (en fazla 2500 rpm), ısınınca (72°C üstü) ya da oyunda Akıllı Eğri, 88°C üstünde MAX. Sıcaklık yumuşatılır ve mod en az 45 sn korunur: fan inip çıkmaz. Maksimum modda fanlar MAX.", "When cool the fans stop or drop to the lowest speed (~1800 / 2100 rpm); below 60°C Quiet (2500 rpm at most), when warm (above 72°C) or in a game Smart Curve, above 88°C MAX. The temperature is smoothed and a mode is kept for at least 45 s, so the noise stays steady. In Maximum mode the fans are MAX.",
		"Başka bir fan modu seçersen AI fan yönetimini bırakır; NEXUS × AI menüsündeki \"Fan yönetimi\" ile geri açabilirsin.", "If you pick another fan mode, the AI stops managing the fans; turn it back on with \"Fan control\" in the NEXUS × AI menu.",
		"Akıcılık · FALCON", "Smoothness · FALCON",
		"Isı ve yüke göre AI yönetir", "AI manages by heat and load",
		"48°C altı en düşük hız · en fazla 2500 rpm", "lowest below 48°C · up to 2500 rpm",
		"Oyunda ekranın en yüksek Hz'i, pilde / günlük kullanımda 60 Hz pil ömrünü uzatır. Tek tıkla ikisi arasında geçiş yapar.", "The highest refresh rate for games; 60 Hz on battery / everyday use lasts longer. One click switches between them.",
		"Kapalı · şarj her zaman %100'e kadar dolar.", "Off · always charges to 100%.",
		"Donanım uyumluluğu", "Hardware compatibility",
		"Adaptör çıkınca otomatik DENGELİ", "Auto BALANCED when unplugged",
		"Pile geçince Dengeli moda, adaptör takılınca önceki moda döner. Pil ömrü için NEXUS × AEGIS'i kullan.", "Switches to Balanced on battery and back to the previous mode when plugged in. Use NEXUS × AEGIS for battery life.",
		"AI'yi NEXUS × AI sekmesinden aç, kapat ve ayarla. Plan, watt, fan ve oyun yönetimini birlikte üstlenir.", "Turn the AI on, off and tune it in the NEXUS × AI tab. It handles plan, wattage, fans and games together.",
		"Program ekle…", "Add program…",
		"Oyun tara", "Scan games",
		"CPU yavaşlamaz, GPU saatleri en yükseğe kilitlenir. Watt bir TAVANDIR: çekilen güç yüke bağlıdır.", "The CPU does not slow down and the GPU clock is locked to its highest. Wattage is a CEILING: actual draw depends on the load.",
		"AAA / Sinematik", "AAA / Cinematic",
		"Serin & Sessiz", "Cool & Quiet",
		"Pil Oyunu", "Battery Gaming",
		"AI Otomatik", "AI Automatic",
		"Akıllı Mod oyunu, darboğazı ve ısıyı izleyip watt, mod, OC ve fanları kendisi ayarlar.", "Smart Mode watches the game, bottleneck and heat, and sets wattage, mode, OC and fans itself.",
		"AI açık: oyunları NEXUS × AI yönetiyor (plan, watt, GPU, OC, ağ). Profil için AI'yi kapatın.", "AI is on: NEXUS × AI manages games (plan, wattage, GPU, OC, network). Turn the AI off to use a profile.",
		"Ağ trafiğine dokunulmaz", "Network traffic is left alone",
		"Oyunda oyuna öncelik verir", "Prioritises the game while playing",
		"Seçtiğin uygulamalar, her zaman", "The apps you pick, always",
		"Geçici dosyalar", "Temporary files",
		"Kullanıcı ve Windows Temp klasörleri", "User and Windows Temp folders",
		"Windows Update önbelleği", "Windows Update cache",
		"Kurulmuş güncellemelerin indirilen dosyaları", "Downloaded files of installed updates",
		"Teslim İyileştirme önbelleği", "Delivery Optimization cache",
		"Windows'un diğer PC'lerle paylaştığı güncelleme parçaları", "Update parts Windows shares with other PCs",
		"Geri Dönüşüm Kutusu", "Recycle Bin",
		"Tüm sürücülerdeki silinmiş dosyalar", "Deleted files on all drives",
		"Hata raporları ve döküm dosyaları", "Error reports and dump files",
		"WER raporları, mavi ekran dökümleri, LiveKernelReports", "WER reports, blue screen dumps, LiveKernelReports",
		"Tarayıcı önbellekleri", "Browser caches",
		"Chrome, Edge, Brave, Opera GX (geçmiş / şifreler silinmez)", "Chrome, Edge, Brave, Opera GX (history / passwords are kept)",
		"Küçük resim önbelleği", "Thumbnail cache",
		"Gezgin küçük resimleri (yeniden oluşturulur)", "Explorer thumbnails (recreated)",
		"Gölgelendirici önbelleği", "Shader cache",
		"NVIDIA / DirectX shader önbelleği · oyunlar ilk açılışta biraz takılabilir", "NVIDIA / DirectX shader cache · games may stutter a little on first launch",
		"Eski NEXUS yedekleri", "Old NEXUS backups",
		"En yeni 2 yedek kalır", "The newest 2 are kept",
		"Yapay zekâ çekirdeği sistemi yönetiyor", "The AI core is managing the system",
		"Akıllı plan", "Smart plan",
		"CPU güç yönetimi", "CPU power control",
		"GPU güç yönetimi", "GPU power control",
		"Isı koruması", "Heat protection",
		"Uygulama öğrenme", "App learning",
		"Derin boşta", "Deep idle",
		"Arka plan verimi", "Background efficiency",
		"Bellek temizliği", "Memory cleanup",
		"Oyunda ağ önceliği", "Network priority in games",
		"Fan yönetimi", "Fan control",
		"Her şey AI'de", "Everything on AI",
		"Kalkanı kaldır (AEGIS aç)", "Raise the shield (turn AEGIS on)",
		"pil kullanılmıyor", "battery not in use",
		"pilden çekilen", "drawn from the battery",
		"fabrika kapasitesine göre", "of the factory capacity",
		"Kalkan kapalı", "Shield is off",
		"En düşük gecikme", "Lowest latency",
		"Yüksek FPS", "High FPS",
		"En yüksek FPS", "Highest FPS",
		"Seçili oyun açılınca otomatik başlat", "Start automatically when a selected game opens",
		"Oyun algılanınca Lossless Scaling açılır, oyun profili hazırlanır ve kare üretimi kendiliğinden başlar", "When a game is detected Lossless Scaling opens, the game profile is prepared and frame generation starts by itself",
		"Lossless Scaling'i aç", "Open Lossless Scaling",
		"Durum: Hazır · oyun açılınca devreye girer", "Status: Ready · starts when a game opens",
		"Akıcılık · nişan · odak", "Smoothness · aim · focus",
		"Oyun bekleniyor", "Waiting for a game",
		"Akıcılık modu (oyunda otomatik)", "Smoothness mode (automatic in games)",
		"Oyun açılınca: Windows zamanlayıcısı 0,5 ms, oyun önceliği yüksek, arka plan uygulamaları verimli modda (Discord / OBS / Spotify hariç). Oyun kapanınca hepsi geri alınır. Ağ ayarlarına dokunmaz.", "When a game opens: Windows timer at 0.5 ms, high game priority, background apps in efficiency mode (except Discord / OBS / Spotify). Everything is undone when the game closes. Network settings are left alone.",
		"KARE SÜRESİ (ms) · düz ve alçak çizgi = akıcı oyun", "FRAME TIME (ms) · a flat, low line = smooth game",
		"Oyun açılınca burada canlı akar", "Streams live here when a game opens",
		"Hassas fare modu (ivme kapalı, 1:1)", "Precise mouse mode (no acceleration, 1:1)",
		"Fare ivmesi kapalı, imleç hızı 1:1 (Windows çarpanı yok), klavye tekrarı en hızlı ve gecikmesiz, oyunda açılan yapışkan / filtre tuşu kısayolları kapalı. Yalnızca Windows ayarı: oyuna dokunmaz, hile korumasıyla uyumlu.", "Mouse acceleration off, 1:1 pointer speed (no Windows multiplier), fastest key repeat without delay, sticky / filter key shortcuts off. Windows settings only: does not touch the game, works with anti-cheat.",
		"Ekranda nişangâh göster", "Show a crosshair on screen",
		"Sadece görüntü: tıklamaları geçirir, oyuna dokunmaz. Oyunda \"pencereli tam ekran\" seçili olmalı.", "Image only: clicks pass through and the game is not touched. The game must use \"borderless fullscreen\".",
		"Boşluklu artı", "Gapped cross",
		"Daire + nokta", "Circle + dot",
		"T şekli", "T shape",
		"Yalnızca oyun açıkken göster", "Show only while a game is open",
		"Oyun algılanınca belirir, oyun kapanınca kaybolur. Kapalıysa masaüstünde de görünür.", "Appears when a game is detected and disappears when it closes. If off, it also shows on the desktop.",
		"Siyah kontur", "Black outline",
		"Açık ve karışık zeminlerde (kar, gökyüzü, duman) nişangâhın kaybolmasını önler.", "Keeps the crosshair visible on bright or busy backgrounds (snow, sky, smoke).",
		"Ayrı pencerede, yalnızca kendi elinle çalışılan nişan alıştırmaları. Oyuna dokunmaz. Isınma için 3-5 dakika yeterli.", "Aim drills in a separate window, done only by your own hand. Does not touch the game. 3-5 minutes is enough to warm up.",
		"Fare Hz testi", "Mouse Hz test",
		"Oyunda (adaptörde) GPU sayfasında seçtiğin hız aşırtmayı anlık ayarlar: yük yüksekse tam, 78°C üstü ya da Dengeli modda yarım; 83°C, düşük yük ya da Sessiz modda kapalı. Fabrika (0 / 0) seçiliyse hiç uygulamaz.", "In games (on the charger) it adjusts the overclock you picked on the GPU page: full at high load, half above 78°C or in Balanced; off at 83°C, low load or in Quiet. Never overclocks if Factory (0 / 0) is selected.",
		"Bilgisayar güç düğmesiyle kapatılmış. Donma olmuş olabilir diye GPU hız aşırtma bekletiliyor; NEXUS penceresini açınca soracağım.", "The PC was turned off with the power button. In case it had frozen, the GPU overclock is on hold; you will be asked when you open NEXUS.",
		"Bilgisayar güç düğmesine basılarak kapatılmış:", "The PC was turned off with the power button:", "Beklenmedik kapanma", "Unexpected shutdown",
		"O sırada ekran donmuş ya da kararmış mıydı? Donduysa GPU hız aşırtma kapalı kalır, değilse geri açılır.", "Was the screen frozen or black at that moment? If so the GPU overclock stays off, otherwise it is turned back on.",
		"Evet, donmuştu", "Yes, it was frozen", "Hayır, ben kapattım", "No, I turned it off", "Not edildi: GPU hız aşırtma ayarın geri açıldı", "Noted: your GPU overclock is back on",
		"Not edildi: GPU hız aşırtma kapalı kalıyor · tekrar açmak için GPU sayfasında Uygula'ya bas", "Noted: GPU overclock stays off · press Apply on the GPU page to turn it back on",
		"Daha önce listeden kaldırdığın oyunlar da bulundu:", "Games you removed from the list earlier were found too:", "Listeye geri eklensin mi?", "Add them back to the list?", "Geri ekle", "Add back", "oyun eklendi", "games added", "Yeni oyun yok", "No new games", "Eklenmesin", "Leave out",
		"Oyun bulunamadı · \"Oyun ekle…\" ile elle ekleyebilirsin", "No games found · add one with \"Add game…\"",
		"Her şeyi geri al", "Undo everything", "Her şeyi geri al (fabrika ayarları)", "Undo everything (factory reset)", "Geri al", "Undo", "Geri al ve kapat", "Undo and close",
		"NEXUS'un güç planı, GPU, fan, fare, ağ ve Windows ayarlarında yaptığı bütün değişiklikleri ilk yedeğe göre geri alır.", "Undoes every change NEXUS made to power plans, GPU, fans, mouse, network and Windows settings, using the first backup.",
		"NEXUS'un bu bilgisayarda yaptığı bütün değişiklikler geri alınacak:", "Every change NEXUS made to this PC will be undone:",
		"• Güç planları, Windows güç modu ve işlemci ayarları\n• GPU hız aşırtma, NVIDIA 3D ayarları, grafik tercihleri\n• Fare, klavye, Game DVR, HAGS ve ağ ayarları\n• Fan, klavye ışığı, ekran Hz'i ve HP BIOS ayarları\n• NEXUS'un başlangıç görevi ve kapattığı başlangıç programları", "• Power plans, Windows power mode and CPU settings\n• GPU overclock, NVIDIA 3D settings, graphics preferences\n• Mouse, keyboard, Game DVR, HAGS and network settings\n• Fans, keyboard light, screen refresh rate and HP BIOS settings\n• The NEXUS startup task and the startup apps it turned off",
		"Sonradan kendin değiştirdiğin ayarlara dokunulmaz. Silinen dosyalar ve kaldırılan OMEN uygulamaları geri gelmez. Tema, dil ve oyun listen kalır. İşlem bitince NEXUS kapanır.", "Settings you changed yourself afterwards are left alone. Deleted files and removed OMEN apps do not come back. Your theme, language and game list stay. NEXUS closes when it is done.",
		"Oyun açıkken geri alınamaz. Önce oyunu kapat.", "This cannot run while a game is open. Close the game first.", "Önce oyunu kapat, sonra geri al", "Close the game first, then undo", "Her şey geri alınıyor…", "Undoing everything…",
		"Geri alınacak bir değişiklik bulunamadı.", "No changes to undo were found.", "NEXUS şimdi kapanacak. Yeniden açarsan sen bir mod seçene kadar hiçbir ayara dokunmaz.", "NEXUS will close now. If you open it again it touches nothing until you pick a mode.",
		"Geri alma tamam", "Undo complete", "Geri alma bitti, bazıları başarısız", "Undo finished, some items failed", "NEXUS beklemede: sen bir mod seçene kadar hiçbir ayara dokunmaz", "NEXUS is idle: it touches nothing until you pick a mode",
		"Oyun karnesi", "Game report",
		"GPU sınırda", "GPU limited",
		"CPU sınırda", "CPU limited",
		"FPS sınırı / V-Sync olabilir", "maybe FPS cap / V-Sync",
		"FPS ölçülemedi", "FPS not measured",
		"en düşük", "lowest",
		"Henüz oturum yok. Bir oyunu birkaç dakika oynayıp kapatınca burada görünür.", "No sessions yet. Play a game for a few minutes and close it.",
		"FPS iki dakikada bir kısa örneklerle ölçülür. Ok, aynı oyunun önceki oturumuna göre farktır.", "FPS is sampled briefly every two minutes. The arrow is the change from the previous session of the same game.",
		"Ayrıntı", "Details",
		"korunuyor", "kept",
		"Son 24 saatte değişen dosyalar silinmez", "Files changed in the last 24 hours are kept",
		"Son 72 saatte değişen dosyalar silinmez", "Files changed in the last 72 hours are kept",
		"Proje dosyaları korunur (.blend, .aep, .psd, .ma…)", "Project files are kept (.blend, .aep, .psd, .ma…)",
		"küçük öğe daha", "smaller items",
		"Burada silinecek bir şey yok.", "Nothing to delete here.",
		"Anahtarı kapatırsan o öğe silinmez. Satıra tıklayınca klasör açılır.", "Turn a switch off to keep that item. Click a row to open its folder.",
		"Klasörsüz tek dosyalar", "Loose files",
		"Şunlar kalıcı olarak silinecek (geri alınamaz). Neyin nerede olduğunu Ayrıntı düğmesinden görebilirsin.", "These will be deleted permanently (cannot be undone). Use Details to see what is where.",
		"Programların çalışırken bıraktığı geçici dosyalar. Silmek güvenlidir; açık olanlar atlanır.", "Temporary files left by programs. Safe to delete; files in use are skipped.",
		"Kurulmuş güncellemelerin indirme dosyaları. Gerekirse Windows yeniden indirir.", "Downloads of installed updates. Windows downloads them again if needed.",
		"Windows'un diğer bilgisayarlarla paylaşmak için sakladığı güncelleme parçaları.", "Update parts Windows keeps to share with other PCs.",
		"Çökme kayıtları. Bir çökmenin nedeni araştırılıyorsa silme, yoksa güvenlidir.", "Crash records. Keep them while investigating a crash, otherwise safe.",
		"Sitelerin kayıtlı resim ve dosyaları. Geçmiş, şifre ve oturumlar silinmez; siteler ilk açılışta yavaş olabilir.", "Saved images and files of sites. History, passwords and logins stay; sites may load slower once.",
		"Gezgin'in küçük resimleri. Windows yeniden oluşturur.", "Explorer thumbnails. Windows recreates them.",
		"Oyunların hazır gölgelendiricileri. Silinirse oyunlar ilk açılışta takılabilir, sonra düzelir.", "Prebuilt game shaders. Games may stutter on first launch after deletion.",
		"NEXUS'un eski ayar yedekleri. En yeni ikisi her zaman kalır.", "Old NEXUS settings backups. The newest two always stay.",
		"Kapanma koruması: OC beklemede, Uygula ile aç", "Crash guard: OC on hold, press Apply",
		"Bilgisayar düzgün kapanmadan yeniden açılmış. Güvenlik için GPU hız aşırtma uygulanmadı. Geri açmak için GPU sayfasında Uygula'ya bas.", "The PC restarted without shutting down properly. GPU overclock was not applied for safety. Press Apply on the GPU page to turn it back on."
	};

	public static bool En
	{
		get
		{
			return Lang != "tr";
		}
		set
		{
			Lang = (value ? "en" : "tr");
		}
	}

	// Ekran görüntüsü kipinde toplanan, tam çevirisi olmayan metinler.
	public static readonly HashSet<string> Missing = new HashSet<string>();

	// Tam karşılığı olmayan metinde bilinen parçaları çevirir. Yalnızca kelime sınırında ("Akıcılık" içindeki "ılık"
	// değişmez) ve her yer bir kez: çevrilmiş parça yeniden çevrilmez.
	public static string Parts(string s, string[] keysLongestFirst, Dictionary<string, string> dict, int minLen)
	{
		string[] repl = null;
		int[] skip = null;
		foreach (string key in keysLongestFirst)
		{
			if (key.Length < minLen)
			{
				break;
			}
			int at = 0;
			while (at + key.Length <= s.Length && (at = s.IndexOf(key, at, StringComparison.Ordinal)) >= 0)
			{
				int end = at + key.Length;
				bool ok = (at == 0 || !char.IsLetter(key[0]) || !char.IsLetter(s[at - 1])) && (end == s.Length || !char.IsLetter(key[key.Length - 1]) || !char.IsLetter(s[end]));
				for (int i = at; ok && skip != null && i < end; i++)
				{
					ok = skip[i] == 0;
				}
				if (!ok)
				{
					at++;
					continue;
				}
				if (skip == null)
				{
					skip = new int[s.Length];
					repl = new string[s.Length];
				}
				for (int j = at; j < end; j++)
				{
					skip[j] = 1;
				}
				repl[at] = dict[key];
				at = end;
			}
		}
		if (skip == null)
		{
			return s;
		}
		System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder(s.Length + 32);
		for (int k = 0; k < s.Length; k++)
		{
			if (repl[k] != null)
			{
				stringBuilder.Append(repl[k]);
			}
			if (skip[k] == 0)
			{
				stringBuilder.Append(s[k]);
			}
		}
		return stringBuilder.ToString();
	}

	// Türkçede "%60", İngilizcede "60%".
	private static readonly System.Text.RegularExpressions.Regex PctLeft = new System.Text.RegularExpressions.Regex(@"(?<![\d%])%(\d+(?:[.,]\d+)?)");

	public static string Pct(string s)
	{
		return (Lang == "tr") ? s : PctLeft.Replace(s, "$1%");
	}

	public static string L(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return s;
		}
		if (s[0] == '\u200b')
		{
			return s.Substring(1);
		}
		AutoTr.Seen(s);
		if (Lang == "tr")
		{
			return s;
		}
		lock (lk)
		{
			if (map == null)
			{
				Build();
			}
			if (cacheLang != Lang)
			{
				cache.Clear();
				cacheLang = Lang;
			}
			string value;
			if (Lang != "en")
			{
				if (Diller.TryGet(Lang, s, out value))
				{
					return value;
				}
				if (AutoTr.TryGet(Lang, s, out value))
				{
					return value;
				}
				if (AutoTr.HasDigit(s))
				{
					return AutoTr.Fragments(Lang, s);
				}
				AutoTr.Need(Lang, s);
				return map.TryGetValue(s, out value) ? value : s;
			}
			if (map.TryGetValue(s, out value))
			{
				return value;
			}
			if (cache.TryGetValue(s, out value))
			{
				return value;
			}
			value = PctLeft.Replace(Parts(s, keysByLen, map, 3), "$1%");
			if (Program.ShotDir != null)
			{
				Missing.Add(s);
			}
			if (cache.Count > 4000)
			{
				cache.Clear();
			}
			cache[s] = value;
			return value;
		}
	}

	public static string EnglishOf(string s)
	{
		lock (lk)
		{
			if (map == null)
			{
				Build();
			}
			string value;
			return map.TryGetValue(s, out value) ? value : null;
		}
	}

	public static List<string> AllKeys()
	{
		lock (lk)
		{
			if (map == null)
			{
				Build();
			}
			return new List<string>(map.Keys);
		}
	}

	private static void Build()
	{
		map = new Dictionary<string, string>(StringComparer.Ordinal);
		for (int j = 0; j + 1 < I18nEk.P.Length; j += 2)
		{
			map[I18nEk.P[j]] = I18nEk.P[j + 1];
		}
		for (int i = 0; i + 1 < P.Length; i += 2)
		{
			map[P[i]] = P[i + 1];
		}
		keysByLen = new List<string>(map.Keys).ToArray();
		Array.Sort(keysByLen, (string a, string b) => b.Length.CompareTo(a.Length));
	}
}
