using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Uygulamalar.KafeApp.KafeModels;

namespace Uygulamalar.KafeApp
{
    public partial class Kafe_Hesap_Kayıt : Form
    {
        public Kafe_Hesap_Kayıt()
        {
            InitializeComponent();
        }
        //  ***** GLOBALS *****
        private List<UrunModel> urunListesi;
        private List<MasaModel> masaListesi;
        private KafeService _service = new KafeService();
        private KafeModels _model = new KafeModels();
        
        private void Kafe_Hesap_Kayıt_Load(object sender, EventArgs e)
        {
            formInıt();
        }
        private void formInıt()
        {
            try
            {
                urunListesi = _service.UrunListesiSeed();
                masaListesi = _service.MasaListesiSeed();
                ComboBoxMasalariDoldur();
                TreeViewDoldur();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void ComboBoxMasalariDoldur()
        {
            var masaListesi = _service.MasaListesiSeed();
            cmbMasa.DataSource = masaListesi;
            cmbMasa.DisplayMember = "Tanim";
            cmbMasa.ValueMember = "Id";
        }
        private void TreeViewDoldur()
        {
            // ana ürünler = kategoriler
            treeView.Nodes.Clear();
            var anaUrunler = urunListesi.Where(t => t.ParentId == 0).ToList();
            foreach (var urun in anaUrunler)
            {
                TreeNode node = new TreeNode(urun.Tanim) { Tag = urun };

                AltKAtegorileriYukle(node);

                treeView.Nodes.Add(node);
            }
        }
        private void AltKAtegorileriYukle(TreeNode parentnode)
        {
            //cast ettik
            var parentUrun = (KafeModels.UrunModel)parentnode.Tag;
            var altUrunler = urunListesi.Where(t => t.ParentId == parentUrun.Id).ToList();
            foreach (var urun in altUrunler)
            {
                TreeNode node = new TreeNode(urun.Tanim) { Tag = urun };
                AltKAtegorileriYukle(node);
                parentnode.Nodes.Add(node);
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            UrunEkle();
        }
        void UrunEkle()
        {
            try
            {
                if(treeView.SelectedNode ==null || treeView.SelectedNode.Index < 0)
                {
                    MessageBox.Show("Lütfen ürün seçiniz");
                    return;
                }
                KafeModels.UrunModel urun = (KafeModels.UrunModel)(treeView.SelectedNode.Tag);

                int masaId = Convert.ToInt32(cmbMasa.SelectedValue);
                if( masaId == 0)
                {
                    MessageBox.Show("Lütfen masa seçiniz");
                    return;
                }

                KafeModels.SiparisModel siparis = new KafeModels.SiparisModel();
                siparis.Tarih = DateTime.Now;
                siparis.Id = 1;
                siparis.DurumBosMu = false;
                siparis.MasaId = masaId;

                KafeModels.SiparisDetayModel eklenecekUrun = new KafeModels.SiparisDetayModel();
                eklenecekUrun.Id = 1;
                eklenecekUrun.UrunId = urun.Id;
                eklenecekUrun.UrunTanim = urun.Tanim;
                eklenecekUrun.BirimFiyat = urun.Fiyat;
                eklenecekUrun.Adet = 1;
                eklenecekUrun.SiparisId = siparis.Id;

                List<KafeModels.SiparisModel> siparisListesi = new();
                siparisListesi.Add(siparis);

                List<KafeModels.SiparisDetayModel> siparisDetayListesi = new();
                siparisDetayListesi.Add(eklenecekUrun);
                dgSiparis.DataSource = siparisListesi.ToList();
                dgSiparisDetay.DataSource = siparisDetayListesi.ToList();            }
            catch(Exception ex)
            {

            }
        }
    }
}
