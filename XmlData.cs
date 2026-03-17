using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace Uygulamalar
{
    public partial class XmlData : Form
    {
        public XmlData()
        {
            InitializeComponent();
        }

        private void XmlData_Load(object sender, EventArgs e)
        {
            GetSetData();
        }

        private void GetSetData()
        {
            try
            {
                string xmlData = "";

                string url = "https://www.cs.utexas.edu/~mitra/csFall2010/cs329/lectures/xml/xslplanes.2.xml.txt&quot";
                using (HttpClient client = new())
                {
                    var response = client.GetAsync(url).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        xmlData = response.Content.ReadAsStringAsync().Result;
                    }
                    else
                    {
                        MessageBox.Show(response.Content.ReadAsStringAsync().Result);
                        return;
                    }
                }

                //var client = new RestClient("https://www.cs.utexas.edu/~mitra/csFall2010/cs329/lectures/xml/xslplanes.2.xml.txt&quot;);
                //var request = new RestRequest("", Method.Get);
                //request.AddHeader("authorization", "");
                //request.AddHeader("content-type", "application/text");
                //RestResponse response = client.Execute(request);

                if (string.IsNullOrEmpty(xmlData))
                {
                    MessageBox.Show("veri yok");
                    return;
                }

                txtData.Text = xmlData;

                Planes planes = new Planes();
                XmlSerializer serializer = new XmlSerializer(typeof(Planes));
                using (StringReader reader = new StringReader(xmlData))
                {
                    planes = (Planes)serializer.Deserialize(reader);
                }

                gvData.DataSource = planes.Plane;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        [XmlRoot(ElementName = "plane")]
        public class Plane
        {

            [XmlElement(ElementName = "year")]
            public int Year { get; set; }

            [XmlElement(ElementName = "make")]
            public string Make { get; set; }

            [XmlElement(ElementName = "model")]
            public string Model { get; set; }

            [XmlElement(ElementName = "color")]
            public string Color { get; set; }
        }

        [XmlRoot(ElementName = "planes")]
        public class Planes
        {

            [XmlElement(ElementName = "plane")]
            public List<Plane> Plane { get; set; }
        }
    }
}

