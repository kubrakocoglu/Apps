namespace Uygulamalar
{
    partial class AnaMenu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnHavaDurumu = new Button();
            btnXml = new Button();
            btnEmail = new Button();
            btnKafeSiparis = new Button();
            SuspendLayout();
            // 
            // btnHavaDurumu
            // 
            btnHavaDurumu.Location = new Point(52, 58);
            btnHavaDurumu.Name = "btnHavaDurumu";
            btnHavaDurumu.Size = new Size(211, 39);
            btnHavaDurumu.TabIndex = 0;
            btnHavaDurumu.Text = "Hava Durumu - Api";
            btnHavaDurumu.UseVisualStyleBackColor = true;
            btnHavaDurumu.Click += btnHavaDurumu_Click;
            // 
            // btnXml
            // 
            btnXml.Location = new Point(52, 117);
            btnXml.Name = "btnXml";
            btnXml.Size = new Size(211, 34);
            btnXml.TabIndex = 1;
            btnXml.Text = "Xml Veri";
            btnXml.UseVisualStyleBackColor = true;
            btnXml.Click += btnXml_Click;
            // 
            // btnEmail
            // 
            btnEmail.Location = new Point(52, 174);
            btnEmail.Name = "btnEmail";
            btnEmail.Size = new Size(211, 34);
            btnEmail.TabIndex = 2;
            btnEmail.Text = "EmailTest";
            btnEmail.UseVisualStyleBackColor = true;
            btnEmail.Click += btnEmail_Click;
            // 
            // btnKafeSiparis
            // 
            btnKafeSiparis.Location = new Point(52, 283);
            btnKafeSiparis.Name = "btnKafeSiparis";
            btnKafeSiparis.Size = new Size(211, 34);
            btnKafeSiparis.TabIndex = 3;
            btnKafeSiparis.Text = "Kafe Sipariş";
            btnKafeSiparis.UseVisualStyleBackColor = true;
            btnKafeSiparis.Click += btnKafeSiparis_Click;
            // 
            // AnaMenu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1095, 688);
            Controls.Add(btnKafeSiparis);
            Controls.Add(btnEmail);
            Controls.Add(btnXml);
            Controls.Add(btnHavaDurumu);
            Name = "AnaMenu";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnHavaDurumu;
        private Button btnXml;
        private Button btnEmail;
        private Button btnKafeSiparis;
    }
}
