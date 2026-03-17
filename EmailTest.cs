using System.Net;
using System.Net.Mail;

namespace Uygulamalar;

public partial class EmailTest : Form
{
  public EmailTest()
  {
    InitializeComponent();
  }

  private void EmailTest_Load(object sender, EventArgs e)
  {

  }

  private void GonderGmail()
  {
        try
        {
            string sifrem = "";

            System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage();
            mail.To.Add("yunuseli@outlook.com");
            mail.From = new MailAddress("kocoglukubranur@gmail.com", "Kübranur Koçoğlu", System.Text.Encoding.UTF8);
            mail.Subject = "Mail Deneme";
            mail.SubjectEncoding = System.Text.Encoding.UTF8;
            mail.Body = "Merhaba, bu maili ben programladım";
            mail.BodyEncoding = System.Text.Encoding.UTF8;
            mail.IsBodyHtml = true;
            mail.Priority = MailPriority.High;

            SmtpClient client = new SmtpClient();
            client.DeliveryMethod = SmtpDeliveryMethod.Network;
            client.UseDefaultCredentials = false;
            client.Credentials = new System.Net.NetworkCredential("kocoglukubranur@gmail.com", "fknz dmxq phpv vyao "); // sifrem
            client.Port = 587;
            client.Host = "smtp.gmail.com";
            client.EnableSsl = true;


            client.Send(mail);
        }
        catch(Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    
  }

 
  private void btnSend_Click(object sender, EventArgs e)
  {
    GonderGmail();
  }
}
