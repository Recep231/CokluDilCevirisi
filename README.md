# Çoklu Dil Çevirisi - C# WinForms Uygulaması

Modern ve kullanıcı dostu bir çoklu dil çevirisi masaüstü uygulaması.

## Özellikler

- 🌍 25+ dil desteği
- 🔄 Otomatik dil algılama
- ⚡ Hızlı ve kolay çeviri
- 📋 Panoya kopyalama özelliği
- 🎨 Modern ve temiz arayüz
- 🔁 Dil değiştirme (swap) özelliği

## Desteklenen Diller

Türkçe, İngilizce, İspanyolca, Fransızca, Almanca, İtalyanca, Portekizce, Rusça, Japonca, Korece, Çince, Arapça, Hintçe ve daha fazlası...

## Gereksinimler

- .NET 6.0 veya üzeri
- Windows işletim sistemi
- İnternet bağlantısı (çeviri API'si için)

## Kurulum

1. Projeyi klonlayın veya indirin
2. Terminal'de proje klasörüne gidin:
   ```bash
   cd "Coklu Dil Cevirisi"
   ```
3. Projeyi derleyin:
   ```bash
   dotnet build
   ```
4. Uygulamayı çalıştırın:
   ```bash
   dotnet run
   ```

## Kullanım

1. Kaynak dili seçin (varsayılan: Türkçe)
2. Hedef dili seçin (varsayılan: İngilizce)
3. Çevrilecek metni girin
4. "Çevir" butonuna tıklayın
5. Çevrilen metni görüntüleyin ve gerekirse "Kopyala" butonu ile panoya kopyalayın

## Özellikler Detayı

- **Dil Değiştirme**: "⇄ Değiştir" butonu ile kaynak ve hedef dilleri hızlıca değiştirebilirsiniz
- **Temizle**: Tüm metinleri temizlemek için "Temizle" butonunu kullanın
- **Kopyala**: Çevrilen metni panoya kopyalamak için "Kopyala" butonunu kullanın

## Teknik Detaylar

- **Framework**: .NET 6.0
- **UI Framework**: Windows Forms
- **Çeviri API**: LibreTranslate (ücretsiz ve açık kaynak)
- **JSON Kütüphanesi**: Newtonsoft.Json

## Notlar

- Uygulama internet bağlantısı gerektirir
- Çeviri kalitesi kullanılan API'ye bağlıdır
- Büyük metinler için çeviri süresi artabilir

## Lisans

Bu proje eğitim amaçlıdır.

