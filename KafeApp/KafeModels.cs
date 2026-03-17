using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uygulamalar.KafeApp.Enums;

namespace Uygulamalar.KafeApp
{
    public class KafeModels
    {
        public class MasaModel
        {
            public int Id { get; set; }
            public string Tanim { get; set; } = string.Empty;
        }

        public class UrunModel
        {
            public int Id { get; set; }
            public int ParentId { get; set; }
            public string Tanim { get; set; }
            public string Aciklama { get; set; }
            public decimal Fiyat { get; set; }
        }

        public class SiparisModel: SiparisDetayModel
        {
            public int Id { get; set; }
            public DateTime Tarih {  get; set; } 
            public int MasaId { get; set; }
            public decimal ToplamTutar {  get; set; }
            public decimal Kdv {  get; set; }
            public decimal GenelTutar { get; set; } 
            public bool DurumBosMu { get; set; }

            public List<SiparisDetayModel> SiparisDetayModel { get; set; }
        }
        public class SiparisDetayModel
        {
            public int Id { get; set; }
            public int SiparisId { get; set; }
            public UrunModel Urun { get; set; }
            public int Adet { get; set; }
            public int UrunId { get; set; }
            public decimal BirimFiyat {  get; set; }
            public decimal AraToplam { get; set; }
            public string UrunTanim { get; set; }
            
        }




    }
}
