using System;

namespace ETicaretSiparisYonetimi.Models
{
    public class KargoTakip
    {
        public int TakipId { get; }
        public int SiparisId { get; }
        public string Durum { get; private set; }
        public DateTime GuncellemeTarihi { get; private set; }

        public KargoTakip(int takipId, int siparisId, string durum)
        {
            if (takipId <= 0)
                throw new ArgumentException("Geçerli bir takip ID girilmelidir.", nameof(takipId));
            if (siparisId <= 0)
                throw new ArgumentException("Geçerli bir sipariş ID girilmelidir.", nameof(siparisId));
            if (string.IsNullOrWhiteSpace(durum))
                throw new ArgumentException("Kargo durumu boş olamaz.", nameof(durum));

            TakipId = takipId;
            SiparisId = siparisId;
            Durum = durum.Trim();
            GuncellemeTarihi = DateTime.UtcNow;
        }

        public void DurumGuncelle(string yeniDurum)
        {
            if (string.IsNullOrWhiteSpace(yeniDurum))
                throw new ArgumentException("Yeni kargo durumu boş olamaz.", nameof(yeniDurum));
            if (Durum == "Teslim Edildi")
                throw new InvalidOperationException("Teslim edilmiş kargonun durumu değiştirilemez.");

            Durum = yeniDurum.Trim();
            GuncellemeTarihi = DateTime.UtcNow;
        }
    }
}
