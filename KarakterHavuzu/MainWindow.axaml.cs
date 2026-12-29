using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace KarakterHavuzu;

public partial class MainWindow : Window
{
    // Havuzda oluşturulan karakterler (Polimorfizm: Hepsi Karakter tipinde)
    private readonly Savasci savasci = new Savasci("Demir Şövalye");
    private readonly Buyucu buyucu = new Buyucu("Ateş Büyücüsü");
    private readonly Okcu okcu = new Okcu("Orman Okçusu");

    private Karakter seciliKarakter;

    public MainWindow()
    {
        InitializeComponent();
        seciliKarakter = savasci;
        ArayuzuGuncelle(seciliKarakter);
    }

    private void KarakterSec_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string tag)
        {
            seciliKarakter = tag switch
            {
                "Buyucu" => buyucu,
                "Okcu"   => okcu,
                _        => savasci
            };
            ArayuzuGuncelle(seciliKarakter);
        }
    }

    private void ArayuzuGuncelle(Karakter k)
    {
        TxtSimge.Text = k.Simge;
        TxtSinifAdi.Text = k.SinifAdi;
        TxtAltBaslik.Text = k.Ad;
        TxtAciklama.Text = k.Aciklama;

        TxtCanDegeri.Text = $"{k.MaksimumCan} HP";
        PbCan.Value = k.MaksimumCan;

        TxtGucDegeri.Text = $"{k.TemelGuc} Güç";
        PbGuc.Value = k.TemelGuc;

        BrdSimge.Background = Brush.Parse(k.RenkKodu);
        TxtSaldiriSonucu.Text = $"{k.SinifAdi} seçildi. Saldırı testi için butona basabilirsin.";
    }

    private void SaldiriTesti_Click(object? sender, RoutedEventArgs e)
    {
        int hasar = seciliKarakter.Saldir();
        TxtSaldiriSonucu.Text = $"{seciliKarakter.SinifAdi} Saldir() çalıştı -> {hasar} hasar üretti!";
    }

    private void SecimiOnayla_Click(object? sender, RoutedEventArgs e)
    {
        TxtSaldiriSonucu.Text = $"✔ Seçim Onaylandı: {seciliKarakter.Ad} ({seciliKarakter.SinifAdi}) havuzdan seçildi!";
    }
}
