namespace Uygulamalar
{
  partial class EmailTest
  {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      btnSend = new Button();
      label1 = new Label();
      txtKime = new TextBox();
      label2 = new Label();
      txtMesaj = new RichTextBox();
      txtKonu = new TextBox();
      label3 = new Label();
      SuspendLayout();
      // 
      // btnSend
      // 
      btnSend.Location = new Point(34, 37);
      btnSend.Name = "btnSend";
      btnSend.Size = new Size(269, 23);
      btnSend.TabIndex = 0;
      btnSend.Text = "Mail Gönder";
      btnSend.UseVisualStyleBackColor = true;
      btnSend.Click += btnSend_Click;
      // 
      // label1
      // 
      label1.AutoSize = true;
      label1.Location = new Point(34, 78);
      label1.Name = "label1";
      label1.Size = new Size(20, 15);
      label1.TabIndex = 1;
      label1.Text = "To";
      // 
      // txtKime
      // 
      txtKime.Location = new Point(82, 75);
      txtKime.Name = "txtKime";
      txtKime.Size = new Size(244, 23);
      txtKime.TabIndex = 2;
      // 
      // label2
      // 
      label2.AutoSize = true;
      label2.Location = new Point(34, 139);
      label2.Name = "label2";
      label2.Size = new Size(38, 15);
      label2.TabIndex = 3;
      label2.Text = "Mesaj";
      // 
      // txtMesaj
      // 
      txtMesaj.Location = new Point(86, 138);
      txtMesaj.Name = "txtMesaj";
      txtMesaj.Size = new Size(240, 252);
      txtMesaj.TabIndex = 4;
      txtMesaj.Text = "";
      // 
      // txtKonu
      // 
      txtKonu.Location = new Point(82, 109);
      txtKonu.Name = "txtKonu";
      txtKonu.Size = new Size(244, 23);
      txtKonu.TabIndex = 6;
      // 
      // label3
      // 
      label3.AutoSize = true;
      label3.Location = new Point(34, 112);
      label3.Name = "label3";
      label3.Size = new Size(35, 15);
      label3.TabIndex = 5;
      label3.Text = "Konu";
      // 
      // EmailTest
      // 
      AutoScaleDimensions = new SizeF(7F, 15F);
      AutoScaleMode = AutoScaleMode.Font;
      ClientSize = new Size(800, 450);
      Controls.Add(txtKonu);
      Controls.Add(label3);
      Controls.Add(txtMesaj);
      Controls.Add(label2);
      Controls.Add(txtKime);
      Controls.Add(label1);
      Controls.Add(btnSend);
      Name = "EmailTest";
      Text = "EmailTest";
      Load += EmailTest_Load;
      ResumeLayout(false);
      PerformLayout();
    }

    #endregion

    private Button btnSend;
    private Label label1;
    private TextBox txtKime;
    private Label label2;
    private RichTextBox txtMesaj;
    private TextBox txtKonu;
    private Label label3;
  }
}