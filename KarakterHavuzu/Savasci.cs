namespace KarakterHavuzu
{
    /// <summary>
    /// Karakter ana sınıfından türeyen SAVAŞÇI sınıfı.
    /// </summary>
    public class Savasci : Karakter
    {
        public Savasci(string ad)
            : base(
                ad,
                "Savaşçı",
                maksimumCan: 140,
                temelGuc: 22,
                renkKodu: "#E74C3C",
                simge: "⚔️",
                aciklama: "Yüksek cana ve ağır zırha sahip yakın dövüş ustası. Kılıcıyla 22-30 arası istikrarlı hasar verir.")
        {
        }

        public override int Saldir()
        {
            return TemelGuc + Rastgele.Next(0, 9);
        }
    }
}
