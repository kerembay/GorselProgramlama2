namespace MobilUygulama;

public partial class RenkSecme : ContentPage
{
    public RenkSecme()
    {
        InitializeComponent();
        // Sayfa açıldığında rengi oluşturması için bu metodu çağırıyorum.
        RengiGuncelle();
    }

    // Sliderlardan herhangi biri oynatıldığında bu metot çalışıyor.
    private void RenkDegisti(object sender, ValueChangedEventArgs e)
    {
        RengiGuncelle();
    }

    private void RengiGuncelle()
    {
        // Slider değerleri ondalıklı geliyor, tam sayıya çeviriyorum.
        int r = (int)SliderRed.Value;
        int g = (int)SliderGreen.Value;
        int b = (int)SliderBlue.Value;

        // Sliderların yanındaki sayıları güncelliyorum.
        LblRed.Text = r.ToString();
        LblGreen.Text = g.ToString();
        LblBlue.Text = b.ToString();

        // Yeni rengi oluşturma
        Color yeniRenk = Color.FromRgb(r, g, b);

        // Sayfanın arka plan rengini değiştirme
        this.BackgroundColor = yeniRenk;

        // Hex kodunu ekrana yazdırmak için
        LblHex.Text = yeniRenk.ToHex();
    }

    // Rastgele butonuna basınca çalışıyor.
    private void RastgeleTiklandi(object sender, EventArgs e)
    {
        Random rnd = new Random();
        // Rastgele değerler atıyorum, sliderlar değişince renk otomatik güncelleniyor.
        SliderRed.Value = rnd.Next(0, 256);
        SliderGreen.Value = rnd.Next(0, 256);
        SliderBlue.Value = rnd.Next(0, 256);
    }

    
    private async void KopyalaTiklandi(object sender, EventArgs e)
    {
        string renk_kodu = LblHex.Text;

        
        await Clipboard.SetTextAsync(renk_kodu);

        // Kullanıcıya gösterme kısmı
        await DisplayAlert("Kopyalandı", $"{renk_kodu}", "OK");
    }
}