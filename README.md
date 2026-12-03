# YMH219 - Yüz Algılama ve Tanıma

Nesne Tabanlı Programlama (YMH 219) dersi için OpenCV tabanlı, yüz algılayan ve yerel örneklerle tanıyan Windows Forms uygulaması.

**Öğrenci:** Muhammed Metin Kızıl
**Öğrenci No:** 250541038

## Kullanılan Teknolojiler / NuGet Paketleri

- C# / .NET 8, Windows Forms
- `OpenCvSharp4.Windows` ve `OpenCvSharp4.Extensions` 4.13.0.20261107
- Yüz algılama: Haar cascade (`models/haarcascade_frontalface_default.xml`, [OpenCV](https://github.com/opencv/opencv) deposundan)
- Yüz tanıma: LBPH (`LBPHFaceRecognizer`)

## Kurulum ve Çalıştırma

Gereksinim: 64 bit Windows, .NET 8 SDK (veya ".NET masaüstü geliştirme" yüklü Visual Studio 2022); canlı algılama için kamera. İlk derlemede NuGet paketleri için internet gerekir.

Yüz örnekleri depoda yoktur; her bilgisayarda uygulama içinden yeniden eklenir. OpenCV açılmazsa Microsoft Visual C++ Redistributable (x64) kurulu olmalıdır.

```bash
dotnet run
```

## Kullanım

1. **Görüntü Seç** veya **Kamera Başlat**'a bas.
2. Görüntüde tek yüz varken **Etiket** yaz ve **Örnek Ekle**'ye bas.
3. Her etiket için farklı açı ve ifadelerle birkaç örnek ekle.
4. En az iki etiket ekledikten sonra yüzlerin üstünde tahmin ve uzaklık değeri görünür.

## Temel Özellikler

- Resim dosyası veya kamera görüntüsünü gösterme
- Algılanan yüzleri dikdörtgenle işaretleme (birden fazla yüz desteklenir)
- Uygulama içinden örnek ekleme
- Tahmin edilen etiket ve uzaklık değeri (küçük değer daha benzer; 80'den büyükse "Bilinmiyor")
- Kamera, resim veya model dosyası sorunlarında hata mesajı

## Sınıf Yapısı

| Sınıf | Görevi |
|---|---|
| `FaceDetector` | Yüzlerin yerini bulma |
| `FaceRecognizerService` | Eğitim ve tahmin |
| `SampleStore` | Örnekleri diske yazma ve okuma |
| `CameraSource` | Kameradan kare okuma |
| `FaceForm` | Arayüz (görüntü, kamera, tanıma bölümleri) |

## Gizlilik

Uygulama yalnızca ders kapsamında, kişinin kendisi veya gönüllü örneklerle kullanılmalıdır. Örnekler yalnızca bilgisayarda, uygulamanın çalıştığı klasördeki `data` içinde saklanır; ağ üzerinden gönderilmez ve depoya eklenmez. Silmek için bu klasörü sil.

## Ekran Görüntüleri

Gizlilik için yüz ve başka bir kişiye ait etiket adı görüntülerde sonradan bulanıklaştırılmıştır.

**Gözlüklü tanıma**

![Gözlüklü tanıma](screenshots/tanima-gozluklu.png)

**Gözlüksüz tanıma**

![Gözlüksüz tanıma](screenshots/tanima-gozluksuz.png)

## Bilinen Sınırlamalar

- Haar cascade yandan, eğik veya karanlık yüzleri kaçırabilir, bazen yüz olmayan yeri işaretleyebilir.
- LBPH basit bir yöntemdir; ışık değişince yanlış tahmin yapabilir.
- Uzaklık değeri yüzde olarak güven değildir.
- Yalnızca ilk kamera kullanılır.
