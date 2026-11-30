# YMH219-FlappyBird

Kuşun engeller arasındaki boşluklardan geçmesini sağlayan, C# ile çizilen basit bir masaüstü oyunu.

## Kullanılan teknolojiler ve NuGet paketleri

C# ve .NET 8 (`net8.0-windows`). Windows Forms ve System.Drawing. Harici NuGet paketi kullanılmaz.

## Kurulum ve çalıştırma

Windows x64 ve Windows masaüstü projelerini destekleyen .NET SDK gerekir.
Proje klasöründe aşağıdaki komutu çalıştırın veya `.csproj` dosyasını Visual Studio'da açıp F5'e basın.

```powershell
dotnet run --project YMH219-FlappyBird.csproj
```

Space ile zıplayın. Oyun sona erdiğinde **Yeni oyun** ile yeniden başlayın.

## Temel özellikler

Yerçekimi ve zıplama, hareketli engeller, çarpışma, skor ve yeniden başlatma.

## Nesne tabanlı tasarım

`Bird` konum ve düşüş hızını, `Pipe` engel konumu ve geçiş durumunu, `GameForm` zamanlayıcıyı, kullanıcı girişini ve çizimi yönetir. Oyun durumu bellekte tutulur.

## Ekran görüntüleri

![Oyun sırasında kuş ve engeller](screenshots/01-oyun.png)

![Oyun sonu ve yeniden başlatma düğmesi](screenshots/02-oyun-sonu.png)

## Bilinen sınırlamalar ve geliştirme notları

Windows x64 üzerinde Release derlemesi 0 uyarı ve 0 hatayla tamamlandı.

Pencere açılışı, Space ile yükselme, yere temasla oyun sonu ve yeniden başlatma doğrulandı. Engel geçişiyle skor artışı ayrıca doğrulanmadı. Skor oturum sonunda saklanmaz. Düğme odaktayken Space zıplama girdisi olarak ele alınır.

## Öğrenci bilgileri

- Adı ve soyadı: Feyza Sağman
- Öğrenci numarası: 230541123
