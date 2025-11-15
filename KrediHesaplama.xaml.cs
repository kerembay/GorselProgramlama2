using System.Globalization;

namespace MobilUygulama;

public partial class KrediHesaplama : ContentPage
{
    public KrediHesaplama()
    {
        InitializeComponent();

        KrediTuruPicker.Items.Add("İhtiyaç Kredisi");
        KrediTuruPicker.Items.Add("Taşıt Kredisi");
        KrediTuruPicker.Items.Add("Konut Kredisi");

        KrediTuruPicker.SelectedIndexChanged += KrediTuruSecildi;
    }

    private void KrediTuruSecildi(object sender, EventArgs e)
    {
        if (KrediTuruPicker.SelectedIndex >= 0)
        {
            string tur = KrediTuruPicker.SelectedItem.ToString();
            SecilenKrediLabel.Text = tur;

            // Kredi türüne göre varsayılan faizler
            switch (tur)
            {
                case "İhtiyaç Kredisi":
                    FaizEntry.Text = "4.59";
                    break;

                case "Taşıt Kredisi":
                    FaizEntry.Text = "4.25";
                    break;

                case "Konut Kredisi":
                    FaizEntry.Text = "2.79";
                    break;
            }
        }
        else
        {
            SecilenKrediLabel.Text = "Seçiniz...";
        }
    }
    // Vade değiştiği zaman yeni vade değerini ekranda göstermek için
    private void VadeDegisti(object sender, ValueChangedEventArgs e)
    {
        int vade = (int)e.NewValue;
        VadeLabel.Text = vade.ToString();
    }

    private void PickerAc(object sender, EventArgs e)
    {
        KrediTuruPicker.Focus();
    }

    private void HesaplaTiklandi(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(TutarEntry.Text) ||
            string.IsNullOrEmpty(FaizEntry.Text) ||
            KrediTuruPicker.SelectedIndex == -1)
        {
            DisplayAlert("Eksik Bilgi", "Lütfen kredi türünü seçin, tutarı ve faiz oranını girin.", "Tamam");
            return;
        }

        try
        {
            double tutar = Convert.ToDouble(TutarEntry.Text, CultureInfo.InvariantCulture);
            double netFaiz = Convert.ToDouble(FaizEntry.Text, CultureInfo.InvariantCulture) / 100;
            int vade = (int)VadeSlider.Value;

            string tur = KrediTuruPicker.SelectedItem?.ToString() ?? "";

            double kkdf = 0, bsmv = 0;

            if (tur == "İhtiyaç Kredisi")
            {
                kkdf = 0.15; bsmv = 0.10;
            }
            else if (tur == "Taşıt Kredisi")
            {
                kkdf = 0.15; bsmv = 0.05;
            }
            else if (tur == "Konut Kredisi")
            {
                kkdf = 0; bsmv = 0; 
            }

            // Bankaya uygun brüt faiz
            double brutFaiz = netFaiz * (1 + kkdf + bsmv);

            // (1 + faiz)^vade
            double power = Math.Pow(1 + brutFaiz, vade);

            // Taksit formülü
            double taksit = (tutar * brutFaiz * power) / (power - 1);

            double toplamOdeme = taksit * vade;

            SonucTaksit.Text = $"{taksit:N2} ₺";
            SonucToplam.Text = $"{toplamOdeme:N2} ₺";
        }
        catch
        {
            DisplayAlert("Hata", "Lütfen geçerli sayısal değerler giriniz.", "Tamam");
        }
    }
}
