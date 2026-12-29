namespace KarakterHavuzu
{
    /// <summary>
    /// Karakter ana sınıfından türeyen OKÇU sınıfı.
    /// </summary>
    public class Okcu : Karakter
    {
        public Okcu(string ad)
            : base(
                ad,
                "Okçu",
                maksimumCan: 110,
                temelGuc: 18,
                renkKodu: "#2ECC71",
                simge: "🏹",
                aciklama: "Hızlı ve çevik menzilli karakter. 18-25 arası hasar verir, %30 şansla 2 katı kritik vurur.")
        {
        }

        public override int Saldir()
        {
            int hasar = TemelGuc + Rastgele.Next(0, 8);
            if (Rastgele.Next(0, 100) < 30)
            {
                hasar *= 2;
            }
            return hasar;
        }
    }
}
