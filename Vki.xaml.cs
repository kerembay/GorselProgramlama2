using System.Globalization;

namespace MobilUygulama;

public partial class Vki : ContentPage
{
    public Vki()
    {
        InitializeComponent();
        Hesapla(); // Uygulamanın ilk açıldığında da hesaplama yapabilmesi için .
    }

    // Sliderlardan herhangi biri (Kilo veya Boy) değişince bu fonksiyon çalışıyor.
    
    private void DegerDegisti(object sender, ValueChangedEventArgs e)
    {
        // Sliderdaki değerleri ekranda göstermek için.
        // "F0" kullanarak küsuratları ekranda göstermiyorum.
        LblKilo.Text = SliderKilo.Value.ToString("F0");
        LblBoy.Text = SliderBoy.Value.ToString("F0");

        // Değer her değiştiğinde hesaplamayı tekrar yapıyor.
        Hesapla();
    }

    private void Hesapla()
    {
        // Slider değerlerini alıyorum.
        double kilo = SliderKilo.Value;
        double boyMetre = SliderBoy.Value / 100.0; // Boyu cm'den metreye çeviriyorum.

        // VKİ formülü: Kilo / (Boy * Boy)
        double vki = kilo / (boyMetre * boyMetre);

        // Sonucu virgülden sonra 2 basamak olacak şekilde yazdırıyorum.
        LblSonuc.Text = vki.ToString("N2", CultureInfo.InvariantCulture);

        // Vki değerlerini tabloya göre  if-else ile kontrol ediyorum.
        string durum = "";
        if (vki < 16) durum = "İleri Düzey Zayıf";
        else if (vki < 17) durum = "Orta Düzey Zayıf";
        else if (vki < 18.5) durum = "Hafif Zayıf";
        else if (vki < 25) durum = "Normal";
        else if (vki < 30) durum = "Fazla Kilolu";
        else if (vki < 35) durum = "1. Derece Obez";
        else if (vki < 40) durum = "2. Derece Obez";
        else durum = "3. Derece Obez(Morbid)";

        LblDurum.Text = durum;

        // Görsellik olsun diye duruma göre yazı rengini değiştiriyorum.
        if (vki >= 18.5 && vki < 25) LblDurum.TextColor = Colors.Green;
        else if (vki >= 30) LblDurum.TextColor = Colors.Red;
        else LblDurum.TextColor = Color.FromHex("#1565C0");
    }
}