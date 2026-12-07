# Nop.Plugin.Widgets.ProductQnA — Kurulum Rehberi

Bu, ürün detay sayfasında yorumların yanına "Soru-Cevap" bölümü ekleyen
başlangıç seviyesi bir nopCommerce widget plugin iskeletidir. Doğrudan
kopyala-yapıştır ile %100 derlenmesi garanti değildir — kullandığınız
nopCommerce sürümüne göre küçük API farkları olabilir (özellikle
`ToPagedListAsync`, `NopMigration` attribute imzası ve widget zone isimleri).
Aşağıdaki adımları sırayla takip edin.

## 1) Projeyi VS Code ile solution'a ekleyin

Önce `.sln` dosyasının tam olarak nerede olduğunu bulun:

```bash
find . -name "*.sln"
```

Genelde çıktı şöyle bir şey olur: `./src/nopCommerce.sln` (bazı sürümlerde `src` yok,
doğrudan kökte). O klasöre girin ve devam edin. nopCommerce'de eklentiler,
solution kökünde `Plugins` adlı bir klasörde durur (Libraries ve Presentation
ile aynı seviyede) — biz de bu klasörün altına ekleyeceğiz:

```bash
cd src   # .sln nerede ise oraya gidin

# 1. Bu plugin klasörünü nopCommerce'in kök-seviye Plugins klasörüne kopyalayın
cp -r /indirdiğiniz/yol/Nop.Plugin.Widgets.ProductQnA Plugins/

# 2. csproj'u solution'a ekleyin
dotnet sln add Plugins/Nop.Plugin.Widgets.ProductQnA/Nop.Plugin.Widgets.ProductQnA.csproj

# 3. Ana web projesine referans verin ki build sırasında dahil olsun
dotnet add Presentation/Nop.Web/Nop.Web.csproj reference Plugins/Nop.Plugin.Widgets.ProductQnA/Nop.Plugin.Widgets.ProductQnA.csproj
```

Sonra:

1. Bilgisayarınızda **.NET 6 SDK** kurulu olmalı (nopCommerce 4.50.x bunu kullanıyor).
   Kontrol etmek için:
   ```bash
   dotnet --list-sdks
   ```
   Çıktıda `6.0.x` göremiyorsanız [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)'ı kurun.
   `.csproj` dosyasındaki `TargetFramework` zaten `net6.0` olarak ayarlı, dokunmanıza gerek yok.
2. `.csproj` içindeki `ProjectReference` ve `OutputPath` yolları (`..\..\Presentation\...`)
   pluginin **kök-seviye `Plugins/` klasörü altında** olduğu varsayımıyla ayarlandı —
   yukarıdaki gibi kopyaladıysanız dokunmanıza gerek yok. Eğer farklı bir yere
   koyduysanız, `..\` sayısını klasör derinliğine göre kendiniz ayarlamanız gerekir.
3. VS Code'da klasörü açtıysanız **C# Dev Kit** veya **C#** eklentisinin kurulu
   olduğundan emin olun, aksi halde IntelliSense/derleme hataları görünmez.
4. Build için terminalden:
   ```bash
   dotnet build Presentation/Nop.Web/Nop.Web.csproj
   ```
   Başarılı olursa çıktı otomatik olarak `Presentation/Nop.Web/Plugins/Widgets.ProductQnA/`
   klasörüne düşecek (csproj'daki `OutputPath` ayarı sayesinde).

## 2) Widget zone'u doğrulayın

`ProductQnAPlugin.cs` içinde `PublicWidgetZones.ProductReviewsPageTop`
kullanıyoruz. Temanızda yorumlar farklı bir view'de render ediliyorsa
(bazı özel temalarda tab içinde ayrı partial olabilir), doğru zone adını
bulmak için proje genelinde şunu arayın:

```
grep -r "Html.Widget" Presentation/Nop.Web/Views/Catalog/
```

`ProductReviews.cshtml` içindeki `@await Html.Widget("productreviews_page_top", Model.Id)`
satırını bulup, ikinci parametre olarak gerçekten `productId` geçip
geçmediğini kontrol edin — ViewComponent'teki `additionalData` bunu bekliyor.

## 3) Build edip admin panelden yükleyin

1. Projeyi build edin. Çıktı otomatik olarak
   `Presentation/Nop.Web/Plugins/Widgets.ProductQnA/` klasörüne düşecek
   (csproj'daki OutputPath ayarı sayesinde).
2. Siteyi çalıştırın, Admin → Configuration → Local plugins.
3. "Product Q&A" pluginini bulup **Install** deyin (bu adımda migration
   çalışıp `ProductQnA_ProductQuestion` tablosu oluşacak).
4. Admin → Content management → Widgets kısmından pluginin aktif
   olduğunu ve doğru widget zone'a bağlı olduğunu teyit edin.

## 4) Admin yönetim sayfasına erişim

`/Admin/ProductQnAAdmin/List` adresinden soruları görüp cevaplayabilirsiniz.
İsterseniz Admin menüsüne kalıcı bir link eklemek için
`Nop.Web.Framework.Menu.IAdminMenuPlugin` implemente edip menu.xml'e
kayıt ekleyebilirsiniz (bu adımı isterseniz ayrıca yazabilirim).

## 5) Test senaryosu

1. Bir ürün sayfasına gidin, "Soru Gönder" ile bir soru yazın.
2. Admin panelden o soruyu bulun, cevap yazıp "Yayınla" kutusunu işaretleyip
   kaydedin.
3. Ürün sayfasını yenileyin, soru-cevap artık listede görünmeli.

## Bilinen sınırlamalar / geliştirilebilecek noktalar

- Anonim soru sorma, spam koruması (captcha), e-posta bildirimi
  (soru cevaplandığında müşteriye mail) eklenmedi — istersen bunları da
  ekleyebiliriz.
- Çoklu dil (locale resource) desteği eklenmedi, metinler şu an
  Türkçe hardcoded.
- Repository sorgularında kullanılan `ToListAsync()` / `ToPagedListAsync()`
  extension'ları nopCommerce sürümünüze göre `Nop.Data` veya
  `Nop.Core` namespace'inden gelebilir; derleme hatası alırsanız
  ilgili using'i IDE'nin önerisiyle düzeltin.
