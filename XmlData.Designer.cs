namespace Uygulamalar
{
    partial class XmlData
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
            txtData = new RichTextBox();
            gvData = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gvData).BeginInit();
            SuspendLayout();
            // 
            // txtData
            // 
            txtData.Location = new Point(56, 114);
            txtData.Name = "txtData";
            txtData.Size = new Size(398, 566);
            txtData.TabIndex = 0;
            txtData.Text = "";
            // 
            // gvData
            // 
            gvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gvData.Location = new Point(469, 114);
            gvData.Name = "gvData";
            gvData.RowHeadersWidth = 62;
            gvData.Size = new Size(890, 555);
            gvData.TabIndex = 1;
            // 
            // XmlData
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1396, 756);
            Controls.Add(gvData);
            Controls.Add(txtData);
            Name = "XmlData";
            Text = "XmlData";
            Load += XmlData_Load;
            ((System.ComponentModel.ISupportInitialize)gvData).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox txtData;
        private DataGridView gvData;
    }
}