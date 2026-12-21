# Yaprak Sarma Savunması

UFO istilasına karşı yaprak sarma fırlattığın, tarayıcıda çalışan bir uzay oyunu. 20 UFO'yu imha et ve üç canını koru.

## Oynama

- `W`, `A`, `S`, `D` veya ok tuşlarıyla uçağı hareket ettir.
- `Space` tuşuna basılı tut veya fareye tıkla; mobilde ekrandaki tuşları kullan.
- Lazerlerden kaç ve 20 UFO'yu imha et.

## Site adını özelleştir

Ana sayfadaki "Site adını kendin belirle" alanına istediğin adı yaz. Önizleme ve üst başlık anında güncellenir; **Kaydet** seçimi bu tarayıcıya saklar, **Önerilene dön** ise "Yaprak Sarma Defender" adını geri yükler.

## Windows uygulaması

Windows 10/11 için kurulum dosyasını [GitHub Releases sayfasından indir](https://github.com/fehmicecen40-bit/enderun-studentgame-online/releases/latest). Kurulum kullanıcı hesabına yapılır; yönetici izni gerekmez. Microsoft Edge WebView2 Runtime yoksa kurulum programı Microsoft'un resmi yükleyicisini başlatır.

Oyun motoru uygulamaya dahil olduğundan oyun için ayrıca internet bağlantısı gerekmez. Oyunun şifre ekranı herkese açık sürümde basit istemci tarafı kontroldür; güvenli erişim kontrolü değildir.

Kurulum sonrasında uygulama, Başlat menüsündeki kısayoldan açılabilir. Kaldırmak için aynı menüdeki "Oyunu Kaldır" kısayolunu kullan.

## Canlı sürüm

GitHub Pages: https://fehmicecen40-bit.github.io/enderun-studentgame-online/

## Windows uygulamasını derleme

Windows ve .NET Framework 4.x C# derleyicisi olan bir makinede `windows\build.ps1` çalıştır. Script, oyun motorunu ve WebView2 paketini indirip tek dosyalı `windows\dist\YaprakSarmaKur.exe` kurulum programını üretir. Bu üçüncü taraf indirmeler lisanslarıyla birlikte kurulum paketine eklenir.

## Şifre ekranı hakkında

GitHub Pages statik barındırma sunar. Bu nedenle oyun şifresi ekranı yalnızca basit bir istemci tarafı engelidir; gerçek erişim kontrolü veya gizli içerik koruması sağlamaz. Hassas ya da başka yerlerde kullanılan bir şifreyi bu sitede kullanma.
