> ⚠️ **Demo / Showcase Repository**
>
> Bu depo, özel (private) tutulan üretim sürümünün **portföy amaçlı sadeleştirilmiş** bir kopyasıdır. Erişim karar mantığı (`AccessDecisionManager`), Türk plaka doğrulama kuralları (`PlateSanitizer`), Arduino kapı kontrol protokolü (`HardwareController`) ve kullanıcı yapılandırma dosyaları **kaldırılmıştır**. Bu nedenle proje bu haliyle **derlenmez** — amacı mimariyi, OpenCV + ONNX Runtime entegrasyonunu ve WinForms tarafını sergilemektir. Canlı sahada çalışan tam sürüm kapalı kaynaktır.
>
> ---

<div align="center">

# 🚗 WinForms LPR — License Plate Recognition & Gate Control System

<p>
  <a href="#tr"><img src="https://flagcdn.com/w40/tr.png" width="32" alt="Türkçe" title="Türkçe"/></a>
  &nbsp;&nbsp;
  <a href="#en"><img src="https://flagcdn.com/w40/gb.png" width="32" alt="English" title="English"/></a>
</p>

</div>

---

<a name="tr"></a>

<div align="center">

## 🇹🇷 Türkçe

</div>

<div align="center">

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/)
[![OpenCV](https://img.shields.io/badge/OpenCV-4.x-5C3EE8?style=flat-square&logo=opencv)](https://opencv.org/)
[![ONNX Runtime](https://img.shields.io/badge/ONNX_Runtime-1.x-FF6F00?style=flat-square)](https://onnxruntime.ai/)
[![YOLOv11](https://img.shields.io/badge/YOLO-v11m-00FFFF?style=flat-square)](https://github.com/ultralytics/ultralytics)
[![SQLite](https://img.shields.io/badge/SQLite-3-003B57?style=flat-square&logo=sqlite)](https://sqlite.org/)
[![Platform](https://img.shields.io/badge/Platform-Windows_10%2F11-0078D4?style=flat-square&logo=windows)](https://www.microsoft.com/windows)

</div>

### 📌 Proje Hakkında

Bu proje; RTSP kamera akışlarını gerçek zamanlı olarak işleyen, hareket algıladığında araç plakalarını tespit edip okuyan ve sonuca göre bir kapı kontrolcüsüne komut veren **üretime hazır** bir erişim kontrol sistemidir.

Standart bir plaka okuma uygulamasının çok ötesine geçerek şunları sunar:

- **Çift yönlü kamera desteği** — Bağımsız giriş (IN) ve çıkış (OUT) kameraları
- **Sekizgen (8 noktalı) poligonal ROI** — Hareket algılama ve plaka tespiti için alan, yüzde tabanlı koordinatlarla dinamik olarak tanımlanır; görüntü çözünürlüğünden bağımsızdır
- **Sahip bazlı araç limiti** — Aynı kişiye ait aynı anda siteye girebilecek maksimum araç sayısı dinamik parametre ile kontrol edilir
- **Tüm eşikler DB'den yönetilir** — Yazılımı yeniden derlemeden tüm zamanlama, güven eşiği ve görüntüleme süreleri değiştirilebilir
- **Üretim kalitesinde dayanıklılık** — Otomatik RTSP yeniden bağlanma, gece bakım döngüsü, log temizleme ve kalp atışı sağlık kontrolü

---

### 🏗️ Sistem Mimarisi

```
RTSP Akışı (IN / OUT Kamera)
        │
        ▼
OpenCvStreamCapture          ← Otomatik yeniden bağlanma, 5 sn frame zaman aşımı
        │
        ▼
CameraWorkerV2               ← Ana orkestratör; frame'leri UI ve pipeline'a yönlendirir
        ├──► PictureBox (UI thread)
        │
        └──► MotionDetector  ← Sekizgen ROI içinde kare farkı tabanlı hareket algılama
                │  (hareket varsa)
                ▼
           OcrWorker          ← ConcurrentQueue tabanlı producer-consumer
                │
                ├──► PlateDetectionEngine   ← YOLOv11m ONNX — Plaka bounding box tespiti
                │
                └──► OcrEngine             ← fast-plate-ocr ONNX — Plaka metni okuma
                          │
                          ▼
                 AccessDecisionManager     ← Merkezi karar motoru (thread-safe, singleton)
                          │
                 ┌────────┴─────────┐
                 ▼                  ▼
          DatabaseManager     HardwareController
          (SQLite log)         (Arduino seri port)
```

---

### ✨ Öne Çıkan Özellikler

#### 🎯 Plaka Tanıma Pipeline'ı
| Bileşen | Teknoloji | Açıklama |
|---|---|---|
| Plaka Tespiti | **YOLOv11m** ONNX | Görüntü içinde plakayı bounding box ile tespit eder |
| Karakter Okuma | **fast-plate-ocr** ONNX | Kırpılan plaka bölgesinden metin okur |
| Çalışma Modu | **In-process** ONNX Runtime | Harici process veya disk I/O yok |
| Türkçe Destek | `PlateSanitizer` | O↔0, S↔5, I↔1 gibi OCR hata düzeltmesi |

#### 🔷 Poligonal ROI Sistemi
Hareket algılama ve YOLO inferansı, 8 noktalı sekizgen poligon içinde yapılır. Her kamera için 2 ayrı poligon vardır (toplamda 4 poligon):

| Poligon | Kullanım Alanı |
|---|---|
| `IN_MOTION` | Giriş kamerası hareket algılama alanı |
| `IN_YOLO` | Giriş kamerası plaka tespit alanı |
| `OUT_MOTION` | Çıkış kamerası hareket algılama alanı |
| `OUT_YOLO` | Çıkış kamerası plaka tespit alanı |

Koordinatlar **0–100 yüzdesel ölçekte** saklanır — kamera çözünürlüğü değişse bile ROI bozulmaz.

#### 🔐 Erişim Karar Motoru
`AccessDecisionManager` her plaka tespitinde şu adımları sırayla çalıştırır:

1. **OCR güven eşiği kontrolü** — Düşük güvenli okumalar elenir
2. **Türk plaka formatı doğrulama** — `PlateSanitizer` ile format kontrolü
3. **Fuzzy matching ile yetkilendirme** — Küçük OCR hatalarını tolere eder
4. **Kayıtsız araç eşiği** — Kayıtsız araçlar için daha yüksek güven eşiği
5. **Çapraz yön tekrar kontrolü** — Aynı araç kısa sürede ters yönde görünürse `Ignore`
6. **Sahip bazlı araç limiti** *(yeni)* — `MaxAllowedVehiclesPerOwner` parametresi ile kontrol:
   - `= 1` → Owner'ın tüm plakalar genelinde **en son kaydı** `IN` ise engelle
   - `> 1` → Plaka bazlı içerideki araç sayısı ≥ limiti ise engelle
7. **Kapı kilit durumu** — `GATE_LOCK_SECONDS` süresince tekrar açma komutu gönderilmez
8. **Per-plate cooldown** — Aynı plaka spam'ini önler

#### 🎨 UI Renk Kodlaması
| Renk | Durum |
|---|---|
| 🟢 Yeşil | Kayıtlı araç — giriş/çıkış izni verildi |
| 🔴 Kırmızı | Kayıtsız araç |
| 🟠 Turuncu | Kayıtlı araç — aynı kişiye ait araç limiti aşıldı |

#### ⚙️ Dinamik Sistem Parametreleri
Tüm eşikler SQLite `SystemParameters` tablosunda tutulur ve admin panelinden değiştirilebilir:

| Parametre | Varsayılan | Açıklama |
|---|---|---|
| `GATE_LOCK_SECONDS` | 45 sn | Kapı açıldıktan sonra yeniden açma bekleme süresi |
| `UNAUTHORIZED_COOLDOWN_SECONDS` | 300 sn | Kayıtsız araç tekrar log bekleme süresi |
| `DuplicateOwnerCooldownSeconds` | 300 sn | İkinci araç engeli sonrası yeniden log süresi |
| `MaxAllowedVehiclesPerOwner` | 1 | Aynı kişiye ait eş zamanlı max araç sayısı |
| `CROSS_DIRECTION_COOLDOWN_SECONDS` | 60 sn | Giriş→Çıkış çapraz yön cooldown süresi |
| `AuthorizedPlateShowSeconds` | 45 sn | Kayıtlı plaka ekran gösterim süresi |
| `UnAuthorizedPlateShowSeconds` | 10 sn | Kayıtsız plaka ekran gösterim süresi |
| `DuplicateOwnerShowSeconds` | 15 sn | Araç limiti uyarısı ekran gösterim süresi |
| `OcrConfidence` | 3.5% | OCR taban güven eşiği |
| `UnAuthorizedConfidenceThreshold` | 6.3% | Kayıtsız araç minimum güven eşiği |
| `HeartbeatTimerInterval` | 3600 sn | Sistem sağlık log aralığı |
| `CameraErrorLogInterval` | 600 sn | Kamera hata log throttle süresi |

#### 🛡️ Sistem Dayanıklılığı
| Özellik | Detay |
|---|---|
| **RTSP Otomatik Yeniden Bağlanma** | 5 sn frame gelmezse tetiklenir, max 5 deneme, exponential backoff |
| **Kalp Atışı İzleme** | Her 60 dk'da bir FPS, bağlantı durumu ve hareket bilgisi loglanır |
| **Gece Bakım Döngüsü** | Her gece 03:00'da log temizleme + kamera worker yeniden başlatma |
| **Thread-safe Singleton'lar** | Tüm servisler `Lazy<T>` ile güvenli singleton |
| **Burst Mode** | Hareket sonrası 60 sn — 5 dk arası OCR aktif, saniyede max 1 frame |

---

### 🗄️ Veritabanı Yapısı

```
PlateDatabase.db (SQLite — otomatik oluşturulur)
├── Plates            — Kayıtlı plakalar ve araç sahipleri
├── AccessLog         — Giriş/çıkış kayıtları (plaka, sahip, yön, güven, notlar)
├── SystemLog         — Sistem olayları ve hatalar
└── SystemParameters  — Tüm dinamik yapılandırma değerleri
```

---

### 🚀 Kurulum

#### Gereksinimler
- Windows 10/11 (x64)
- .NET 9.0 SDK
- RTSP kamera (Dahua, Hikvision veya uyumlu)
- Arduino (kapı kontrolü için — opsiyonel)

#### Adımlar

```bash
# 1. Depoyu klonla
git clone https://github.com/kullanici/WinForms_RTSP_Player.git
cd WinForms_RTSP_Player

# 2. Bağımlılıkları yükle
dotnet restore

# 3. Yapılandırmayı hazırla
cp User.config.example User.config
# User.config dosyasını RTSP URL, Arduino port ve yönetici bilgileriyle düzenle

# 4. ONNX modellerini indir (Models/README.md'ye bakın)
# Models/ klasörüne kopyala:
#   - yolov11m-plate-detection.onnx
#   - fast-plate-ocr.onnx
#   - fast-plate-ocr-dict.txt

# 5. Derle ve çalıştır
dotnet build -c Release -p:Platform=x64
dotnet run
```

#### `User.config` Anahtar Değerleri

| Anahtar | Açıklama |
|---|---|
| `RtspUrl_IN` | Giriş kamerası RTSP adresi |
| `RtspUrl_OUT` | Çıkış kamerası RTSP adresi |
| `ArduinoPort` | Seri port (örn. `COM3`) |
| `ArduinoBaudRate` | Baud rate (varsayılan `9600`) |
| `Username` / `Password` | Admin paneli giriş bilgileri |

> `User.config` dosyası `.gitignore` ile korunur ve depoya dahil edilmez.

---

### 📁 Proje Yapısı

```
WinForms_RTSP_Player/
├── Business/
│   ├── AccessDecisionManager.cs   # Merkezi erişim karar motoru
│   ├── CameraWorkerV2.cs          # Ana kamera orkestratörü
│   ├── OpenCvStreamCapture.cs     # RTSP yakalama + otomatik yeniden bağlanma
│   ├── MotionDetector.cs          # Poligonal ROI hareket algılama
│   ├── PlateDetectionEngine.cs    # YOLOv11m ONNX plaka tespiti
│   ├── OcrEngine.cs               # fast-plate-ocr ONNX karakter okuma
│   └── OcrWorker.cs               # Producer-consumer OCR kuyruğu
├── Data/
│   └── DatabaseManager.cs         # SQLite singleton, tüm DB işlemleri
├── Utilities/
│   ├── SystemParameters.cs        # DB'den okunan dinamik yapılandırma
│   ├── PlateSanitizer.cs          # Türk plaka formatı doğrulama ve düzeltme
│   └── HardwareController.cs      # Arduino seri port kapı kontrolü
├── Models/
│   └── README.md                  # Model indirme talimatları
├── PlateRecognitionForm.cs        # Ana UI formu
├── AdminForm.cs                   # Plaka ve log yönetimi
├── CameraSettingsForm.cs          # ROI ve kamera yapılandırması
└── User.config.example            # Yapılandırma şablonu
```

---

### 📊 Performans Hedefleri

| Metrik | Hedef |
|---|---|
| CPU (Boşta) | < %10 |
| CPU (Aktif) | < %30 |
| Bellek | < 200 MB |
| OCR Gecikmesi | < 300 ms |

---

### 📄 Lisans

Bu proje aşağıdaki açık kaynak bileşenleri kullanmaktadır:

| Bileşen | Lisans |
|---|---|
| OpenCvSharp | Apache 2.0 |
| ONNX Runtime | MIT |
| YOLOv11 (Ultralytics) | AGPL-3.0 |
| fast-plate-ocr | Apache 2.0 |
| SQLite | Public Domain |

---

<div align="center">
<a href="#tr">🇹🇷 Türkçe</a> &nbsp;|&nbsp; <a href="#en">🇬🇧 English</a> &nbsp;|&nbsp; <a href="#top">⬆ Başa Dön</a>
</div>

---
---

<a name="en"></a>

<div align="center">

## 🇬🇧 English

</div>

<div align="center">

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/)
[![OpenCV](https://img.shields.io/badge/OpenCV-4.x-5C3EE8?style=flat-square&logo=opencv)](https://opencv.org/)
[![ONNX Runtime](https://img.shields.io/badge/ONNX_Runtime-1.x-FF6F00?style=flat-square)](https://onnxruntime.ai/)
[![YOLOv11](https://img.shields.io/badge/YOLO-v11m-00FFFF?style=flat-square)](https://github.com/ultralytics/ultralytics)
[![SQLite](https://img.shields.io/badge/SQLite-3-003B57?style=flat-square&logo=sqlite)](https://sqlite.org/)
[![Platform](https://img.shields.io/badge/Platform-Windows_10%2F11-0078D4?style=flat-square&logo=windows)](https://www.microsoft.com/windows)

</div>

### 📌 About

A **production-grade** vehicle access control system that processes real-time RTSP camera streams, detects and reads license plates on motion events, and commands a gate controller based on the result.

Far beyond a standard plate-reading demo, this system provides:

- **Dual directional camera support** — Independent IN and OUT cameras with separate processing pipelines
- **Octagonal (8-point) polygonal ROI** — Detection zones defined as percentage-based coordinates, fully resolution-independent
- **Owner-based vehicle limit** — Maximum concurrent vehicles per owner is dynamically configurable
- **Fully DB-driven thresholds** — Every timing, confidence, and display parameter is adjustable at runtime without recompiling
- **Production-grade resilience** — Automatic RTSP reconnection, nightly maintenance cycle, log retention, and heartbeat health monitoring

---

### 🏗️ System Architecture

```
RTSP Stream (IN / OUT Camera)
        │
        ▼
OpenCvStreamCapture          ← Auto-reconnect, 5-second frame timeout watchdog
        │
        ▼
CameraWorkerV2               ← Orchestrator; routes frames to UI and background pipeline
        ├──► PictureBox (UI thread via Invoke)
        │
        └──► MotionDetector  ← Frame-differencing inside octagonal ROI
                │  (on motion)
                ▼
           OcrWorker          ← ConcurrentQueue producer-consumer, 1 fps cap
                │
                ├──► PlateDetectionEngine   ← YOLOv11m ONNX — bounding box detection
                │
                └──► OcrEngine             ← fast-plate-ocr ONNX — text recognition
                          │
                          ▼
                 AccessDecisionManager     ← Central decision engine (thread-safe singleton)
                          │
                 ┌────────┴─────────┐
                 ▼                  ▼
          DatabaseManager     HardwareController
          (SQLite logging)     (Arduino serial port)
```

---

### ✨ Key Features

#### 🎯 Plate Recognition Pipeline
| Component | Technology | Description |
|---|---|---|
| Plate Detection | **YOLOv11m** ONNX | Locates plate bounding box in frame |
| Text Recognition | **fast-plate-ocr** ONNX | Reads characters from cropped plate region |
| Inference Mode | **In-process** ONNX Runtime | No subprocess spawning, no disk I/O |
| Turkish Support | `PlateSanitizer` | OCR substitution correction: O↔0, S↔5, I↔1, etc. |

#### 🔷 Polygonal ROI System
Motion detection and YOLO inference are confined to 8-point octagonal polygons. Each camera has two independent polygons (four total across both cameras):

| Polygon | Purpose |
|---|---|
| `IN_MOTION` | Entry camera motion detection zone |
| `IN_YOLO` | Entry camera plate inference zone |
| `OUT_MOTION` | Exit camera motion detection zone |
| `OUT_YOLO` | Exit camera plate inference zone |

Coordinates are stored on a **0–100 percentage scale** — ROI integrity is maintained regardless of camera resolution changes.

#### 🔐 Access Decision Engine
`AccessDecisionManager` processes every plate detection through a sequential decision pipeline:

1. **OCR confidence floor** — Low-confidence reads are silently discarded
2. **Turkish plate format validation** — Format normalization via `PlateSanitizer`
3. **Fuzzy-match authorization** — Tolerates minor OCR errors against the database
4. **Unauthorized confidence gate** — Higher confidence threshold required for unknown plates
5. **Cross-direction duplicate guard** — Same plate seen in opposite direction within cooldown → `Ignore`
6. **Owner-based vehicle limit** *(new)* — Controlled by `MaxAllowedVehiclesPerOwner`:
   - `= 1` → Checks owner's **last valid log entry** across all plates: `IN` → deny
   - `> 1` → Per-plate count of vehicles currently inside ≥ limit → deny
7. **Global gate lock** — No re-open command within `GATE_LOCK_SECONDS`
8. **Per-plate authorized cooldown** — Prevents the same plate from generating duplicate log entries

#### 🎨 UI Color Coding
| Color | Meaning |
|---|---|
| 🟢 Green | Authorized plate — access granted |
| 🔴 Red | Unauthorized plate — access denied |
| 🟠 Orange | Authorized plate — owner vehicle limit exceeded |

#### ⚙️ Dynamic System Parameters
All thresholds are stored in the SQLite `SystemParameters` table and adjustable via the admin panel at runtime:

| Parameter | Default | Description |
|---|---|---|
| `GATE_LOCK_SECONDS` | 45 s | Cooldown after gate open command |
| `UNAUTHORIZED_COOLDOWN_SECONDS` | 300 s | Re-log interval for unauthorized plates |
| `DuplicateOwnerCooldownSeconds` | 300 s | Re-log interval after owner vehicle limit denial |
| `MaxAllowedVehiclesPerOwner` | 1 | Max concurrent vehicles allowed per owner |
| `CROSS_DIRECTION_COOLDOWN_SECONDS` | 60 s | IN→OUT cross-direction duplicate window |
| `AuthorizedPlateShowSeconds` | 45 s | Authorized plate UI display duration |
| `UnAuthorizedPlateShowSeconds` | 10 s | Unauthorized plate UI display duration |
| `DuplicateOwnerShowSeconds` | 15 s | Owner limit warning UI display duration |
| `OcrConfidence` | 3.5% | Base OCR confidence floor |
| `UnAuthorizedConfidenceThreshold` | 6.3% | Minimum confidence for unauthorized plates |
| `HeartbeatTimerInterval` | 3600 s | System health log interval |
| `CameraErrorLogInterval` | 600 s | Camera error log throttle interval |

#### 🛡️ Resilience & Health Monitoring
| Feature | Detail |
|---|---|
| **RTSP Auto-Reconnect** | Triggered after 5 s without frames; max 5 attempts with backoff |
| **Heartbeat Monitoring** | Every 60 min: logs FPS, connection state, and last motion timestamp |
| **Nightly Maintenance** | 03:00 daily: log pruning + camera worker restart |
| **Thread-safe Singletons** | All services use `Lazy<T>` for safe single-instance access |
| **Burst Mode** | Post-motion OCR active for 60 s – 5 min; capped at 1 frame/sec |

---

### 🗄️ Database Schema

```
PlateDatabase.db  (SQLite — auto-created on first run)
├── Plates            — Authorized plates with owner names
├── AccessLog         — Entry/exit records (plate, owner, direction, confidence, notes)
├── SystemLog         — System events and errors
└── SystemParameters  — All runtime-configurable parameters
```

---

### 🚀 Getting Started

#### Requirements
- Windows 10/11 (x64)
- .NET 9.0 SDK
- RTSP-capable IP camera (Dahua, Hikvision, or compatible)
- Arduino (optional — for physical gate control)

#### Setup

```bash
# 1. Clone the repository
git clone https://github.com/user/WinForms_RTSP_Player.git
cd WinForms_RTSP_Player

# 2. Restore dependencies
dotnet restore

# 3. Prepare configuration
cp User.config.example User.config
# Edit User.config with your RTSP URLs, Arduino port, and admin credentials

# 4. Download ONNX models (see Models/README.md)
# Place in Models/ directory:
#   - yolov11m-plate-detection.onnx
#   - fast-plate-ocr.onnx
#   - fast-plate-ocr-dict.txt

# 5. Build and run
dotnet build -c Release -p:Platform=x64
dotnet run
```

#### `User.config` Key Settings

| Key | Description |
|---|---|
| `RtspUrl_IN` | Entry camera RTSP stream URL |
| `RtspUrl_OUT` | Exit camera RTSP stream URL |
| `ArduinoPort` | Serial port (e.g. `COM3`) |
| `ArduinoBaudRate` | Baud rate (default `9600`) |
| `Username` / `Password` | Admin panel credentials |

> `User.config` is protected by `.gitignore` and never committed to the repository.

---

### 📁 Project Structure

```
WinForms_RTSP_Player/
├── Business/
│   ├── AccessDecisionManager.cs   # Central access decision engine
│   ├── CameraWorkerV2.cs          # Main camera orchestrator
│   ├── OpenCvStreamCapture.cs     # RTSP capture + auto-reconnect
│   ├── MotionDetector.cs          # Polygonal ROI motion detection
│   ├── PlateDetectionEngine.cs    # YOLOv11m ONNX plate detection
│   ├── OcrEngine.cs               # fast-plate-ocr ONNX text reading
│   └── OcrWorker.cs               # Producer-consumer OCR queue
├── Data/
│   └── DatabaseManager.cs         # SQLite singleton, all DB operations
├── Utilities/
│   ├── SystemParameters.cs        # DB-driven dynamic configuration
│   ├── PlateSanitizer.cs          # Turkish plate validation & correction
│   └── HardwareController.cs      # Arduino serial gate controller
├── Models/
│   └── README.md                  # Model download instructions
├── PlateRecognitionForm.cs        # Main UI form
├── AdminForm.cs                   # Plate & log management
├── CameraSettingsForm.cs          # ROI & camera configuration
└── User.config.example            # Configuration template
```

---

### 📊 Performance Targets

| Metric | Target |
|---|---|
| CPU (Idle) | < 10% |
| CPU (Active) | < 30% |
| Memory | < 200 MB |
| OCR Latency | < 300 ms |

---

### 📄 License

This project uses the following open-source components:

| Component | License |
|---|---|
| OpenCvSharp | Apache 2.0 |
| ONNX Runtime | MIT |
| YOLOv11 (Ultralytics) | AGPL-3.0 |
| fast-plate-ocr | Apache 2.0 |
| SQLite | Public Domain |

---

<div align="center">
<a href="#tr">🇹🇷 Türkçe</a> &nbsp;|&nbsp; <a href="#en">🇬🇧 English</a> &nbsp;|&nbsp; <a href="#top">⬆ Top</a>
</div>
