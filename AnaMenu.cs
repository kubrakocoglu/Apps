using Uygulamalar;
using Uygulamalar.KafeApp;

namespace Uygulamalar
{
    public partial class AnaMenu : Form
    {
        public AnaMenu()
        {
            InitializeComponent();
        }

        private void btnHavaDurumu_Click(object sender, EventArgs e)
        {
            HavaDurumu frm = new HavaDurumu();
            frm.ShowDialog();
        }

        private void btnXml_Click(object sender, EventArgs e)
        {
            XmlData frm = new XmlData();
            frm.ShowDialog();
        }

        private void btnEmail_Click(object sender, EventArgs e)
        {
            EmailTest frm = new EmailTest();
            frm.ShowDialog();
        }

        private void btnKafeSiparis_Click(object sender, EventArgs e)
        {
            var hesapFormu = new Kafe_Hesap_Kayýt();
            hesapFormu.Show();
        }
    }
}
