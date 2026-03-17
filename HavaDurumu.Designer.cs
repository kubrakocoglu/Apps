namespace Uygulamalar
{
    partial class HavaDurumu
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
            button1 = new Button();
            txtData = new RichTextBox();
            lblSehir = new Label();
            gvData = new DataGridView();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)gvData).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(32, 34);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtData
            // 
            txtData.Location = new Point(32, 94);
            txtData.Name = "txtData";
            txtData.Size = new Size(380, 632);
            txtData.TabIndex = 1;
            txtData.Text = "";
            // 
            // lblSehir
            // 
            lblSehir.AutoSize = true;
            lblSehir.Location = new Point(431, 108);
            lblSehir.Name = "lblSehir";
            lblSehir.Size = new Size(51, 25);
            lblSehir.TabIndex = 2;
            lblSehir.Text = "Şehir";
            // 
            // gvData
            // 
            gvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gvData.Location = new Point(431, 163);
            gvData.Name = "gvData";
            gvData.RowHeadersWidth = 62;
            gvData.Size = new Size(1011, 563);
            gvData.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(502, 108);
            label2.Name = "label2";
            label2.Size = new Size(59, 25);
            label2.TabIndex = 5;
            label2.Text = "label2";
            // 
            // HavaDurumu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1494, 764);
            Controls.Add(label2);
            Controls.Add(gvData);
            Controls.Add(lblSehir);
            Controls.Add(txtData);
            Controls.Add(button1);
            Name = "HavaDurumu";
            Text = "HavaDurumu";
            ((System.ComponentModel.ISupportInitialize)gvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private RichTextBox txtData;
        private Label lblSehir;
        private DataGridView gvData;
        private Label label2;
    }
}