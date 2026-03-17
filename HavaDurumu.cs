using Newtonsoft.Json;
using RestSharp;

namespace Uygulamalar
{
    public partial class HavaDurumu : Form
    {
        public HavaDurumu()
        {
            InitializeComponent();
        }
        private void HavaDurumuGetir()
        {
            try
            {
                var client = new RestClient("https://api.collectapi.com/weather/getWeather?data.lang=tr&data.city=bursa");
                var request = new RestRequest("",Method.Get);
                request.AddHeader("authorization", "apikey 4G637Ne2lJMRUatZqVS6kv:0ysvil4HW2meyLoTQCBxly");
                request.AddHeader("content-type", "application/json");
                RestResponse response = client.Execute(request);

                if(response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    MessageBox.Show(response.Content);
                    return;
                }
                if(response.Content is null || string.IsNullOrEmpty(response.Content))
                {
                    MessageBox.Show("veri yok");
                    return;
                }

                Root? data = JsonConvert.DeserializeObject<Root>(response.Content);
                if(data == null)
                {
                    MessageBox.Show("veri Boş");
                    return;
                }

                txtData.Text = response.Content;

                label2.Text = data.city;

                foreach (var item in data.result)
                {
                    if (item.icon is null || string.IsNullOrEmpty(item.icon))
                    {
                        item.iconImage = null;
                        continue;
                    }

                    using (HttpClient imageClient = new HttpClient())
                    {
                        var imageResponse = imageClient.GetAsync(item.icon).Result;
                        if (imageResponse.IsSuccessStatusCode)
                        {
                            //resim oluştur
                            using (Stream imageStream = imageResponse.Content.ReadAsStreamAsync().Result)
                            {
                                item.iconImage = Image.FromStream(imageStream);
                            }
                        }
                        else
                        {
                            item.iconImage = null;
                        }
                    }

                    //var imagerequest = WebRequest.Create(item.icon.Replace("512x512", "24x24"));
                    //using (var imageresponse = imagerequest.GetResponse())
                    //using (var imagestream = imageresponse.GetResponseStream())
                    //{
                    //  item.iconImage = Image.FromStream(imagestream);
                    //}
                }

                gvData.DataSource = data.result;

                DataGridViewImageColumn imgCol = new()
                {
                    Name = "Resim",
                    HeaderText = "Resim",
                    ImageLayout = DataGridViewImageCellLayout.Zoom
                };
                gvData.Columns.Insert(0, imgCol);

                int index = 0;
                foreach (var item in data.result)
                    gvData.Rows[index++].Cells["Resim"].Value = item.iconImage;


                gvData.Columns["iconImage"].Visible = false;

                /*

                {"success":true,"city":"ankara","result":[{"date":"30.07.2025","day":"Çarşamba","icon":"https://cdnydm.com/permedia/LC1i84c3Z2MtLUDNbzWz8A.png?size=512x512","description":"açık","status":"Clear","degree":"34.81","min":"22.9","max":"37.02","night":"27.95","humidity":"20"},{"date":"31.07.2025","day":"Perşembe","icon":"https://cdnydm.com/permedia/fji5nQfowvEYJBdnLsvrgA.png?size=512x512","description":"parçalı az bulutlu","status":"Clouds","degree":"31.98","min":"21.22","max":"35.63","night":"26.73","humidity":"30"},{"date":"01.08.2025","day":"Cuma","icon":"https://cdnydm.com/permedia/zvWjzjmkp5WUUEWob4d48Q.png?size=512x512","description":"hafif yağmur","status":"Rain","degree":"31.01","min":"21.53","max":"34.44","night":"25.65","humidity":"36"},{"date":"02.08.2025","day":"Cumartesi","icon":"https://cdnydm.com/permedia/zvWjzjmkp5WUUEWob4d48Q.png?size=512x512","description":"hafif yağmur","status":"Rain","degree":"29.57","min":"21.97","max":"32.47","night":"25.34","humidity":"36"},{"date":"03.08.2025","day":"Pazar","icon":"https://cdnydm.com/permedia/zvWjzjmkp5WUUEWob4d48Q.png?size=512x512","description":"hafif yağmur","status":"Rain","degree":"29.32","min":"22.22","max":"32.51","night":"27.06","humidity":"39"},{"date":"04.08.2025","day":"Pazartesi","icon":"https://cdnydm.com/permedia/zvWjzjmkp5WUUEWob4d48Q.png?size=512x512","description":"hafif yağmur","status":"Rain","degree":"31.3","min":"21.79","max":"33.81","night":"28.21","humidity":"30"},{"date":"05.08.2025","day":"Salı","icon":"https://cdnydm.com/permedia/LC1i84c3Z2MtLUDNbzWz8A.png?size=512x512","description":"açık","status":"Clear","degree":"31.69","min":"22.48","max":"34.15","night":"28.75","humidity":"32"}]}

                 */

            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            HavaDurumuGetir();
        }
    }

    public class Result
    {
        public string date { get; set; }
        public string day { get; set; }
        public string icon { get; set; }
        public string description { get; set; }
        public string status { get; set; }
        public string degree { get; set; }
        public string min { get; set; }
        public string max { get; set; }
        public string night { get; set; }
        public string humidity { get; set; }
        public Image iconImage { get; set; }
    }
    public class Root
    {
        public bool success { get; set; }
        public string city { get; set; }
        public List<Result> result { get; set; }
    }
}
