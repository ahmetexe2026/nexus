using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Nexus;

internal static class Diller
{
	public static readonly string[] Codes = new string[19]
	{
		"tr", "en", "es", "de", "fr", "ptbr", "ru", "ja", "zh", "ko",
		"it", "pl", "ar", "id", "cs", "ro", "th", "zhtw", "ptpt"
	};

	public static readonly string[] Names = new string[19]
	{
		"Türkçe", "English", "Español", "Deutsch", "Français", "Português (Brasil)", "Русский", "日本語", "简体中文", "한국어",
		"Italiano", "Polski", "العربية", "Bahasa Indonesia", "Čeština", "Română", "ไทย", "繁體中文", "Português (Portugal)"
	};

	private static readonly string[] Cols = new string[17]
	{
		"es", "de", "fr", "ptbr", "ru", "ja", "zh", "ko", "it", "pl",
		"ar", "id", "cs", "ro", "th", "zhtw", "ptpt"
	};

	private static Dictionary<string, Dictionary<string, string>> tables;

	private static readonly string[] Tx = new string[118]
	{
		"Kontrol Paneli", "Panel de control|Übersicht|Tableau de bord|Painel|Панель управления|ダッシュボード|控制面板|대시보드|Pannello|Pulpit|لوحة التحكم|Dasbor|Přehled|Panou de control|แดชบอร\u0e4cด|控制面板|Painel", "Oyun & Performans", "Juegos y rendimiento|Spiele & Leistung|Jeux et performances|Jogos e desempenho|Игры и производительность|ゲームとパフォーマンス|游戏与性能|게임 및 성능|Giochi e prestazioni|Gry i wydajność|الألعاب والأداء|Game & Performa|Hry a výkon|Jocuri și performanță|เกมและประส\u0e34ทธ\u0e34ภาพ|遊戲與效能|Jogos e desempenho", "Fan & Soğutma", "Ventiladores|Lüfter & Kühlung|Ventilation|Ventoinhas|Вентиляторы|ファンと冷却|风扇与散热|팬 및 냉각|Ventole|Wentylatory|المراوح والتبريد|Kipas & Pendingin|Ventilátory|Ventilatoare|พ\u0e31ดลมและการระบายความร\u0e49อน|風扇與散熱|Ventoinhas", "GPU & Overclock", "GPU y overclock|GPU & Übertakten|GPU et overclocking|GPU e overclock|GPU и разгон|GPUとオーバークロック|GPU与超频|GPU 및 오버클럭|GPU e overclock|GPU i podkręcanie|المعالج الرسومي|GPU & Overclock|GPU a přetaktování|GPU și overclock|GPU และโอเวอร\u0e4cคล\u0e47อก|GPU與超頻|GPU e overclock", "CPU Güç", "Energía CPU|CPU-Leistung|Puissance CPU|Energia da CPU|Мощность ЦП|CPU電力|CPU功耗|CPU 전력|Potenza CPU|Moc CPU|طاقة المعالج|Daya CPU|Výkon CPU|Putere CPU|พล\u0e31งงาน CPU|CPU功耗|Energia da CPU",
		"CPU & GPU Güç", "Energía CPU y GPU|CPU- & GPU-Leistung|Puissance CPU et GPU|Energia CPU e GPU|Мощность ЦП и ГП|CPU / GPU電力|CPU与GPU功耗|CPU 및 GPU 전력|Potenza CPU e GPU|Moc CPU i GPU|طاقة المعالج والرسوميات|Daya CPU & GPU|Výkon CPU a GPU|Putere CPU și GPU|พล\u0e31งงาน CPU และ GPU|CPU與GPU功耗|Energia CPU e GPU", "Klavye Işığı", "Iluminación del teclado|Tastaturbeleuchtung|Éclairage du clavier|Iluminação do teclado|Подсветка клавиатуры|キーボードライト|键盘灯光|키보드 조명|Luce tastiera|Podświetlenie klawiatury|إضاءة لوحة المفاتيح|Lampu Keyboard|Podsvícení klávesnice|Iluminare tastatură|ไฟค\u0e35ย\u0e4cบอร\u0e4cด|鍵盤燈光|Iluminação do teclado", "İnternet Boost", "Impulso de Internet|Internet-Boost|Boost Internet|Turbo de internet|Ускорение сети|ネットブースト|网络加速|인터넷 부스트|Boost Internet|Przyspieszenie sieci|تسريع الإنترنت|Boost Internet|Zrychlení internetu|Boost internet|เร\u0e48งอ\u0e34นเทอร\u0e4cเน\u0e47ต|網路加速|Turbo de internet", "Alan Boşaltma", "Liberar espacio|Speicher freigeben|Libérer de l'espace|Liberar espaço|Очистка диска|空き容量の確保|释放空间|공간 확보|Libera spazio|Zwolnij miejsce|تحرير المساحة|Kosongkan Ruang|Uvolnit místo|Eliberare spațiu|เพ\u0e34\u0e48มพ\u0e37\u0e49นท\u0e35\u0e48ว\u0e48าง|釋放空間|Libertar espaço", "Optimizasyon", "Optimización|Optimierung|Optimisation|Otimização|Оптимизация|最適化|优化|최적화|Ottimizzazione|Optymalizacja|التحسين|Optimasi|Optimalizace|Optimizare|การปร\u0e31บแต\u0e48ง|最佳化|Otimização",
		"Başlangıç", "Inicio|Autostart|Démarrage|Inicialização|Автозагрузка|スタートアップ|启动项|시작 프로그램|Avvio|Autostart|بدء التشغيل|Startup|Po spuštění|Pornire|เร\u0e34\u0e48มต\u0e49นระบบ|啟動項|Arranque", "Temalar", "Temas|Designs|Thèmes|Temas|Темы|テーマ|主题|테마|Temi|Motywy|السمات|Tema|Motivy|Teme|ธ\u0e35ม|主題|Temas", "Ayarlar", "Ajustes|Einstellungen|Paramètres|Configurações|Настройки|設定|设置|설정|Impostazioni|Ustawienia|الإعدادات|Pengaturan|Nastavení|Setări|การต\u0e31\u0e49งค\u0e48า|設定|Definições", "PERFORMANS MERKEZİ", "CENTRO DE RENDIMIENTO|LEISTUNGSZENTRALE|CENTRE DE PERFORMANCES|CENTRAL DE DESEMPENHO|ЦЕНТР ПРОИЗВОДИТЕЛЬНОСТИ|パフォーマンスセンター|性能中心|성능 센터|CENTRO PRESTAZIONI|CENTRUM WYDAJNOŚCI|مركز الأداء|PUSAT PERFORMA|CENTRUM VÝKONU|CENTRU DE PERFORMANȚĂ|ศ\u0e39นย\u0e4cประส\u0e34ทธ\u0e34ภาพ|效能中心|CENTRO DE DESEMPENHO", "Sessiz", "Silencioso|Leise|Silencieux|Silencioso|Тихий|静音|安静|저소음|Silenzioso|Cichy|هادئ|Senyap|Tichý|Silențios|เง\u0e35ยบ|安靜|Silencioso",
		"Dengeli", "Equilibrado|Ausgewogen|Équilibré|Equilibrado|Сбалансированный|バランス|平衡|균형|Bilanciato|Zrównoważony|متوازن|Seimbang|Vyvážený|Echilibrat|สมด\u0e38ล|平衡|Equilibrado", "Performans", "Rendimiento|Leistung|Performances|Desempenho|Производительность|パフォーマンス|性能|성능|Prestazioni|Wydajność|الأداء|Performa|Výkon|Performanță|ประส\u0e34ทธ\u0e34ภาพ|效能|Desempenho", "Maksimum", "Máximo|Maximum|Maximum|Máximo|Максимум|最大|最大|최대|Massimo|Maksimum|أقصى|Maksimum|Maximum|Maxim|ส\u0e39งส\u0e38ด|最大|Máximo", "PİL · SERİN · SESSİZ", "BATERÍA · FRESCO · SILENCIO|AKKU · KÜHL · LEISE|BATTERIE · FRAIS · SILENCE|BATERIA · FRIO · SILÊNCIO|БАТАРЕЯ · ПРОХЛАДА · ТИШИНА|バッテリー · 低温 · 静音|电池 · 凉爽 · 安静|배터리 · 저온 · 저소음|BATTERIA · FRESCO · SILENZIO|BATERIA · CHŁÓD · CISZA|بطارية · بارد · هادئ|BATERAI · DINGIN · SENYAP|BATERIE · CHLAD · TICHO|BATERIE · RĂCORE · LINIȘTE|แบตเตอร\u0e35\u0e48 · เย\u0e47น · เง\u0e35ยบ|電池 · 涼爽 · 安靜|BATERIA · FRESCO · SILÊNCIO", "GÜNLÜK KULLANIM", "USO DIARIO|ALLTAG|USAGE QUOTIDIEN|USO DIÁRIO|ПОВСЕДНЕВНО|日常使用|日常使用|일상 사용|USO QUOTIDIANO|CODZIENNE UŻYCIE|الاستخدام اليومي|PENGGUNAAN HARIAN|BĚŽNÉ POUŽITÍ|UZ ZILNIC|ใช\u0e49งานท\u0e31\u0e48วไป|日常使用|USO DIÁRIO",
		"OYUN · İÇERİK", "JUEGOS · CREACIÓN|SPIELE · KREATIV|JEUX · CRÉATION|JOGOS · CRIAÇÃO|ИГРЫ · КОНТЕНТ|ゲーム · 制作|游戏 · 创作|게임 · 창작|GIOCHI · CREAZIONE|GRY · TWORZENIE|ألعاب · محتوى|GAME · KONTEN|HRY · TVORBA|JOCURI · CONȚINUT|เกม · สร\u0e49างสรรค\u0e4c|遊戲 · 創作|JOGOS · CRIAÇÃO", "ADAPTÖR TAKILI OLMALI", "CON CARGADOR|NETZTEIL NÖTIG|CHARGEUR REQUIS|COM CARREGADOR|НУЖНО ЗАРЯДНОЕ|電源接続時|需接电源|충전기 필요|CON ALIMENTATORE|Z ZASILACZEM|يتطلب الشاحن|PERLU CHARGER|S NABÍJEČKOU|CU ÎNCĂRCĂTOR|ต\u0e49องเส\u0e35ยบสายชาร\u0e4cจ|需接電源|COM CARREGADOR", "AKTİF MOD", "MODO ACTIVO|AKTIVER MODUS|MODE ACTIF|MODO ATIVO|АКТИВНЫЙ РЕЖИМ|現在のモード|当前模式|활성 모드|MODALITÀ ATTIVA|AKTYWNY TRYB|الوضع النشط|MODE AKTIF|AKTIVNÍ REŽIM|MOD ACTIV|โหมดป\u0e31จจ\u0e38บ\u0e31น|目前模式|MODO ATIVO", "CANLI DURUM", "ESTADO EN VIVO|LIVE-STATUS|ÉTAT EN DIRECT|STATUS AO VIVO|ТЕКУЩЕЕ СОСТОЯНИЕ|ライブ状態|实时状态|실시간 상태|STATO LIVE|STAN NA ŻYWO|الحالة المباشرة|STATUS LANGSUNG|ŽIVÝ STAV|STARE LIVE|สถานะสด|即時狀態|ESTADO EM DIRETO", "CPU KULLANIM", "USO DE CPU|CPU-AUSLASTUNG|UTILISATION CPU|USO DA CPU|ЗАГРУЗКА ЦП|CPU使用率|CPU占用|CPU 사용률|USO CPU|UŻYCIE CPU|استخدام المعالج|PENGGUNAAN CPU|VYUŽITÍ CPU|UTILIZARE CPU|การใช\u0e49 CPU|CPU使用率|USO DA CPU",
		"CPU SICAKLIK", "TEMP. CPU|CPU-TEMP.|TEMP. CPU|TEMP. CPU|ТЕМП. ЦП|CPU温度|CPU温度|CPU 온도|TEMP. CPU|TEMP. CPU|حرارة المعالج|SUHU CPU|TEPLOTA CPU|TEMP. CPU|อ\u0e38ณหภ\u0e39ม\u0e34 CPU|CPU溫度|TEMP. CPU", "CPU GÜÇ", "POTENCIA CPU|CPU-LEISTUNG|PUISSANCE CPU|POTÊNCIA CPU|МОЩНОСТЬ ЦП|CPU電力|CPU功耗|CPU 전력|POTENZA CPU|MOC CPU|طاقة المعالج|DAYA CPU|PŘÍKON CPU|PUTERE CPU|พล\u0e31งงาน CPU|CPU功耗|POTÊNCIA CPU", "CPU FREKANS", "FRECUENCIA CPU|CPU-TAKT|FRÉQUENCE CPU|FREQUÊNCIA CPU|ЧАСТОТА ЦП|CPU周波数|CPU频率|CPU 클럭|FREQUENZA CPU|TAKTOWANIE CPU|تردد المعالج|FREKUENSI CPU|TAKT CPU|FRECVENȚĂ CPU|ความถ\u0e35\u0e48 CPU|CPU頻率|FREQUÊNCIA CPU", "BELLEK", "MEMORIA|SPEICHER|MÉMOIRE|MEMÓRIA|ПАМЯТЬ|メモリ|内存|메모리|MEMORIA|PAMIĘĆ|الذاكرة|MEMORI|PAMĚŤ|MEMORIE|หน\u0e48วยความจำ|記憶體|MEMÓRIA", "GPU KULLANIM", "USO DE GPU|GPU-AUSLASTUNG|UTILISATION GPU|USO DA GPU|ЗАГРУЗКА ГП|GPU使用率|GPU占用|GPU 사용률|USO GPU|UŻYCIE GPU|استخدام الرسوميات|PENGGUNAAN GPU|VYUŽITÍ GPU|UTILIZARE GPU|การใช\u0e49 GPU|GPU使用率|USO DA GPU",
		"GPU SICAKLIK", "TEMP. GPU|GPU-TEMP.|TEMP. GPU|TEMP. GPU|ТЕМП. ГП|GPU温度|GPU温度|GPU 온도|TEMP. GPU|TEMP. GPU|حرارة الرسوميات|SUHU GPU|TEPLOTA GPU|TEMP. GPU|อ\u0e38ณหภ\u0e39ม\u0e34 GPU|GPU溫度|TEMP. GPU", "GPU GÜÇ", "POTENCIA GPU|GPU-LEISTUNG|PUISSANCE GPU|POTÊNCIA GPU|МОЩНОСТЬ ГП|GPU電力|GPU功耗|GPU 전력|POTENZA GPU|MOC GPU|طاقة الرسوميات|DAYA GPU|PŘÍKON GPU|PUTERE GPU|พล\u0e31งงาน GPU|GPU功耗|POTÊNCIA GPU", "GPU SAAT", "RELOJ GPU|GPU-TAKT|HORLOGE GPU|CLOCK GPU|ЧАСТОТА ГП|GPUクロック|GPU频率|GPU 클럭|CLOCK GPU|ZEGAR GPU|تردد الرسوميات|CLOCK GPU|TAKT GPU|FRECVENȚĂ GPU|ส\u0e31ญญาณนาฬ\u0e34กา GPU|GPU時脈|RELÓGIO GPU", "FANLAR", "VENTILADORES|LÜFTER|VENTILATEURS|VENTOINHAS|ВЕНТИЛЯТОРЫ|ファン|风扇|팬|VENTOLE|WENTYLATORY|المراوح|KIPAS|VENTILÁTORY|VENTILATOARE|พ\u0e31ดลม|風扇|VENTOINHAS", "DURUM", "ESTADO|STATUS|ÉTAT|STATUS|СОСТОЯНИЕ|状態|状态|상태|STATO|STAN|الحالة|STATUS|STAV|STARE|สถานะ|狀態|ESTADO",
		"AKILLI MOD (AI)", "MODO INTELIGENTE (IA)|SMART-MODUS (KI)|MODE INTELLIGENT (IA)|MODO INTELIGENTE (IA)|УМНЫЙ РЕЖИМ (ИИ)|スマートモード (AI)|智能模式 (AI)|스마트 모드 (AI)|MODALITÀ SMART (IA)|TRYB INTELIGENTNY (AI)|الوضع الذكي|MODE PINTAR (AI)|CHYTRÝ REŽIM (AI)|MOD INTELIGENT (AI)|โหมดอ\u0e31จฉร\u0e34ยะ (AI)|智慧模式 (AI)|MODO INTELIGENTE (IA)", "Akıllı Mod (AI)", "Modo inteligente (IA)|Smart-Modus (KI)|Mode intelligent (IA)|Modo inteligente (IA)|Умный режим (ИИ)|スマートモード (AI)|智能模式 (AI)|스마트 모드 (AI)|Modalità smart (IA)|Tryb inteligentny (AI)|الوضع الذكي (AI)|Mode Pintar (AI)|Chytrý režim (AI)|Mod inteligent (AI)|โหมดอ\u0e31จฉร\u0e34ยะ (AI)|智慧模式 (AI)|Modo inteligente (IA)", "Oyun yok", "Sin juego|Kein Spiel|Aucun jeu|Sem jogo|Нет игры|ゲームなし|无游戏|게임 없음|Nessun gioco|Brak gry|لا توجد لعبة|Tidak ada game|Žádná hra|Niciun joc|ไม\u0e48ม\u0e35เกม|無遊戲|Sem jogo", "AKTİF", "ACTIVO|AKTIV|ACTIF|ATIVO|АКТИВЕН|有効|已启用|활성|ATTIVO|AKTYWNY|نشط|AKTIF|AKTIVNÍ|ACTIV|ใช\u0e49งาน|已啟用|ATIVO", "Uykuda", "En reposo|Ruhezustand|En veille|Em repouso|Спит|スリープ|休眠|절전|In riposo|Uśpiony|في السكون|Tidur|Spí|În repaus|พ\u0e31กเคร\u0e37\u0e48อง|休眠|Em repouso",
		"Otomatik", "Automático|Automatisch|Automatique|Automático|Авто|自動|自动|자동|Automatico|Automatyczny|تلقائي|Otomatis|Automaticky|Automat|อ\u0e31ตโนม\u0e31ต\u0e34|自動|Automático", "Manuel", "Manual|Manuell|Manuel|Manual|Вручную|手動|手动|수동|Manuale|Ręczny|يدوي|Manual|Ručně|Manual|กำหนดเอง|手動|Manual", "Akıllı Eğri", "Curva inteligente|Smarte Kurve|Courbe intelligente|Curva inteligente|Умная кривая|スマートカーブ|智能曲线|스마트 곡선|Curva smart|Inteligentna krzywa|منحنى ذكي|Kurva Pintar|Chytrá křivka|Curbă inteligentă|เส\u0e49นโค\u0e49งอ\u0e31จฉร\u0e34ยะ|智慧曲線|Curva inteligente", "Koyu mod", "Modo oscuro|Dunkler Modus|Mode sombre|Modo escuro|Тёмный режим|ダークモード|深色模式|다크 모드|Modalità scura|Tryb ciemny|الوضع الداكن|Mode gelap|Tmavý režim|Mod întunecat|โหมดม\u0e37ด|深色模式|Modo escuro", "Açık mod", "Modo claro|Heller Modus|Mode clair|Modo claro|Светлый режим|ライトモード|浅色模式|라이트 모드|Modalità chiara|Tryb jasny|الوضع الفاتح|Mode terang|Světlý režim|Mod luminos|โหมดสว\u0e48าง|淺色模式|Modo claro",
		"KOYU TEMALAR", "TEMAS OSCUROS|DUNKLE DESIGNS|THÈMES SOMBRES|TEMAS ESCUROS|ТЁМНЫЕ ТЕМЫ|ダークテーマ|深色主题|다크 테마|TEMI SCURI|MOTYWY CIEMNE|سمات داكنة|TEMA GELAP|TMAVÉ MOTIVY|TEME ÎNTUNECATE|ธ\u0e35มม\u0e37ด|深色主題|TEMAS ESCUROS", "AÇIK TEMALAR", "TEMAS CLAROS|HELLE DESIGNS|THÈMES CLAIRS|TEMAS CLAROS|СВЕТЛЫЕ ТЕМЫ|ライトテーマ|浅色主题|라이트 테마|TEMI CHIARI|MOTYWY JASNE|سمات فاتحة|TEMA TERANG|SVĚTLÉ MOTIVY|TEME LUMINOASE|ธ\u0e35มสว\u0e48าง|淺色主題|TEMAS CLAROS", "DİL", "IDIOMA|SPRACHE|LANGUE|IDIOMA|ЯЗЫК|言語|语言|언어|LINGUA|JĘZYK|اللغة|BAHASA|JAZYK|LIMBĂ|ภาษา|語言|IDIOMA", "Evet", "Sí|Ja|Oui|Sim|Да|はい|是|예|Sì|Tak|نعم|Ya|Ano|Da|ใช\u0e48|是|Sim", "Hayır", "No|Nein|Non|Não|Нет|いいえ|否|아니요|No|Nie|لا|Tidak|Ne|Nu|ไม\u0e48|否|Não",
		"Tamam", "Aceptar|OK|OK|OK|ОК|OK|确定|확인|OK|OK|موافق|OK|OK|OK|ตกลง|確定|OK", "Vazgeç", "Cancelar|Abbrechen|Annuler|Cancelar|Отмена|キャンセル|取消|취소|Annulla|Anuluj|إلغاء|Batal|Zrušit|Anulare|ยกเล\u0e34ก|取消|Cancelar", "Sistem", "Sistema|System|Système|Sistema|Система|システム|系统|시스템|Sistema|System|النظام|Sistem|Systém|Sistem|ระบบ|系統|Sistema", "Ağ", "Red|Netzwerk|Réseau|Rede|Сеть|ネットワーク|网络|네트워크|Rete|Sieć|الشبكة|Jaringan|Síť|Rețea|เคร\u0e37อข\u0e48าย|網路|Rede", "Kontroller", "Controles|Steuerung|Contrôles|Controles|Управление|コントロール|控制|제어|Controlli|Sterowanie|التحكم|Kontrol|Ovládání|Comenzi|การควบค\u0e38ม|控制|Controlos",
		"Açılış animasyonu", "Animación de inicio|Startanimation|Animation de démarrage|Animação de abertura|Анимация запуска|起動アニメーション|启动动画|시작 애니메이션|Animazione di avvio|Animacja startowa|رسوم البداية|Animasi pembuka|Úvodní animace|Animație de pornire|แอน\u0e34เมช\u0e31นเป\u0e34ด|啟動動畫|Animação de arranque", "Plana göre", "Según el plan|Nach Plan|Selon le plan|Conforme o plano|По плану|プラン通り|按计划|계획대로|Secondo il piano|Według planu|حسب الخطة|Sesuai rencana|Podle plánu|Conform planului|ตามแผน|依計畫|Conforme o plano", "Sabit watt", "Vatios fijos|Feste Watt|Watts fixes|Watts fixos|Фикс. ватты|固定ワット|固定功耗|고정 와트|Watt fissi|Stałe waty|واط ثابت|Watt tetap|Pevné watty|Wați ficși|ว\u0e31ตต\u0e4cคงท\u0e35\u0e48|固定功耗|Watts fixos", "AI yönetsin", "Que lo gestione la IA|KI steuert|Gestion par IA|IA gerencia|Управляет ИИ|AIに任せる|AI管理|AI가 관리|Gestisce l'IA|Zarządza AI|يديره الذكاء الاصطناعي|Dikelola AI|Řídí AI|Gestionat de AI|ให\u0e49 AI จ\u0e31ดการ|AI管理|Gerido pela IA"
	};

	public static bool Valid(string code)
	{
		return Array.IndexOf(Codes, code) >= 0;
	}

	public static string Family(string code)
	{
		return code switch
		{
			"ja" => "Yu Gothic UI", 
			"zh" => "Microsoft YaHei UI", 
			"zhtw" => "Microsoft JhengHei UI", 
			"ko" => "Malgun Gothic", 
			"th" => "Leelawadee UI", 
			_ => null, 
		};
	}

	public static bool TryGet(string lang, string s, out string r)
	{
		r = null;
		if (tables == null)
		{
			Build();
		}
		if (tables.TryGetValue(lang, out var value))
		{
			return value.TryGetValue(s, out r);
		}
		return false;
	}

	private static void Build()
	{
		tables = new Dictionary<string, Dictionary<string, string>>();
		string[] cols = Cols;
		foreach (string key in cols)
		{
			tables[key] = new Dictionary<string, string>(StringComparer.Ordinal);
		}
		for (int j = 0; j + 1 < Tx.Length; j += 2)
		{
			string[] array = Tx[j + 1].Split('|');
			for (int k = 0; k < Cols.Length && k < array.Length; k++)
			{
				if (array[k].Length > 0)
				{
					tables[Cols[k]][Tx[j]] = array[k];
				}
			}
		}
	}

	private static Color C(int r, int g, int b)
	{
		return Color.FromArgb(r, g, b);
	}

	private static void HStripes(Graphics g, RectangleF r, params Color[] cs)
	{
		float num = r.Height / (float)cs.Length;
		for (int i = 0; i < cs.Length; i++)
		{
			using SolidBrush brush = new SolidBrush(cs[i]);
			g.FillRectangle(brush, r.X, r.Y + (float)i * num, r.Width, num + 0.6f);
		}
	}

	private static void VStripes(Graphics g, RectangleF r, params Color[] cs)
	{
		float num = r.Width / (float)cs.Length;
		for (int i = 0; i < cs.Length; i++)
		{
			using SolidBrush brush = new SolidBrush(cs[i]);
			g.FillRectangle(brush, r.X + (float)i * num, r.Y, num + 0.6f, r.Height);
		}
	}

	private static void Star(Graphics g, float cx, float cy, float rr, Color c)
	{
		PointF[] array = new PointF[10];
		for (int i = 0; i < 10; i++)
		{
			double num = -Math.PI / 2.0 + (double)i * Math.PI / 5.0;
			double num2 = ((i % 2 == 0) ? ((double)rr) : ((double)rr * 0.42));
			ref PointF reference = ref array[i];
			reference = new PointF(cx + (float)(Math.Cos(num) * num2), cy + (float)(Math.Sin(num) * num2));
		}
		using SolidBrush brush = new SolidBrush(c);
		g.FillPolygon(brush, array);
	}

	public static void Flag(Graphics g, string code, RectangleF r)
	{
		GraphicsState gstate = g.Save();
		using (GraphicsPath path = U.RR(r, Math.Max(1.5f, r.Height * 0.18f)))
		{
			g.SetClip(path, CombineMode.Intersect);
		}
		C(220, 30, 45);
		Color white = Color.White;
		C(0, 56, 168);
		C(0, 140, 70);
		Color color = C(255, 205, 0);
		Color color2 = C(20, 20, 20);
		float width = r.Width;
		float height = r.Height;
		switch (code)
		{
		case "tr":
		{
			using (SolidBrush brush23 = new SolidBrush(C(227, 10, 23)))
			{
				g.FillRectangle(brush23, r);
			}
			using (SolidBrush brush24 = new SolidBrush(white))
			{
				g.FillEllipse(brush24, r.X + width * 0.2f, r.Y + height * 0.25f, height * 0.5f, height * 0.5f);
			}
			using (SolidBrush brush25 = new SolidBrush(C(227, 10, 23)))
			{
				g.FillEllipse(brush25, r.X + width * 0.26f, r.Y + height * 0.3f, height * 0.4f, height * 0.4f);
			}
			Star(g, r.X + width * 0.58f, r.Y + height * 0.5f, height * 0.15f, white);
			break;
		}
		case "en":
		{
			using (SolidBrush brush20 = new SolidBrush(C(1, 33, 105)))
			{
				g.FillRectangle(brush20, r);
			}
			using (Pen pen2 = new Pen(white, height * 0.2f))
			{
				g.DrawLine(pen2, r.Left, r.Top, r.Right, r.Bottom);
				g.DrawLine(pen2, r.Right, r.Top, r.Left, r.Bottom);
			}
			using (Pen pen3 = new Pen(C(200, 16, 46), height * 0.08f))
			{
				g.DrawLine(pen3, r.Left, r.Top, r.Right, r.Bottom);
				g.DrawLine(pen3, r.Right, r.Top, r.Left, r.Bottom);
			}
			using (SolidBrush brush21 = new SolidBrush(white))
			{
				g.FillRectangle(brush21, r.X, r.Y + height * 0.36f, width, height * 0.28f);
				g.FillRectangle(brush21, r.X + width * 0.42f, r.Y, width * 0.16f, height);
			}
			using (SolidBrush brush22 = new SolidBrush(C(200, 16, 46)))
			{
				g.FillRectangle(brush22, r.X, r.Y + height * 0.42f, width, height * 0.16f);
				g.FillRectangle(brush22, r.X + width * 0.455f, r.Y, width * 0.09f, height);
			}
			break;
		}
		case "es":
			HStripes(g, r, C(198, 11, 30), color, color, C(198, 11, 30));
			break;
		case "de":
			HStripes(g, r, color2, C(221, 0, 0), C(255, 206, 0));
			break;
		case "fr":
			VStripes(g, r, C(0, 35, 149), white, C(237, 41, 57));
			break;
		case "ptbr":
		{
			using (SolidBrush brush14 = new SolidBrush(C(0, 151, 57)))
			{
				g.FillRectangle(brush14, r);
			}
			using (SolidBrush brush15 = new SolidBrush(C(254, 221, 0)))
			{
				g.FillPolygon(brush15, new PointF[4]
				{
					new PointF(r.X + width * 0.5f, r.Y + height * 0.1f),
					new PointF(r.Right - width * 0.08f, r.Y + height * 0.5f),
					new PointF(r.X + width * 0.5f, r.Bottom - height * 0.1f),
					new PointF(r.X + width * 0.08f, r.Y + height * 0.5f)
				});
			}
			using (SolidBrush brush16 = new SolidBrush(C(0, 39, 118)))
			{
				g.FillEllipse(brush16, r.X + width * 0.5f - height * 0.22f, r.Y + height * 0.28f, height * 0.44f, height * 0.44f);
			}
			break;
		}
		case "ru":
			HStripes(g, r, white, C(0, 57, 166), C(213, 43, 30));
			break;
		case "ja":
		{
			using (SolidBrush brush8 = new SolidBrush(white))
			{
				g.FillRectangle(brush8, r);
			}
			using (SolidBrush brush9 = new SolidBrush(C(188, 0, 45)))
			{
				g.FillEllipse(brush9, r.X + width / 2f - height * 0.3f, r.Y + height * 0.2f, height * 0.6f, height * 0.6f);
			}
			break;
		}
		case "zh":
		{
			using (SolidBrush brush4 = new SolidBrush(C(238, 28, 37)))
			{
				g.FillRectangle(brush4, r);
			}
			Star(g, r.X + width * 0.2f, r.Y + height * 0.3f, height * 0.2f, C(255, 255, 0));
			break;
		}
		case "ko":
		{
			using (SolidBrush brush17 = new SolidBrush(white))
			{
				g.FillRectangle(brush17, r);
			}
			using (SolidBrush brush18 = new SolidBrush(C(205, 46, 58)))
			{
				g.FillPie(brush18, r.X + width / 2f - height * 0.25f, r.Y + height * 0.25f, height * 0.5f, height * 0.5f, 180f, 180f);
			}
			using (SolidBrush brush19 = new SolidBrush(C(0, 71, 160)))
			{
				g.FillPie(brush19, r.X + width / 2f - height * 0.25f, r.Y + height * 0.25f, height * 0.5f, height * 0.5f, 0f, 180f);
			}
			using (Pen pen = new Pen(color2, Math.Max(1f, height * 0.06f)))
			{
				g.DrawLine(pen, r.X + width * 0.1f, r.Y + height * 0.15f, r.X + width * 0.22f, r.Y + height * 0.3f);
				g.DrawLine(pen, r.Right - width * 0.1f, r.Y + height * 0.15f, r.Right - width * 0.22f, r.Y + height * 0.3f);
				g.DrawLine(pen, r.X + width * 0.1f, r.Bottom - height * 0.15f, r.X + width * 0.22f, r.Bottom - height * 0.3f);
				g.DrawLine(pen, r.Right - width * 0.1f, r.Bottom - height * 0.15f, r.Right - width * 0.22f, r.Bottom - height * 0.3f);
			}
			break;
		}
		case "it":
			VStripes(g, r, C(0, 146, 70), white, C(206, 43, 55));
			break;
		case "pl":
			HStripes(g, r, white, C(220, 20, 60));
			break;
		case "ar":
		{
			using (SolidBrush brush11 = new SolidBrush(C(0, 108, 53)))
			{
				g.FillRectangle(brush11, r);
			}
			using (SolidBrush brush12 = new SolidBrush(white))
			{
				g.FillRectangle(brush12, r.X + width * 0.22f, r.Y + height * 0.62f, width * 0.56f, height * 0.08f);
			}
			using (SolidBrush brush13 = new SolidBrush(white))
			{
				g.FillRectangle(brush13, r.X + width * 0.25f, r.Y + height * 0.3f, width * 0.5f, height * 0.14f);
			}
			break;
		}
		case "id":
			HStripes(g, r, C(206, 17, 38), white);
			break;
		case "cs":
		{
			HStripes(g, r, white, C(215, 20, 26));
			using (SolidBrush brush10 = new SolidBrush(C(17, 69, 126)))
			{
				g.FillPolygon(brush10, new PointF[3]
				{
					new PointF(r.X, r.Y),
					new PointF(r.X + width * 0.5f, r.Y + height / 2f),
					new PointF(r.X, r.Bottom)
				});
			}
			break;
		}
		case "ro":
			VStripes(g, r, C(0, 43, 127), C(252, 209, 22), C(206, 17, 38));
			break;
		case "th":
			HStripes(g, r, C(165, 25, 49), white, C(45, 42, 74), C(45, 42, 74), white, C(165, 25, 49));
			break;
		case "zhtw":
		{
			using (SolidBrush brush5 = new SolidBrush(C(254, 0, 0)))
			{
				g.FillRectangle(brush5, r);
			}
			using (SolidBrush brush6 = new SolidBrush(C(0, 0, 149)))
			{
				g.FillRectangle(brush6, r.X, r.Y, width * 0.5f, height * 0.5f);
			}
			using (SolidBrush brush7 = new SolidBrush(white))
			{
				g.FillEllipse(brush7, r.X + width * 0.25f - height * 0.12f, r.Y + height * 0.25f - height * 0.12f, height * 0.24f, height * 0.24f);
			}
			break;
		}
		case "ptpt":
		{
			using (SolidBrush brush = new SolidBrush(C(255, 0, 0)))
			{
				g.FillRectangle(brush, r);
			}
			using (SolidBrush brush2 = new SolidBrush(C(0, 102, 0)))
			{
				g.FillRectangle(brush2, r.X, r.Y, width * 0.4f, height);
			}
			using (SolidBrush brush3 = new SolidBrush(C(255, 230, 0)))
			{
				g.FillEllipse(brush3, r.X + width * 0.4f - height * 0.2f, r.Y + height * 0.3f, height * 0.4f, height * 0.4f);
			}
			break;
		}
		}
		g.Restore(gstate);
		using GraphicsPath path2 = U.RR(r, Math.Max(1.5f, r.Height * 0.18f));
		using Pen pen4 = new Pen(Color.FromArgb(60, 0, 0, 0));
		g.DrawPath(pen4, path2);
	}
}
