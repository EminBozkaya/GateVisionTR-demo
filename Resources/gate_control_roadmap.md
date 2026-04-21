# Akıllı Kapı Kontrol Sistemi - Donanım, Yazılım ve Mantık Yol Haritası

Bu doküman, sahadaki pratik gerçekler ve güvenlik öncelikleri doğrultusunda **en sade, en güvenli ve en az müdahale gerektiren** (Minimalist) çözüm stratejisini içerir.

## 1. Yönetici Özeti: "Minimalist ve Güvenli Çözüm"

Karmaşık mod ayarları veya yazılımsal durum takibi yerine, motorun donanımsal yeteneğini kullanacağız.
*   **Strateji:** Motor kartı üzerindeki **OPEN (Sadece Aç)** girişini kullanmak.
*   **Neden:** Bu giriş, adı üstünde **sadece kapıyı açar**. Kapı zaten açıksa, açılıyorsa veya kapanıyorsa **asla kapatma komutu üretmez**.
*   **Sonuç:** Mod ayarı (Apartman/Ortak İşlem vb.) yapmaya gerek kalmadan, donanımsal olarak %100 güvenlik sağlanır.

---

## 2. Gerekli Donanım

1.  **1 Kanal 5V Röle Kartı:**
    *   Arduino'dan tetik alıp motorun OPEN ve COM uçlarını kısa devre edecek.
2.  **Kablo (CAT6 Ethernet Kablosu - 8 Damarlı):**
    *   Sadece 2 damarını kullanacağız, diğer 6 damar geleceğe yatırım olarak boşta kalacak.

## 3. Bağlantı Şeması (CAT6 Önerisi)

| Çift (Renk) | Kullanım Amacı | Motor Tarafı | Arduino Tarafı |
| :--- | :--- | :--- | :--- |
| **Turuncu / Turuncu-Beyaz** | **AÇMA KOMUTU** | **OPEN** ve **COM (Ortak)** | Röle (NO ve COM) |
| **Yeşil / Yeşil-Beyaz** | *YEDEK (DURUM)* | *Boşta (İzole Edin)* | *Boşta* |
| **Mavi / Mavi-Beyaz** | *YEDEK (KAPATMA)* | *Boşta* | *Boşta* |
| **Kahve / Kahve-Beyaz** | *YEDEK (STOP)* | *Boşta* | *Boşta* |

**(Önemli Not: Motor kartında "OPEN" yazan klemensi bulun. P.P. (Step-by-Step) girişini KULLANMAYIN.)**

---

## 4. Yazılım Değişiklikleri

### A. Visual Studio (C#) Tarafı
**HİÇBİR DEĞİŞİKLİK GEREKMEZ.**
Mevcut sistemde olduğu gibi `SerialPort.WriteLine("OPEN_GATE");` komutunu göndermeye devam edecektir.

### B. Arduino (`GateController.ino`) Tarafı

Arduino kodunda RF (Radyo) kütüphanesini söküp, yerine basit bir **Röle Çektirme** kodu ekliyoruz.

**Yeni Kodun Tamamı:**
```cpp
// Rölenin bağlı olduğu pin (Örn: D3 veya D10)
const int RELAY_PIN = 3; 

void setup() {
  Serial.begin(9600);
  pinMode(RELAY_PIN, OUTPUT);
  digitalWrite(RELAY_PIN, LOW); // Başlangıçta pasif
}

void loop() {
  if (Serial.available() > 0) {
    String command = Serial.readStringUntil('\n');
    command.trim();

    // C#'tan gelen komut: "OPEN_GATE"
    if (command == "OPEN_GATE") {
      // Röleyi ÇEK (Anahtarı kapat)
      digitalWrite(RELAY_PIN, HIGH); 
      delay(500); // 0.5 saniye bekle (Yeterli tetik süresi)
      
      // Röleyi BIRAK (Anahtarı aç)
      digitalWrite(RELAY_PIN, LOW);  
      
      Serial.println("OK"); // Bilgisayara "Tamam" de
    }
  }
}
```

## 5. Sonuç

Bu çözüm ile:
1.  **Risk Yok:** Donanımsal "OPEN" girişi kullanıldığı için kapının kapanma ihtimali ortadan kalktı.
2.  **Karmaşa Yok:** Motorun menülerinde (L2, L4 vb.) kaybolmaya gerek kalmadı.
3.  **Geleceğe Hazır:** CAT6 kablo sayesinde ileride "Kapı Açık mı?" bilgisini okumak isterseniz kazı yapmadan sadece kablo uçlarını bağlayarak sisteme ekleyebilirsiniz.

Bu planı gönül rahatlığıyla ve hemen uygulayabilirsiniz.
