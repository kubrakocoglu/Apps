using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Uygulamalar.KafeApp.KafeModels;

namespace Uygulamalar.KafeApp
{
    public class KafeService
    {
        public List<KafeModels.MasaModel> MasaListesiSeed()
        {
            return new List<KafeModels.MasaModel>
            {
                new KafeModels.MasaModel(){ Id = 0, Tanim = "Seçiniz" },
                new KafeModels.MasaModel(){ Id = 1, Tanim = "Masa 1" },
                new KafeModels.MasaModel(){ Id = 2, Tanim = "Masa 2" },
                new KafeModels.MasaModel(){ Id = 3, Tanim = "Masa 3" },
                new KafeModels.MasaModel(){ Id = 4, Tanim = "Masa 4" },
                new KafeModels.MasaModel(){ Id = 5, Tanim = "Masa 5" },
                new KafeModels.MasaModel(){ Id = 6, Tanim = "Masa 6" },
                new KafeModels.MasaModel(){ Id = 7, Tanim = "Masa 7" },
                new KafeModels.MasaModel(){ Id = 8, Tanim = "Masa 8" },
                new KafeModels.MasaModel(){ Id = 9, Tanim = "Masa 9" },
                new KafeModels.MasaModel(){ Id = 10, Tanim = "Masa 10" },
            };
        }

        public List<KafeModels.UrunModel> UrunListesiSeed()
        {
            var urunler = new List<KafeModels.UrunModel>();

            int id = 1;
            // Kategoriler
            urunler.Add(new KafeModels.UrunModel { Id = id, ParentId = 0, Tanim = "İçecekler", Aciklama = "Tüm içecekler", Fiyat = 0 });
            var icecekId = id++;
            urunler.Add(new KafeModels.UrunModel { Id = id, ParentId = icecekId, Tanim = "Sıcak İçecekler", Aciklama = "", Fiyat = 0 });
            var sicakId = id++;
            urunler.Add(new KafeModels.UrunModel { Id = id, ParentId = sicakId, Tanim = "Kahveler", Aciklama = "", Fiyat = 0 });
            var kahveId = id++;
            urunler.Add(new KafeModels.UrunModel { Id = id, ParentId = sicakId, Tanim = "Çaylar", Aciklama = "", Fiyat = 0 });
            var cayId = id++;
            urunler.Add(new KafeModels.UrunModel { Id = id, ParentId = icecekId, Tanim = "Soğuk İçecekler", Aciklama = "", Fiyat = 0 });
            var sogukId = id++;
            urunler.Add(new KafeModels.UrunModel { Id = id, ParentId = sogukId, Tanim = "Soğuk Kahveler", Aciklama = "", Fiyat = 0 });
            var sogukKahveId = id++;
            urunler.Add(new KafeModels.UrunModel { Id = id, ParentId = sogukId, Tanim = "Meyve Suları", Aciklama = "", Fiyat = 0 });
            var meyveId = id++;

            // Sıcak Kahveler
            urunler.AddRange(new[]
            {
                new KafeModels.UrunModel { Id = id++, ParentId = kahveId, Tanim = "Espresso", Aciklama = "Yoğun İtalyan kahvesi", Fiyat = 25 },
                new KafeModels.UrunModel { Id = id++, ParentId = kahveId, Tanim = "Americano", Aciklama = "Sıcak su ile açılmış espresso", Fiyat = 30 },
                new KafeModels.UrunModel { Id = id++, ParentId = kahveId, Tanim = "Latte", Aciklama = "Sütlü kahve", Fiyat = 35 },
                new KafeModels.UrunModel { Id = id++, ParentId = kahveId, Tanim = "Cappuccino", Aciklama = "Süt köpüklü espresso", Fiyat = 35 },
                new KafeModels.UrunModel { Id = id++, ParentId = kahveId, Tanim = "Mocha", Aciklama = "Çikolatalı kahve", Fiyat = 40 },
                new KafeModels.UrunModel { Id = id++, ParentId = kahveId, Tanim = "Flat White", Aciklama = "Yoğun sütlü kahve", Fiyat = 38 },
                new KafeModels.UrunModel { Id = id++, ParentId = kahveId, Tanim = "Türk Kahvesi", Aciklama = "Klasik Türk kahvesi", Fiyat = 20 },
            });

            // Çaylar
            urunler.AddRange(new[]
            {
                new KafeModels.UrunModel { Id = id++, ParentId = cayId, Tanim = "Siyah Çay", Aciklama = "Demleme çay", Fiyat = 15 },
                new KafeModels.UrunModel { Id = id++, ParentId = cayId, Tanim = "Yeşil Çay", Aciklama = "Doğal yeşil çay", Fiyat = 18 },
                new KafeModels.UrunModel { Id = id++, ParentId = cayId, Tanim = "Adaçayı", Aciklama = "Şifalı adaçayı", Fiyat = 18 },
                new KafeModels.UrunModel { Id = id++, ParentId = cayId, Tanim = "Ihlamur", Aciklama = "Doğal ıhlamur", Fiyat = 18 },
            });

            // Soğuk Kahveler
            urunler.AddRange(new[]
            {
                new KafeModels.UrunModel { Id = id++, ParentId = sogukKahveId, Tanim = "Ice Americano", Aciklama = "Buzlu espresso", Fiyat = 35 },
                new KafeModels.UrunModel { Id = id++, ParentId = sogukKahveId, Tanim = "Ice Latte", Aciklama = "Buzlu sütlü kahve", Fiyat = 38 },
                new KafeModels.UrunModel { Id = id++, ParentId = sogukKahveId, Tanim = "Frappe", Aciklama = "Soğuk köpüklü kahve", Fiyat = 40 },
                new KafeModels.UrunModel { Id = id++, ParentId = sogukKahveId, Tanim = "Cold Brew", Aciklama = "Demleme soğuk kahve", Fiyat = 42 },
            });

            // Meyve Suları
            urunler.AddRange(new[]
            {
                new KafeModels.UrunModel { Id = id++, ParentId = meyveId, Tanim = "Portakal Suyu", Aciklama = "Taze sıkılmış", Fiyat = 30 },
                new KafeModels.UrunModel { Id = id++, ParentId = meyveId, Tanim = "Elma Suyu", Aciklama = "Doğal elma", Fiyat = 28 },
                new KafeModels.UrunModel { Id = id++, ParentId = meyveId, Tanim = "Nar Suyu", Aciklama = "Antioksidan dolu", Fiyat = 32 },
            });

            // Yiyecekler
            urunler.Add(new UrunModel { Id = id, ParentId = 0, Tanim = "Yiyecekler", Aciklama = "Tüm yiyecekler", Fiyat = 0 }); var yiyecekId = id++;
            urunler.Add(new UrunModel { Id = id, ParentId = yiyecekId, Tanim = "Atıştırmalıklar", Aciklama = "", Fiyat = 0 }); var atistirmalikId = id++;
            urunler.Add(new UrunModel { Id = id, ParentId = atistirmalikId, Tanim = "Sandviçler", Aciklama = "", Fiyat = 0 }); var sandvicId = id++;
            urunler.Add(new UrunModel { Id = id, ParentId = atistirmalikId, Tanim = "Tostlar", Aciklama = "", Fiyat = 0 }); var tostId = id++;
            urunler.Add(new UrunModel { Id = id, ParentId = yiyecekId, Tanim = "Salatalar", Aciklama = "", Fiyat = 0 }); var salataId = id++;

            // Sandviçler
            urunler.AddRange(new[]
            {
                new UrunModel { Id = id++, ParentId = sandvicId, Tanim = "Tavuklu Sandviç", Aciklama = "Izgara tavuk, marul, domates", Fiyat = 45 },
                new UrunModel { Id = id++, ParentId = sandvicId, Tanim = "Ton Balıklı Sandviç", Aciklama = "Ton balığı, zeytin, mısır", Fiyat = 48 },
                new UrunModel { Id = id++, ParentId = sandvicId, Tanim = "Sebzeli Sandviç", Aciklama = "Avokado, marul, biber", Fiyat = 40 },
            });

            // Tostlar
            urunler.AddRange(new[]
            {
                new UrunModel { Id = id++, ParentId = tostId, Tanim = "Kaşarlı Tost", Aciklama = "Sıcacık kaşar peyniri", Fiyat = 30 },
                new UrunModel { Id = id++, ParentId = tostId, Tanim = "Karışık Tost", Aciklama = "Sucuk, salam, kaşar", Fiyat = 38 },
            });

            // Salatalar
            urunler.AddRange(new[]
            {
                new UrunModel { Id = id++, ParentId = salataId, Tanim = "Mevsim Salata", Aciklama = "Taze karışık sebzeler", Fiyat = 35 },
                new UrunModel { Id = id++, ParentId = salataId, Tanim = "Tavuklu Salata", Aciklama = "Izgara tavuklu, yeşil salata", Fiyat = 45 },
                new UrunModel { Id = id++, ParentId = salataId, Tanim = "Ton Balıklı Salata", Aciklama = "Ton balığı, mısır, yeşillik", Fiyat = 48 },
            });

            // Tatlılar
            urunler.Add(new UrunModel { Id = id, ParentId = 0, Tanim = "Tatlılar", Aciklama = "Tüm tatlılar", Fiyat = 0 }); var tatliId = id++;
            urunler.Add(new UrunModel { Id = id, ParentId = tatliId, Tanim = "Sütlü Tatlılar", Aciklama = "", Fiyat = 0 }); var sutluTatliId = id++;
            urunler.Add(new UrunModel { Id = id, ParentId = tatliId, Tanim = "Şerbetli Tatlılar", Aciklama = "", Fiyat = 0 }); var serbetliTatliId = id++;

            // Sütlü Tatlılar
            urunler.AddRange(new[]
            {
                new UrunModel { Id = id++, ParentId = sutluTatliId, Tanim = "Sütlaç", Aciklama = "Fırınlanmış klasik sütlaç", Fiyat = 28 },
                new UrunModel { Id = id++, ParentId = sutluTatliId, Tanim = "Kazandibi", Aciklama = "Yanık lezzetli tatlı", Fiyat = 30 },
                new UrunModel { Id = id++, ParentId = sutluTatliId, Tanim = "Muhallebi", Aciklama = "Hafif sütlü tatlı", Fiyat = 25 },
            });

            // Şerbetli Tatlılar
            urunler.AddRange(new[]
            {
                new UrunModel { Id = id++, ParentId = serbetliTatliId, Tanim = "Baklava", Aciklama = "Cevizli klasik baklava", Fiyat = 40 },
                new UrunModel { Id = id++, ParentId = serbetliTatliId, Tanim = "Künefe", Aciklama = "Sıcak peynirli şerbetli tatlı", Fiyat = 45 },
                new UrunModel { Id = id++, ParentId = serbetliTatliId, Tanim = "Şekerpare", Aciklama = "Tatlı şerbetli kurabiye", Fiyat = 30 },
            });

            return urunler;
        }
    }
}
