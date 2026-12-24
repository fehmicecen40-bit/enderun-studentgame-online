# Yaprak Sarma Savunması

UFO istilasına karşı yaprak sarma fırlattığın, tarayıcıda çalışan bir uzay oyunu. 20 UFO'yu imha et ve üç canını koru.

Kısa görünür site etiketi: `enderun-oyun`. Bu bir domain veya yayına alınmış adres değildir.

## Oynama

- `W`, `A`, `S`, `D` veya ok tuşlarıyla uçağı hareket ettir.
- `Space` tuşuna basılı tut veya fareye tıkla; mobilde ekrandaki tuşları kullan.
- Lazerlerden kaç ve 20 UFO'yu imha et.

## Site adını özelleştir

Ana sayfadaki "Site adını kendin belirle" alanına istediğin adı yaz. Önizleme ve üst başlık anında güncellenir; **Kaydet** seçimi bu tarayıcıya saklar, **Önerilene dön** ise "Yaprak Sarma Defender" adını geri yükler.

## Windows uygulaması

Windows 10/11 için kurulum dosyasını [GitHub Releases sayfasından indir](https://github.com/fehmicecen40-bit/enderun-studentgame-online/releases/latest). Kurulum kullanıcı hesabına yapılır; yönetici izni gerekmez. Microsoft Edge WebView2 Runtime yoksa kurulum programı Microsoft'un resmi yükleyicisini başlatır.

Oyun motoru uygulamaya dahil olduğundan oyun için ayrıca internet bağlantısı gerekmez. Oyun doğrudan açılır; oyuncu başlangıç sayfasındaki oyuna başla düğmesiyle oyunu başlatabilir.

Kurulum sonrasında uygulama, Başlat menüsündeki kısayoldan açılabilir. Kaldırmak için aynı menüdeki "Oyunu Kaldır" kısayolunu kullan.

## Canlı sürüm

GitHub Pages: https://fehmicecen40-bit.github.io/enderun-studentgame-online/

## Windows uygulamasını derleme

Windows ve .NET Framework 4.x C# derleyicisi olan bir makinede `windows\build.ps1` çalıştır. Script, oyun motorunu ve WebView2 paketini indirip tek dosyalı `windows\dist\YaprakSarmaKur.exe` kurulum programını üretir. Bu üçüncü taraf indirmeler lisanslarıyla birlikte kurulum paketine eklenir.
## Nokta

Nokta, mevcut ana sayfaya dokunmadan `/noktaapp/` altında yayımlanacak yerel sohbet uygulamasıdır. Uygulama herkese açık web adresinden açılabilir; sohbet adları ve mesajlar yalnızca onları yazan cihazın tarayıcısında kalır. Başka kişilere iletilmez ve cihazlar arasında eşitlenmez.

Node.js 18 veya üzeri kurulu olmalıdır. Bağımlılıkları yükleyip yerel statik siteyi başlat:

```sh
npm install
npm start
```

Ardından `http://127.0.0.1:3000/noktaapp/` adresini aç. Yerel sunucu yalnızca statik dosyaları sunar; mesaj API'si yoktur. GitHub Pages dağıtımında ana sayfa korunur ve Nokta `https://fehmicecen40-bit.github.io/enderun-studentgame-online/noktaapp/` adresinde yayımlanır. Depodaki özel alan adı `enderun-studentgame-online.com` DNS'i şu anda çözümlenemediği için doğrulanmış paylaşım adresi GitHub Pages adresidir.

Ad ve kullanıcı adı uygulama profilinde gösterilir. Ayarlar'dan dokuz harf/rakamlı hesap kodunu kendin seçebilir veya üretebilirsin. Kullanılmış kodlar bu tarayıcıda tekrar seçilemez; kod ve profil yalnızca bu cihazda saklanır. "Başkasının kodu" alanı dokuz karakterli biçimi kontrol eder, ancak GitHub Pages kullanıcılar arasında arama yapamaz. Bu sürümde kodlar küresel olarak benzersiz değildir ve sohbet başlatmaz.

Ayarlardaki site adı ekranın sol üstünde ve tarayıcı sekmesinin başlığında gösterilir.

Sohbet sayfasındaki QR düğmesi herkese açık Nokta web adresini kodlar; telefondan tarayarak siteyi açabilirsin. QR üreticisi yerel olarak sunulur.

Sohbetlerini başka cihaza taşımak için Ayarlar'dan şifreli aktarım dosyası indirip diğer cihazda içe aktar; iki cihazda da aynı 3 haneli aktarım kodunu gir. Kod normal kullanımda veya girişte kullanılmaz ve sunucuya gönderilmez. Üç hane zayıf olduğundan aktarım dosyasını özel ve güvenli tut; içe aktarma mevcut yerel sohbetleri değiştirir. Otomatik eşitleme yoktur.

Uygulamadaki gruplar şu an yereldir; üye adları ve mesajlar başka cihazlara gönderilmez. Görüntülü arama düğmesi yalnızca bu cihazın kamera/mikrofon önizlemesini açar. Gerçek grup sohbeti ve cihazlar arası arama için kullanıcı tarafından işletilen, herkese açık HTTPS sunucusu gerekir; GitHub Pages yalnızca ücretsiz statik site barındırır ve kullanıcıya ait bir sohbet sunucusu değildir.

Emoji arayüzü [emoji-picker-element](https://github.com/nolanlawson/emoji-picker-element) ve [emoji-picker-element-data](https://github.com/nolanlawson/emoji-picker-element-data) kullanır. İlgili Apache-2.0 lisansları `noktaapp/vendor/` içinde tutulur.
