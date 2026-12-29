using System;

namespace KarakterHavuzu
{
    /// <summary>
    /// Tüm karakterlerin miras alacağı ANA SINIF (Base Class).
    /// </summary>
    public abstract class Karakter
    {
        public string Ad { get; protected set; }
        public string SinifAdi { get; protected set; }
        public int MaksimumCan { get; protected set; }
        public int TemelGuc { get; protected set; }
        public string RenkKodu { get; protected set; }
        public string Simge { get; protected set; }
        public string Aciklama { get; protected set; }

        protected static readonly Random Rastgele = new Random();

        protected Karakter(string ad, string sinifAdi, int maksimumCan, int temelGuc, string renkKodu, string simge, string aciklama)
        {
            Ad = ad;
            SinifAdi = sinifAdi;
            MaksimumCan = maksimumCan;
            TemelGuc = temelGuc;
            RenkKodu = renkKodu;
            Simge = simge;
            Aciklama = aciklama;
        }

        /// <summary>
        /// Her alt sınıfın kendi saldırı gücünü belirlediği soyut metot.
        /// </summary>
        public abstract int Saldir();
    }
}
