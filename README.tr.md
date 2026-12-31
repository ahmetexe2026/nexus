<p align="center"><img src="docs/img/logo.png" width="120" alt="NEXUS"></p>
<h1 align="center">NEXUS Performans Merkezi</h1>
<p align="center">HP Victus ve OMEN laptoplar için fan, güç modu, ekran kartı, pil ve tema; hepsi tek programda.</p>
<p align="center">
  <a href="https://github.com/ahmetexe2026/nexus/releases/latest/download/NEXUS_Kurulum.exe"><b>⬇ Windows için indir</b></a> ·
  <a href="https://www.virustotal.com/gui/file/4c97631721e0a1a1092d0affb249db90f218077d583e3c470cbe0d0efc7886f4">🛡 VirusTotal: 0 / 70</a> ·
  <a href="README.md">English</a>
</p>

<p align="center"><img src="docs/img/panel.jpg" width="800" alt="NEXUS Kontrol Paneli"></p>

> **Tek bir laptopta test edildi:** HP Victus 16-s0xxx (anakart 8BD4, Ryzen 7 7840HS, RTX 4070 Laptop).
> Diğer 111 Victus ve OMEN anakartı için destek deneyseldir. Seninki bunlardan biriyse önce **Fan & Soğutma → Fan testi ve rapor** düğmesini dene.

## Özellikler

| | |
|---|---|
| **4 güç modu** | Sessiz, Dengeli, Performans, Maksimum. Windows güç planı, HP BIOS termal modu ve GPU gücü birlikte ayarlanır; ekran parlaklığı sabit kalır. |
| **NEXUS × AI** | Yüke, oyuna, sıcaklığa ve pile bakıp modu, watt'ı ve fanları kendisi seçer; hangi uygulamada hangi modu sevdiğini öğrenir. |
| **NEXUS × AEGIS** | Pil kalkanı: kendi güç planı, 60 Hz, pilde 10 W / 55°C sınırı, Sessiz'de kilitli fanlar, yavaşlatılan arka plan uygulamaları, duraklatılan Wallpaper Engine. İndirmelere dokunmaz. |
| **Fan kontrolü** | Otomatik, Sessiz (55°C'ye kadar en fazla 2500 rpm, üstünde normal eğri), Maksimum, Manuel, Akıllı Eğri ve AI. CPU 92°C ya da GPU 85°C olursa Manuel, Eğri ve Sessiz modda da fanlar tam hıza çıkar. |
| **Oyun modu** | Oyun açılınca Maksimum mod, NVIDIA GPU ve ağ önceliği. |
| **Oyun üstü panel (Shift+F2)** | FPS, sıcaklık, fan ve ping gösteren, sürüklenebilir panel; tam ekran oyunlarda da görünür. |
| **NEXUS × FALCON** | Akıcılık modu, kare süresi takibi, ekran nişangâhı, cm/360 hesaplayıcı; nişan, reaksiyon ve fare Hz testli antrenman merkezi. |
| **Oyun karnesi** | Her oturumun FPS, sıcaklık ve kullanım değerlerini kaydeder; FPS'i neyin sınırladığını ve önceki oturuma göre farkı gösterir. |
| **GPU hız aşırtma** | NVIDIA çekirdek ve bellek. AI açıkken yüke ve sıcaklığa göre kendisi ayarlar. Beklenmedik kapanmadan sonra sen onaylayana kadar uygulanmaz. |
| **Alan boşaltma** | Neyin nereden silineceğini tek tek gösterir, istediğini korursun. Temp içindeki proje dosyalarına (.blend, .aep, .psd…) dokunmaz. |
| **İnternet Boost** | Seçtiğin programa öncelik verir, diğerlerinin yükleme hızını sınırlar. |
| **Klavye ışığı** | HP BIOS üzerinden RGB renk ve efektler; ek program gerekmez. |
| **Her şeyi geri al** | İlk kurulumda sistem ayarlarını yedekler. Tek düğmeyle ya da programı kaldırınca NEXUS'un değiştirdikleri geri alınır. |
| **159 tema** | 50 anime karakteri, 30 Cyberpunk Edgerunners, 13 Mor Anime, ejderha ve Japon temaları; yarı saydam kartlar. |
| **19 dil** | Türkçe, İngilizce, Almanca, Japonca, Arapça, İspanyolca ve dahası; Ayarlar'dan tek tıkla. |

| | |
|---|---|
| ![NEXUS × AI](docs/img/ai.jpg) | ![Fan & Soğutma](docs/img/fan.jpg) |
| ![AEGIS](docs/img/aegis.jpg) | ![Temalar](docs/img/tema.jpg) |
| ![Diller](docs/img/dil.jpg) | ![Açılış ekranı](docs/img/acilis.jpg) |

Tanıtım videosu (indirilir): [Türkçe](https://github.com/ahmetexe2026/nexus/releases/latest/download/NEXUS_Tanitim_TR.mp4) · [İngilizce](https://github.com/ahmetexe2026/nexus/releases/latest/download/NEXUS_Promo_EN.mp4)

## Ne kadar kaynak kullanır?

| | RAM | İşlemci |
|---|---|---|
| Tepside | 55–70 MB | %0,1–0,2 |
| Pencere açıkken | yaklaşık 65 MB | %0,2–0,3 |

1.0.0 sürümüyle test laptopunda (Ryzen 7 7840HS, Windows 11) ölçüldü; prize takılıydı, oyun açık değildi. RAM, Görev Yöneticisi'nde görünen değerdir; işlemci, tüm işlemcinin yüzdesidir. Senin laptopunda, oyun sırasında ve AI modu açıkken rakamlar değişebilir.

## Hakkında

NEXUS, OMEN Gaming Hub'ın yavaşlığından ve eksiklerinden sıkılıp tek bir HP Victus 16 üzerinde geliştirildi. Fan devirleri, termal modlar, Ryzen watt sınırları, GPU gücü ve pil davranışı o laptopta ölçülerek ayarlandı.

Başka bir modelde ya da BIOS sürümünde bazı özellikler kapalı veya kısıtlı olabilir. HP dışındaki laptoplarda fan ve GPU gücü yönetilmez; hız aşırtmayı kullanma.

### Test edilen laptop

| | |
|---|---|
| Model | HP Victus 16-s0xxx (Victus by HP Gaming Laptop 16) |
| Anakart | HP 8BD4 |
| BIOS | Insyde F.31 (20.11.2025) |
| İşlemci | AMD Ryzen 7 7840HS (Phoenix, 8 çekirdek / 16 iş parçacığı) |
| Ekran kartı | NVIDIA GeForce RTX 4070 Laptop · AMD Radeon 780M |
| Bellek | 32 GB DDR5-5600 |
| Windows | Windows 11 Pro |

### Yol haritası

- [x] HP Victus 16-s0xxx (Ryzen 7 7840HS + RTX 4070): tam destek
- [ ] Diğer HP Victus 15 / 16 modelleri (AMD ve Intel): deneysel destek eklendi, gerçek cihazlarda denenmesi gerekiyor
- [ ] HP OMEN modelleri: deneysel destek eklendi, gerçek cihazlarda denenmesi gerekiyor
- [ ] Farklı BIOS sürümleri için otomatik uyum: planlanıyor

## Kurulum

1. [NEXUS_Kurulum.exe](https://github.com/ahmetexe2026/nexus/releases/latest/download/NEXUS_Kurulum.exe) dosyasını indir (31 MB) ve çalıştır.
2. Kurulum dosyası dijital imzalı değil, bu yüzden Windows SmartScreen uyarır. Devam etmek istersen **Ek bilgi → Yine de çalıştır** de. Önce dosyayı doğrulayabilirsin:

   ```powershell
   Get-FileHash .\NEXUS_Kurulum.exe -Algorithm SHA256
   ```

   1.0.0 için SHA-256: `4C97631721E0A1A1092D0AFFB249DB90F218077D583E3C470CBE0D0EFC7886F4`

   Dosyadan şüphen varsa [VirusTotal raporuna](https://www.virustotal.com/gui/file/4c97631721e0a1a1092d0affb249db90f218077d583e3c470cbe0d0efc7886f4) bak: 31 Aralık 2026'da 70 motorun hiçbiri zararlı bulmadı.
3. Dilini seç (22 kurulum dili). Kurulum işlemcini, modelini ve ekran kartını tanır, neyin çalışacağını gösterir.
4. Bileşenleri seç: PawnIO sürücüsü, dil paketleri, tema görselleri, Windows ile başlat, OMEN tuşu. `C:\Program Files\NEXUS` klasörüne kurulur.

**Başka bir şey indirmen gerekmez.** Temalar, diller ve PawnIO sürücüsü kurulumun içindedir. Klavye ışığı ve fanlar HP BIOS üzerinden çalışır, OMEN Gaming Hub gerekmez.

## Gereksinimler

| | |
|---|---|
| Windows | Windows 10 / 11, 64 bit, yönetici izni |
| Fan, termal mod, klavye ışığı | HP Victus ya da OMEN |
| İşlemci watt sınırları | AMD Ryzen 7040 / 8040 (Phoenix, Hawk Point) |
| GPU gücü ve hız aşırtma | NVIDIA RTX; diğer ekran kartlarında temel özellikler |
| .NET Framework 4.8 | Windows 11'de ve güncel Windows 10'da hazır gelir |
| Disk | 35 MB |

Diğer laptoplarda güç planları, temizlik, oyun modu, ağ ve ölçümler çalışır.

## Bilmen gerekenler

- **Gizlilik:** hesap, reklam ve kullanım takibi yok. NEXUS ping ölçmek için 1.1.1.1 ve 8.8.8.8 adreslerine bağlanır. Türkçe ve İngilizce dışındaki dillerde çevirisi eksik metinler Google Çeviri'ye gönderilir; listedeki program adları da gidebilir.
- **Oyunlar:** NEXUS oyun dosyalarına ve belleğine dokunmaz, tuş ya da fare makrosu yoktur. Hile korumalarının nasıl davranacağını kimse garanti edemez.
- **Hız aşırtma ve Maksimum modu** kendi sorumluluğundadır. Maksimum, işlemcinin güç sınırını HP varsayılanının üstüne çıkarır ve yalnızca test laptopuna göre ayarlandı.

## Nasıl çalışıyor?

- **Fan ve modlar:** HP'nin kendi BIOS arayüzüne (WMI) komut gönderir. Anakart kodunu okuyup o modelin anladığı komutu seçer.
- **İşlemci gücü:** Ryzen'in güç denetleyicisiyle (SMU) PawnIO sürücüsü üzerinden konuşur.
- **Ekran kartı:** NVIDIA'nın NVAPI ve NVML arayüzlerini kullanır. MSI Afterburner gerekmez.
- **Yapay zekâ:** İnternetteki bir yapay zekâ servisi değildir. Yük, sıcaklık ve oyuna bakan, uygulama alışkanlıklarını öğrenen kurallar bilgisayarında çalışır.

| Neyle yapıldı | |
|---|---|
| Dil | C# · .NET Framework 4.8 (64 bit) |
| Arayüz | Windows Forms; düğmeler, göstergeler ve grafikler kodla çiziliyor |
| Kod | Yaklaşık 45.000 satır, 134 dosya |
| Kurulum | Inno Setup 6 (Pascal Script), 22 dil |
| Boyut | 31 MB indirme |

## Sık sorulanlar

<details>
<summary><b>Windows "bilinmeyen yayımcı" uyarısı veriyor, güvenli mi?</b></summary>

Kurulum dosyası dijital imzalı değil, bu yüzden SmartScreen uyarır. VirusTotal'da 70 motorun hiçbiri zararlı bulmadı ([rapor](https://www.virustotal.com/gui/file/4c97631721e0a1a1092d0affb249db90f218077d583e3c470cbe0d0efc7886f4), 31 Aralık 2026). Çalıştırmadan önce yukarıdaki SHA-256 değerini dosyanınkiyle karşılaştır. İstersen kaynak kodunu da buradan inceleyebilirsin.

</details>

<details>
<summary><b>BIOS'a ya da işlemciye zarar verir mi?</b></summary>

NEXUS, HP'nin kendi BIOS arayüzünü kullanır, yeni BIOS yazmaz. İşlemci sıcaklık sınırı en fazla 100°C'dir ve Maksimum dışındaki modlarda watt sınırlıdır. Maksimum bu sınırı HP varsayılanının üstüne çıkarır ve yalnızca test laptopuna göre ayarlandı. Güç, fan ve hız ayarlayan her araçta olduğu gibi kullanım kendi sorumluluğundadır.

</details>

<details>
<summary><b>OMEN Gaming Hub ile birlikte çalışır mı?</b></summary>

Çalışır, ama ikisi aynı fanları yönetmeye çalışır. NEXUS fan, mod, GPU, klavye ışığı ve OMEN tuşunu tek başına karşılar. Optimizasyon sayfasından OMEN bileşenlerini kaldırabilirsin.

</details>

<details>
<summary><b>Bilgisayarımdaki ayarları bozar mı, geri alabilir miyim?</b></summary>

İlk kurulumda şu anki ayarların yedeklenir. Ayarlar sayfasındaki <b>Her şeyi geri al</b> düğmesi NEXUS'un değiştirdiklerini ilk hâline döndürür. Silinen geçici dosyalar ve kaldırılan OMEN uygulamaları geri gelmez.

</details>

<details>
<summary><b>Kaldırınca geride bir şey kalır mı?</b></summary>

Önce sistem ayarların geri yüklenir, sonra güç planları, başlangıç görevi ve program dosyaları silinir. NEXUS ayarların ve oyun geçmişin (`%APPDATA%\NEXUS`) silinsin mi diye sorulur. PawnIO sürücüsünü NEXUS kurduysa o da kaldırılır.

</details>

<details>
<summary><b>Oyunlarda ban riski var mı?</b></summary>

NEXUS oyunun dosyalarına ve belleğine dokunmaz, tuş ya da fare makrosu yoktur; FPS'i Windows'un kendi ölçümünden okur. Yine de hile korumalarının nasıl davranacağını kimse garanti edemez. Sorun yaşarsan oyundan önce NEXUS'u kapat.

</details>

<details>
<summary><b>Görev Yöneticisi hep taban hızı (örneğin 3,80 GHz) gösteriyor, işlemcim takılı mı kaldı?</b></summary>

Büyük olasılıkla hayır. Kasım 2026 güncellemelerinden (KB5132057 ve sonrası) beri Windows 11'de [Microsoft'un doğruladığı bir hata](https://learn.microsoft.com/en-us/windows/release-health/status-windows-11-25h2) var: Görev Yöneticisi taban hızda takılı görünebiliyor. Test laptopunda orada 3,80 GHz yazarken işlemci gerçekte 4,0–4,6 GHz'de çalışıyordu. Gerçek hızı NEXUS'un Kontrol Paneli gösterir. Sessiz ve Dengeli'de turbo bilerek kapalıdır, orada işlemci taban hızının üstüne çıkmaz.

</details>

<details>
<summary><b>HP olmayan laptopta çalışır mı?</b></summary>

Güç planları, temizlik, oyun modu, ağ ve ölçümler çalışır. Fan, klavye ışığı ve GPU güç modu yalnızca HP Victus ve OMEN'de vardır. Mac ve Linux desteklenmez.

</details>

<details>
<summary><b>Kendini günceller mi?</b></summary>

Hayır. Yeni sürümü buradan indirip üstüne kurarsın; ayarların korunur.

</details>

## Sorun bildirme

Laptop modelini yazarak bir [issue](https://github.com/ahmetexe2026/nexus/issues) aç. Fan sorunlarında **Fan testi ve rapor** düğmesinin masaüstüne kaydettiği raporu da ekle. Issue'lar herkese açıktır, paylaşmadan önce raporu oku.

## Kaynaktan derleme (yalnızca yazılımcılar için)

NEXUS'u yalnızca kullanmak istiyorsan bu bölümü atla, yukarıdaki kurulum dosyası yeterli.

.NET SDK 10 ya da yenisi, kurulum dosyası için de Inno Setup 6 gerekir.

```powershell
# build\NEXUS.exe
powershell -ExecutionPolicy Bypass -File build.ps1
# ayrıca installer\Output\NEXUS_Kurulum.exe
powershell -ExecutionPolicy Bypass -File build.ps1 -Kurulum
```

Kurulum dosyasında her şey var, ama buradaki kaynak kodda iki şey yok:

- **Karakter teması görselleri** (`assets/anime`): çizerlerine aittir, lisans onları kapsamaz. Onlarsız bu temalar resimsiz görünür.
- **PawnIO_setup.exe**: [pawnio.eu](https://pawnio.eu) adresinden indirip kurulumu derlemeden önce `installer\` klasörüne koy.

## Lisans

Copyright (c) 2026 ahmetexe2026. NEXUS'u ahmetexe2026 tasarladı ve yaptı.

Kaynak kodu [PolyForm Noncommercial 1.0.0](LICENSE.md) lisansıyla herkese açıktır. Kısaca:

- Ticari olmayan amaçlarla kullanabilir, inceleyebilir, değiştirebilir ve paylaşabilirsin.
- **Satamazsın**, ticari amaçla kullanamazsın.
- Paylaştığın her kopyada lisans ve yapanın adını yazan `Required Notice` satırları bulunmalı.
- Hiçbir garanti verilmez.

Bu yalnızca bir özettir, geçerli olan lisans metnidir. Üçüncü taraf parçalar kendi lisanslarında kalır: [THIRD-PARTY.md](THIRD-PARTY.md).

## Resmî indirme

- Tek resmî indirme yeri bu deponun [Releases](https://github.com/ahmetexe2026/nexus/releases) sayfasıdır. Çalıştırmadan önce SHA-256 değerini karşılaştır.
- Başka yerlerdeki kopyaları ahmetexe2026 yapmadı, denetlemedi ve onaylamadı; onlardan sorumlu değildir.
- Lisans, NEXUS adını ve logosunu kullanma hakkı vermez. Değiştirilmiş bir sürüm paylaşırsan başka bir ad ve logo kullan, değiştirdiğini de yaz.

## Teşekkür

C# (.NET Framework 4.8, Windows Forms) ve Inno Setup ile yapıldı. PawnIO sürücüsünü kullanır. Model bilgileri Linux hp-wmi sürücüsünden ve OmenCore'dan (MIT) alındı.

HP, OMEN, Victus, AMD, Ryzen ve NVIDIA kendi sahiplerinin markalarıdır. NEXUS bu şirketlerle bağlantılı değildir.
