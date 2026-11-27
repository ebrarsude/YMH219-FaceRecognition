# YMH219-FaceRecognition

**Yüz Tanıma Laboratuvarı**: OpenCvSharp ile yazılmış bir Windows Forms uygulaması. Web kamerasından ya da seçilen bir resimden alınan görüntüde yüzleri derin öğrenme tabanlı **YuNet** algılayıcısıyla bulur, her yüzü dikdörtgen ve yüz noktalarıyla işaretler; kullanıcının kendi eklediği yerel örneklerle eğitilen **LBPH** modeliyle kişinin adını ve güven yüzdesini gösterir.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevidir.

## Kullanılan Teknolojiler ve NuGet Paketleri

- C# / .NET 10, Windows Forms
- [OpenCvSharp4](https://www.nuget.org/packages/OpenCvSharp4/) 4.13.0.20261107: OpenCV'nin .NET sarmalayıcısı
- [OpenCvSharp4.runtime.win](https://www.nuget.org/packages/OpenCvSharp4.runtime.win/) 4.13.0.20261107: 64 bit Windows için yerel OpenCV kitaplıkları (`dnn` ve `face` modülleri dahil)
- [OpenCvSharp4.Extensions](https://www.nuget.org/packages/OpenCvSharp4.Extensions/) 4.13.0.20261107: `Mat` ↔ `Bitmap` dönüşümü
- Yüz algılama modeli: `Modeller/face_detection_yunet_2023mar.onnx` ([OpenCV Zoo](https://github.com/opencv/opencv_zoo/tree/main/models/face_detection_yunet), MIT lisansı; lisans metni aynı klasörde)

## Nasıl Çalışır?

1. **Algılama:** `FaceDetectorYN` (YuNet) her yüz için dikdörtgen, algılama skoru ve beş nokta (iki göz, burun, iki ağız köşesi) verir. Skoru 0,8'in altındaki adaylar elenir; bir karede birden çok yüz bulunabilir.
2. **Hizalama:** Yüz, iki gözü yatay olacak şekilde döndürülür, gözler arası mesafeye göre ölçeklenir ve 100×100 piksellik gri bir görüntüye kesilir; ardından histogram eşitlenir. Eğitim ve tanıma aynı hazırlığı kullandığından kafa eğikliği ve uzaklık farkları sonucu daha az etkiler.
3. **Tanıma:** LBPH (Local Binary Patterns Histograms) en benzer kişiyi ve bir *mesafe* verir (küçük = daha benzer). Mesafe, kullanıcıya gösterilen güven yüzdesine çevrilir: `güven = 100 × (1 − mesafe / 160)`; yani mesafe 0 iken %100, 80 iken %50. Güven, **Tanıma eşiği**nin altındaysa yüz *Bilinmiyor* sayılır.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/KULLANICI_ADI/YMH219-FaceRecognition.git
   ```
2. `YMH219-FaceRecognition.sln` dosyasını Visual Studio ile açın.
3. NuGet paketleri ilk derlemede kendiliğinden geri yüklenir. Yüklenmezse çözüme sağ tıklayıp **NuGet Paketlerini Geri Yükle** (*Restore NuGet Packages*) seçin.
4. **F5** ile çalıştırın. Model dosyası derlemede çıktı klasörüne (`bin\...\Modeller`) kendiliğinden kopyalanır.

Gereksinimler: 64 bit Windows, Visual Studio 2022 veya üstü (".NET masaüstü geliştirme" iş yükü, .NET 10 SDK), kamera modu için bir web kamerası.

## Kullanım

1. **▶ Kamerayı Başlat** ile canlı görüntüyü açın (birden çok kamera varsa yanındaki listeden seçin) ya da **Görüntü Seç…** ile bir fotoğraf açın. Yüzler dikdörtgenle, **Yüz noktalarını göster** işaretliyse gözler, burun ve ağız köşeleri sarı noktalarla gösterilir. Sağdaki **Algılanan Yüzler** listesi her yüzün adını, güven yüzdesini ve algılama skorunu verir.
2. **Örnek ekleyin:** *Kişi adı* kutusuna adı yazın.
   - Kamera açıkken **● 10 Örnek Topla**: karede yalnızca o kişi varken her 0,3 saniyede bir örnek alınır; başınızı hafifçe sağa sola çevirmeniz modeli güçlendirir. Düğme toplama sırasında **■ Toplamayı Durdur**'a dönüşür.
   - Resim açıkken **Bu Yüzü Ekle**: resimdeki en büyük yüz örnek olarak eklenir.
3. En az **iki farklı kişi** için örnek ekledikten sonra **Modeli Eğit**'e basın. Yeni örnek eklenince sağ üstteki gösterge *MODEL GÜNCEL DEĞİL* olur ve düğme turuncuya döner.
4. Tanınan yüzler **yeşil**, tanınmayanlar **kırmızı**, model henüz eğitilmemişken bulunan yüzler **mavi** dikdörtgenle gösterilir. Tanıma fazla gevşek ya da fazla katı davranıyorsa **Tanıma eşiği**ni değiştirin (yüksek değer = daha seçici).
5. **Yüzleri Kaydet**, o anki karedeki bütün yüzleri renkli PNG olarak kayıt klasörüne yazar; **Kayıt Klasörü** bu klasörü açar.
6. **Kişileri Yönet…** kişileri ve örneklerini küçük resimlerle gösterir; bir kişiyi bütün örnekleriyle silmeye yarar. Silinen kişi model yeniden eğitilerek modelden de çıkarılır.

## Özellikler

**Asgari gereksinimler**

- Kamera görüntüsünü veya seçilen resmi uygulama içinde gösterme; **Kamerayı Başlat / Durdur** ve **Görüntü Seç** işlevleri.
- Algılanan yüz bölgesini dikdörtgenle işaretleme.
- En az iki kişi (etiket) ile yerel örneklerden eğitilen temel tanıma.
- Tahmin edilen etiket ve güven yüzdesinin hem görüntü üzerinde hem listede gösterilmesi.
- Kamera veya model dosyası bulunamadığında kullanıcıya ne yapılması gerektiğini anlatan hata mesajı (bkz. *Hata Yönetimi*).

**İsteğe bağlı geliştirmeler**

- Algılanan yüzleri ayrı bir klasöre kaydetme.
- Aynı karede birden fazla yüzü işaretleme ve ayrı ayrı tanıma.
- Uygulama içinde örnek ekleme, otomatik örnek toplama, model eğitme ve kişi yönetimi ekranı.

**Ek ayrıntılar**

- Göz noktalarına göre yüz hizalama.
- Görüntü üzerindeki etiketlerde Türkçe karakterler doğru görünür (çizim .NET ile yapılır).
- Kare hızı ve işlem süresi durum çubuğunda gösterilir; görüntü işleme arka planda yapıldığından arayüz donmaz.
- Telefon fotoğraflarının döndürme bilgisi uygulanır; büyük resimler 1280 piksele küçültülerek işlenir.

## Verilerin Saklandığı Yer

Örnekler ve kaydedilen yüzler depoya değil, yalnızca bilgisayardaki kullanıcı klasörüne yazılır:

```
%LocalAppData%\YMH219-FaceRecognition\
    Ornekler\<Kişi adı>\ornek_20261127_153012_481.png   (100×100 gri, hizalanmış eğitim örnekleri)
    AlgilananYuzler\yuz_20261127_153540_1_Ayşe.png       ("Yüzleri Kaydet" ile kaydedilenler)
```

Tanıma modeli dosyaya yazılmaz; uygulama her açılışta kayıtlı örneklerden yeniden eğitir (birkaç yüz örnek için bir saniyeden kısa sürer).

## Hata Yönetimi

| Durum | Uygulamanın davranışı |
|---|---|
| Yüz algılama model dosyası yok | Hata mesajı ve kırmızı uyarı bandı (dosyanın beklendiği yol ile); görüntü gösterilir ama yüz aranmaz |
| Model dosyası bozuk | "Model yüklenemedi" mesajı; uygulama kapanmaz |
| Kamera yok, kullanımda ya da izin kapalı | "Kamera açılamadı" mesajı: kamera takılı mı, başka uygulama kullanıyor mu, gizlilik izni açık mı |
| Kamera açılıyor ama görüntü vermiyor | Açıklayıcı mesaj, kamera kapatılır |
| Kamera çalışırken çıkarıldı | "Kameradan görüntü alınamıyor" uyarısı, kamera durdurulur |
| Seçilen dosya resim değil / bozuk | "Görüntü açılamadı" mesajı |
| Karede yüz yok ("Bu Yüzü Ekle") | Bilgi mesajı; örnek eklenmez |
| Örnek toplarken karede birden çok yüz var | Örnek alınmaz, kartta uyarı yazar |
| Tek kişiyle eğitim istendi | En az iki kişi gerektiği açıklanır |
| Geçersiz kişi adı | Kurallar gösterilir (2–30 karakter; harf, rakam, boşluk, `.`, `-`, `_`) |
| Örnek veya yüz kaydedilemiyor | Ayrıntılı hata mesajı |

## Sınıf Yapısı

| Sınıf | Görevi |
|---|---|
| `IGoruntuKaynagi` / `KameraKaynagi` | Kamera sözleşmesi ve OpenCV `VideoCapture` ile yazılmış hâli |
| `IYuzIslemcisi` / `YuzIslemcisi` | Yüz işleme sözleşmesi ve algılama + hizalama + tanımayı birleştiren hâli (iş parçacığı güvenli) |
| `YuNetYuzBulucu` | `FaceDetectorYN` ile yüz algılama; kare boyutu değişince algılayıcıyı yeniler |
| `YuzHizalayici` | Göz noktalarına göre döndürme, ölçekleme, 100×100 gri kesit, histogram eşitleme |
| `LbphTaniyici` | LBPH modeli; kişi adlarını modelin sayısal etiketlerine çevirir |
| `BulunanYuz`, `TanimaSonucu`, `YuzSonucu`, `KareSonucu` | Algılama ve tanıma sonuçları; mesafe → güven yüzdesi dönüşümü |
| `OrnekDeposu`, `YuzOrnegi`, `KisiBilgisi` | Örneklerin kişi klasörlerinde saklanması, listelenmesi ve silinmesi |
| `KisiAdiKurali` | Kişi adının klasör adı olarak da güvenli olmasını denetler |
| `YuzKaydedici` | Algılanan yüzleri kenar payıyla PNG olarak kaydeder |
| `KareCizici` | Dikdörtgen, yüz noktaları ve etiketleri çizer |
| `GoruntuYardimcisi` | Resmi kilitlemeden okur, döndürme bilgisini uygular, 24 bit RGB'ye çevirip küçültür |
| `UygulamaKlasorleri` | Model ve veri klasörlerinin yolları; Türkçe karakterli yollar için OpenCV'ye güvenli kopya |
| `YuzTanimaException`, `ModelDosyasiBulunamadiException`, `KameraException` | Kullanıcıya gösterilecek hatalar |
| `YuzListesi` | Algılanan yüzleri renkli numara ve güven çubuğuyla listeleyen özel denetim |
| `AnaForm` / `KisilerFormu` | Ana pencere ve kişi yönetimi penceresi |

Arayüz, kamera ve yüz işlemeyi yalnızca `IGoruntuKaynagi` ve `IYuzIslemcisi` arayüzleri üzerinden kullanır; gerçek sınıflar `Program.cs` içinde verilir.

## Ekran Görüntüleri

![Ana pencere: kamera ve görüntü alanı, algılanan yüzler, örnek ekleme ve model kartları](screenshots/ana-ekran.png)

![Kamera bulunamadığında gösterilen hata](screenshots/kamera-hatasi.png)

![Yüz algılama model dosyası bulunamadığında gösterilen uyarı](screenshots/model-yok.png)

## Kapsam ve Gizlilik

Bu çalışma yalnızca ders kapsamında, öğrencinin kendi yüzü ve izin veren gönüllülerin yerel örnekleriyle kullanılmak üzere hazırlanmıştır. Örnekler yalnızca bilgisayardaki kullanıcı klasöründe tutulur, hiçbir yere gönderilmez ve depoya eklenmez; **Kişileri Yönet** ile istenen kişinin bütün verisi silinebilir. Uygulama kamuya açık alanlarda izinsiz kimlik takibi, gizli görüntü toplama veya kişileri uzaktan izleme amacıyla kullanılmamalıdır.

## Bilinen Sınırlamalar ve Geliştirme Notları

- LBPH basit bir yöntemdir: ışık, açı veya kamera değişince güven düşer; modelde olmayan biri kayıtlı bir kişiye benziyorsa yanlış eşleşebilir. En iyi sonuç için kişi başına farklı açılardan en az 10 örnek ve tanımayla aynı ortam önerilir.
- Güven yüzdesi LBPH mesafesinden hesaplanan bir göstergedir, gerçek bir olasılık değildir.
- YuNet çok küçük (yaklaşık 20 pikselden küçük) ya da büyük ölçüde kapalı yüzleri bulamayabilir.
- OpenCvSharp4.runtime.win yalnızca 64 bit Windows'u destekler; proje bu yüzden x64 olarak derlenir.
- Tanıma modeli diske kaydedilmez; her açılışta örneklerden yeniden eğitilir.
