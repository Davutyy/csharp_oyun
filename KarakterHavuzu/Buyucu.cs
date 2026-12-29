namespace KarakterHavuzu
{
    /// <summary>
    /// Karakter ana sınıfından türeyen BÜYÜCÜ sınıfı.
    /// </summary>
    public class Buyucu : Karakter
    {
        public Buyucu(string ad)
            : base(
                ad,
                "Büyücü",
                maksimumCan: 95,
                temelGuc: 28,
                renkKodu: "#9B59B6",
                simge: "🔮",
                aciklama: "Düşük cana karşılık çok yüksek büyü gücüne sahiptir. Ateş topuyla 28-38 arası hasar verir.")
        {
        }

        public override int Saldir()
        {
            return TemelGuc + Rastgele.Next(0, 11);
        }
    }
}
