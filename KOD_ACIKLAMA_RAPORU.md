# Kod Aciklama Raporu

Bu rapor, `C:\Users\Emre\Desktop\graph-tree-algorithms` altindaki WinForms projesinin hangi dosyada ne yaptigini, algoritmalarin nasil aktigini ve ekranlarin veri yapilariyla nasil baglandigini aciklamak icin hazirlandi.

## 1. Projenin genel amaci

Bu proje birden fazla algoritma odevi senaryosunu tek bir Windows Forms uygulamasi icinde topluyor:

- Soru 1: Binary Search Tree islemleri
- Soru 2: Red-Black Tree islemleri
- Soru 3: Priority Queue ile tren olay yonetimi
- Soru 4: Weighted Graph uzerinde rota planlama
- Soru 11: Graph uzerinde kritik dugum analizi

Uygulama acildiginda ana menu gelir. Kullanici buradan istedigi sorunun ekranini acabilir.

## 2. Uygulama akisinin buyuk resmi

Calisma akisi su sekildedir:

1. `Program.cs` WinForms uygulamasini baslatir.
2. `MainForm.cs` ana menuyu olusturur.
3. Kullanici bir soru butonuna basinca ilgili form acilir.
4. Ilgili form kendi veri yapisini olusturur ya da hazirlar.
5. Kullanici butonlara bastikca algoritma metotlari calisir.
6. Sonuclar hem metin kutularinda hem de cizim panelinde gorsellestirilir.

## 3. Dosya bazli aciklama

### `AlgoritmaOdevleriWinForms/Program.cs`

Bu dosya uygulamanin giris noktasi.

- `ApplicationConfiguration.Initialize()`:
  WinForms ortam ayarlarini baslatir.
- `Application.Run(new MainForm())`:
  Uygulamayi `MainForm` ile baslatir.

Bu dosyada is mantigi yoktur; sadece uygulama baslatma gorevi vardir.

### `AlgoritmaOdevleriWinForms/MainForm.cs`

Bu dosya ana menudur.

Ne yapar:

- Form boyutunu ve basligini ayarlar.
- Bir baslik etiketi olusturur.
- Bes satirlik bir `TableLayoutPanel` kurar.
- Her satira bir soru butonu koyar.
- Her buton tiklandiginda ilgili soru formunu `ShowDialog(this)` ile acar.

Neden onemli:

- Tum senaryolara tek bir merkezden erisim saglar.
- Diger formlar arasinda dogrudan gecis yerine kontrollu bir acilis sunar.

### `AlgoritmaOdevleriWinForms/CanvasPanel.cs`

Bu dosya cizim icin ozel panel sinifidir.

Ne yapar:

- `DoubleBuffered = true` ile flicker azaltir.
- `ResizeRedraw = true` ile boyut degisince yeniden cizim yaptirir.
- `BackColor = Color.White` ile ortak zemin belirler.

Neden onemli:

- BST, Red-Black Tree ve graph cizimleri daha akici gorunur.

### `AlgoritmaOdevleriWinForms/BinarySearchTree.cs`

Bu dosya klasik Binary Search Tree uygulamasidir.

Icindeki yapilar:

- `BstNode`:
  Tek bir dugumu temsil eder.
  `Value`, `Left`, `Right` alanlari vardir.
- `BinarySearchTree`:
  Tum agacin yonetildigi siniftir.

Ana metotlar:

- `Insert(int value)`:
  Recursive yardimci ile uygun yere ekleme yapar.
- `Contains(int value)`:
  Iteratif arama yapar.
- `Delete(int value)`:
  3 temel silme durumunu yonetir.
- `Preorder()`, `Inorder()`, `Postorder()`:
  Dolasim sonuclarini liste olarak dondurur.

Silme mantigi:

1. Dugum bulunur.
2. Sol cocuk yoksa sag cocuk yukari alinir.
3. Sag cocuk yoksa sol cocuk yukari alinir.
4. Iki cocuk varsa sag alt agactaki minimum dugum bulunur.
5. Silinen dugumun degeri bu minimum dugumle degistirilir.
6. Minimum dugum eski yerinden tekrar silinir.

Inorder neden onemli:

- BST'de `Inorder` sonucu her zaman kucukten buyuge sirali gelir.
- Form ekraninda ekleme ve silme sonrasi hizli kontrol icin bu sonuc gosterilir.

### `AlgoritmaOdevleriWinForms/RedBlackTree.cs`

Bu dosya dengeli bir arama agaci olan Red-Black Tree'yi uygular.

Icindeki yapilar:

- `NodeColor`:
  Dugum rengi `Red` veya `Black`.
- `RedBlackNode`:
  Dugumun degeri, rengi, cocuklari ve ebeveyni.
- `RedBlackTree`:
  Agacin tamamini yoneten sinif.

Temel fikir:

- BST mantigi korunur.
- Ama her dugumun rengi vardir.
- Ekleme ve silmeden sonra rotasyon ve renklendirme ile denge korunur.

Onemli alanlar:

- `Nil`:
  Gercek `null` yerine kullanilan sentinel dugum.
  Bu sayede kodda surekli `null` kontrolu yapmak gerekmez.
- `Root`:
  Agacin koku.

Ana metotlar:

- `Insert(int value)`:
  BST mantigiyla ekleme yapar, sonra `FixInsert`.
- `Delete(int value)`:
  Uygun silme mantigini calistirir, sonra gerekirse `FixDelete`.
- `RotateLeft`, `RotateRight`:
  Agacin seklini degistirerek dengeyi korur.
- `FixInsert`:
  Arka arkaya kirmizi dugum gibi ihlalleri duzeltir.
- `FixDelete`:
  Siyah yukseklik dengesini geri kurar.

`FixInsert` mantigi:

1. Yeni dugum genelde kirmizi eklenir.
2. Ebeveyn de kirmiziysa kural bozulur.
3. Amcanin rengine gore:
   ya sadece renkler degisir
   ya da rotasyon yapilir.
4. En sonda kok siyah yapilir.

`FixDelete` mantigi:

1. Siyah dugum silinince denge bozulabilir.
2. Kardesin rengine ve cocuk renklerine bakilir.
3. Gerekirse renklendirme ve rotasyonlarla siyah yukseklik dengelenir.

Bu dosya projenin en algoritmik ve en teknik parcasidir.

### `AlgoritmaOdevleriWinForms/GraphModels.cs`

Bu dosya graph tabanli senaryolarin ortak altyapisidir.

Kayit tipleri:

- `GraphNode`:
  Dugumun kimligi, gorunen adi ve ekrandaki konumu.
- `GraphEdge`:
  Iki dugum arasi baglanti ve agirlik.
- `PathResult`:
  En kisa yol sonucu.

Ana sinif:

- `WeightedGraph`

Ne yapar:

- Dugum ekler.
- Cift yonlu kenar ekler.
- En kisa yol bulur.
- Kritik dugumleri bulur.

#### `GetShortestPath`

Bu metot Dijkstra benzeri bir yaklasim uygular.

Kullandigi yapilar:

- `distances`:
  Baslangictan her dugume bilinen en iyi mesafe.
- `previous`:
  Her dugume hangi onceki dugumden gelindigi.
- `PriorityQueue<int, double>`:
  Siradaki en iyi adayi secmek icin.

Akis:

1. Tum mesafeler sonsuz baslatilir.
2. Baslangic dugumu 0 mesafeyle kuyruga konur.
3. Kuyruktan dugum cekilir.
4. Komsular icin daha iyi yol bulunursa mesafe guncellenir.
5. Hedefe ulasildiginda yol `previous` sozlugu ile geriye dogru kurulur.

#### `FindArticulationPoints`

Bu metot graph icindeki kritik dugumleri bulur.

Kritik dugum nedir:

- O dugum silinirse graph daha fazla bagimsiz parcaya ayrilir.

Kullandigi fikir:

- DFS kesif zamani
- `low` degeri
- ebeveyn iliskisi

Temel kararlar:

- Kok dugumun kritik olmasi icin birden fazla DFS cocugu olmalidir.
- Kok olmayan bir dugum icin, cocugunun `low` degeri kendi `discovery` degerine donemiyorsa kritik sayilir.

### `AlgoritmaOdevleriWinForms/Question1Form.cs`

Bu ekran BST gorsellestirmesidir.

Arayuz bilesenleri:

- `_valueTextBox`: kullanici sayi girer
- `_outputTextBox`: dolasim sonucu yazilir
- `_statusLabel`: son islem sonucu
- `_canvas`: agacin cizildigi alan
- `_highlightValue`: aramada bulunan dugumu isaretlemek icin

Butonlar:

- `Ekle`
- `Sil`
- `Ara`
- `Preorder`
- `Inorder`
- `Postorder`
- `Temizle`

Ana akis:

1. Kullanici deger girer.
2. Butona basar.
3. Form once `TryReadValue` ile girisi dogrular.
4. Sonra `_tree` uzerinde ilgili metodu cagirir.
5. Sonuc ekrana yazilir.
6. `_canvas.Invalidate()` ile cizim yenilenir.

Cizim mantigi:

- Kokten baslar.
- Her dugume yatayda bir alan ayrilir.
- Dugum alanin ortasina yerlestirilir.
- Sol alt agac sol yarida, sag alt agac sag yarida cizilir.
- Aranan dugum bulunduysa altin rengiyle boyanir.

### `AlgoritmaOdevleriWinForms/Question2Form.cs`

Bu ekran Red-Black Tree gorsellestirmesidir.

`Question1Form` ile benzer calisir, fakat farklari vardir:

- Veri yapisi `BinarySearchTree` degil `RedBlackTree`'dir.
- Dugum renkleri gercek RB renkleriyle cizilir.
- Sentinel `Nil` dugumu bosluk anlamina gelir.
- Arama sonucu bulunan dugum altin kenarlikla vurgulanir.

Cizimde:

- Kirmizi dugumler `IndianRed`
- Siyah dugumler `Black`
- Yazi `White`

Bu form sayesinde kullanici:

- Ekleme sonrasi rotasyon/dengelenme sonucunu gorsel olarak izleyebilir.
- Duz BST ile dengeli BST farkini gozlemleyebilir.

### `AlgoritmaOdevleriWinForms/Question3Form.cs`

Bu ekran priority queue kullanan tren olay yonetimidir.

Temel amac:

- Tren olaylarini saat sirasina gore islemek.

Kritik yapilar:

- `_queue`:
  Olaylari oncelige gore tutar.
- `_activeEvents`:
  Gercekten hala aktif olan olaylari tutar.

Neden iki yapi var:

- `PriorityQueue` icinden rastgele silme kolay degildir.
- Bu yuzden aktif olan olaylar ayrica sozlukte tutulur.
- Kuyruktan peek/dequeue yaparken aktif olmayan eski kayitlar atilir.

Ana metotlar:

- `AddEvent`:
  Yeni tren olayi olusturur ve kuyruga ekler.
- `PeekNextEvent`:
  Siradaki aktif olayi gosterir.
- `ProcessNextEvent`:
  Siradaki aktif olayi isler ve cikarir.
- `RefreshSchedule`:
  Bekleyen olaylari liste kutusuna yeniden dizer.
- `AppendLog`:
  Zaman damgali log ekler.

Oncelik nasil hesaplaniyor:

- `priority = time.Hour * 60 + time.Minute`
- Yani daha erken saat daha kucuk sayi, daha yuksek oncelik demektir.

### `AlgoritmaOdevleriWinForms/Question4Form.cs`

Bu ekran agirlikli graph uzerinde teslimat rota planlamasi yapar.

Temel fikir:

- Sabit bir yol agi vardir.
- Rastgele siparis dugumleri secilir.
- 4 arac bu siparisleri paylasir.
- Her adimda arac kendine en yakin atanmamis hedefi alir.

Bu bir:

- acgozlu (greedy) dagitim yaklasimidir
- tam optimum garanti etmez
- ama mantigi kolay izlenir ve gorseldir

Ana alanlar:

- `_graph`:
  Yol agi.
- `_todayOrders`:
  Bugun siparis gelen dugumler.
- `_routes`:
  Her aracin gittigi yol.
- `_routeColors`:
  Cizim renkleri.

Ana metotlar:

- `BuildGraph`:
  Dugumleri ve baglantilari kurar.
- `AddEdge`:
  Ekran koordinatlari arasindan dogrusal mesafe hesaplar.
- `GenerateOrders`:
  Rastgele siparis noktasi secer.
- `CalculateRoutes`:
  4 arac icin yakin hedef atamasi yapar.
- `BuildRouteSummary`:
  Metin raporu uretir.
- `CanvasOnPaint`:
  Yol altyapisini, secilen siparisleri ve arac rotalarini cizer.

Rota hesaplama mantigi:

1. 4 arac Merkez'de baslar.
2. Atanmamis siparisler kumesi tutulur.
3. Her turde her arac icin en yakin aday bulunur.
4. Aday rota araca eklenir.
5. Siparis atanmamislar kumesinden cikar.
6. Tum siparisler bitince araclar Merkez'e dondurulur.

Icindeki `VehicleRoute` sinifi:

- aracin mevcut konumunu
- toplam mesafesini
- gectigi duraklari
- cizilecek yol segmentlerini
  saklar

### `AlgoritmaOdevleriWinForms/Question11Form.cs`

Bu ekran ag guvenligi senaryosunda kritik dugum analizi yapar.

Amaç:

- Grafin baglantisini bozan kritik cihazlari bulmak.

Ornek cihazlar:

- `FW`
- `RTR`
- `SW1`
- `DB`
- `SW2`
- `WEB`
- `APP`
- `IDS`
- `LOG`
- `SOC`

Ana akis:

1. Form acilinca ornek ag topolojisi kurulur.
2. Kullanici "Kritik Dugumleri Bul" butonuna basar.
3. `_graph.FindArticulationPoints()` calisir.
4. Kritik dugumler kirmiziya yakin renkle vurgulanir.
5. Sonuc metin kutusuna yazilir.

Graf tasarimi neden boyle:

- Bazi bolgelerde ucgen/dongu vardir.
- Bazi bolgelerde tek kopru baglantilar vardir.
- Bu sayede articulation point mantigi net gorulur.

## 4. Ekranlar ile algoritmalarin eslesmesi

- `Question1Form` -> `BinarySearchTree`
- `Question2Form` -> `RedBlackTree`
- `Question3Form` -> `PriorityQueue`
- `Question4Form` -> `WeightedGraph.GetShortestPath`
- `Question11Form` -> `WeightedGraph.FindArticulationPoints`

## 5. Onemli tasarim tercihleri

### Ortak cizim paneli kullanimi

`CanvasPanel` ayri bir sinif yapilarak tum cizim ekranlarinda ayni gorsel davranis korunmus.

### Graph altyapisinin ortaklastirilmasi

`Question4Form` ve `Question11Form` farkli senaryolar olsa da ayni `WeightedGraph` altyapisini kullaniyor. Bu tekrarli kodu azaltir.

### Arayuz ve is mantiginin ayrimi

Formlar kullanici etkilesimini ve gorsellestirmeyi yonetiyor.
Asil algoritmalar ise ayri siniflarda duruyor:

- `BinarySearchTree`
- `RedBlackTree`
- `WeightedGraph`

Bu ayrim kodu anlamayi ve gelistirmeyi kolaylastirir.

## 6. Yorum ekleme yaklasimi

Kaynak dosyalara eklenen yorumlar 4 seviyede duzenlendi:

- sinif ne ise yariyor
- alan neyi tutuyor
- metot hangi isi yapiyor
- kritik satir ya da blok neden gerekli

Boylece dosyalari acan biri sadece kodu degil, kodun niyetini de okuyabilir.

## 7. Bilerek yorumlanmayan dosyalar

Asagidaki dosyalar derleme veya editor tarafindan uretilir, bu yuzden ana rapora dahil edilmedi:

- `.vs/`
- `obj/`

Bu dosyalar uygulamanin asil algoritmik mantigini temsil etmez.

## 8. Sonuc

Bu proje, veri yapilari ve graph algoritmalarini gorsel olarak anlatmak icin guzel bir egitsel paket halinde tasarlanmis.

En kritik ogrenme noktalari:

- BST ve Red-Black Tree farki
- Priority Queue ile zamanlama
- Graph uzerinde shortest path kullanimi
- Graph uzerinde articulation point analizi

Kod icine eklenen yorumlar ve bu rapor birlikte okundugunda, proje hem satir bazinda hem de mimari bazda daha rahat takip edilebilir hale gelir.
