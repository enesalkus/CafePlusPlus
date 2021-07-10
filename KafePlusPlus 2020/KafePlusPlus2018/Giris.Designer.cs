namespace KafePlusPlus2019
{
    partial class Giris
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Giris));
            this.SagPanel = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.SifreOnizlemesi = new System.Windows.Forms.TextBox();
            this.Kutu4 = new System.Windows.Forms.PictureBox();
            this.Kutu3 = new System.Windows.Forms.PictureBox();
            this.Kutu2 = new System.Windows.Forms.PictureBox();
            this.Kutu1 = new System.Windows.Forms.PictureBox();
            this.KucultmeButonu = new System.Windows.Forms.PictureBox();
            this.CikisButonu = new System.Windows.Forms.PictureBox();
            this.CubicID = new System.Windows.Forms.GroupBox();
            this.AracResimleri = new System.Windows.Forms.ImageList(this.components);
            this.KutuResimleri = new System.Windows.Forms.ImageList(this.components);
            this.GirisSayaci = new System.Windows.Forms.Timer(this.components);
            this.SolPanel = new System.Windows.Forms.Panel();
            this.Hoşgeldin = new System.Windows.Forms.Label();
            this.Gif = new System.Windows.Forms.PictureBox();
            this.SagPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Kutu4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Kutu3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Kutu2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Kutu1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.KucultmeButonu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CikisButonu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Gif)).BeginInit();
            this.SuspendLayout();
            // 
            // SagPanel
            // 
            this.SagPanel.BackColor = System.Drawing.Color.White;
            this.SagPanel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("SagPanel.BackgroundImage")));
            this.SagPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.SagPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.SagPanel.Controls.Add(this.button1);
            this.SagPanel.Controls.Add(this.SifreOnizlemesi);
            this.SagPanel.Controls.Add(this.Kutu4);
            this.SagPanel.Controls.Add(this.Kutu3);
            this.SagPanel.Controls.Add(this.Kutu2);
            this.SagPanel.Controls.Add(this.Kutu1);
            this.SagPanel.Controls.Add(this.KucultmeButonu);
            this.SagPanel.Controls.Add(this.CikisButonu);
            this.SagPanel.Controls.Add(this.CubicID);
            this.SagPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.SagPanel.Location = new System.Drawing.Point(429, 0);
            this.SagPanel.Name = "SagPanel";
            this.SagPanel.Size = new System.Drawing.Size(431, 540);
            this.SagPanel.TabIndex = 6;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(343, 504);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 4;
            this.button1.Text = "Sıfırla";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // SifreOnizlemesi
            // 
            this.SifreOnizlemesi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this.SifreOnizlemesi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.SifreOnizlemesi.Enabled = false;
            this.SifreOnizlemesi.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.SifreOnizlemesi.Location = new System.Drawing.Point(82, 502);
            this.SifreOnizlemesi.MaxLength = 4;
            this.SifreOnizlemesi.Name = "SifreOnizlemesi";
            this.SifreOnizlemesi.ReadOnly = true;
            this.SifreOnizlemesi.Size = new System.Drawing.Size(267, 16);
            this.SifreOnizlemesi.TabIndex = 3;
            this.SifreOnizlemesi.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Kutu4
            // 
            this.Kutu4.BackColor = System.Drawing.Color.Transparent;
            this.Kutu4.Cursor = System.Windows.Forms.Cursors.Default;
            this.Kutu4.Image = ((System.Drawing.Image)(resources.GetObject("Kutu4.Image")));
            this.Kutu4.Location = new System.Drawing.Point(218, 367);
            this.Kutu4.Name = "Kutu4";
            this.Kutu4.Size = new System.Drawing.Size(120, 120);
            this.Kutu4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Kutu4.TabIndex = 2;
            this.Kutu4.TabStop = false;
            this.Kutu4.Tag = "Kutu4";
            this.Kutu4.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Kutu_MouseDown);
            this.Kutu4.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Kutu_MouseUp);
            // 
            // Kutu3
            // 
            this.Kutu3.BackColor = System.Drawing.Color.Transparent;
            this.Kutu3.Cursor = System.Windows.Forms.Cursors.Default;
            this.Kutu3.Image = ((System.Drawing.Image)(resources.GetObject("Kutu3.Image")));
            this.Kutu3.Location = new System.Drawing.Point(92, 367);
            this.Kutu3.Name = "Kutu3";
            this.Kutu3.Size = new System.Drawing.Size(120, 120);
            this.Kutu3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Kutu3.TabIndex = 2;
            this.Kutu3.TabStop = false;
            this.Kutu3.Tag = "Kutu3";
            this.Kutu3.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Kutu_MouseDown);
            this.Kutu3.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Kutu_MouseUp);
            // 
            // Kutu2
            // 
            this.Kutu2.BackColor = System.Drawing.Color.Transparent;
            this.Kutu2.Cursor = System.Windows.Forms.Cursors.Default;
            this.Kutu2.Image = ((System.Drawing.Image)(resources.GetObject("Kutu2.Image")));
            this.Kutu2.Location = new System.Drawing.Point(218, 241);
            this.Kutu2.Name = "Kutu2";
            this.Kutu2.Size = new System.Drawing.Size(120, 120);
            this.Kutu2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Kutu2.TabIndex = 2;
            this.Kutu2.TabStop = false;
            this.Kutu2.Tag = "Kutu2";
            this.Kutu2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Kutu_MouseDown);
            this.Kutu2.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Kutu_MouseUp);
            // 
            // Kutu1
            // 
            this.Kutu1.BackColor = System.Drawing.Color.Transparent;
            this.Kutu1.Cursor = System.Windows.Forms.Cursors.Default;
            this.Kutu1.Image = ((System.Drawing.Image)(resources.GetObject("Kutu1.Image")));
            this.Kutu1.Location = new System.Drawing.Point(92, 241);
            this.Kutu1.Name = "Kutu1";
            this.Kutu1.Size = new System.Drawing.Size(120, 120);
            this.Kutu1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Kutu1.TabIndex = 2;
            this.Kutu1.TabStop = false;
            this.Kutu1.Tag = "Kutu1";
            this.Kutu1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Kutu_MouseDown);
            this.Kutu1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Kutu_MouseUp);
            // 
            // KucultmeButonu
            // 
            this.KucultmeButonu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.KucultmeButonu.BackColor = System.Drawing.Color.Transparent;
            this.KucultmeButonu.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.KucultmeButonu.Image = ((System.Drawing.Image)(resources.GetObject("KucultmeButonu.Image")));
            this.KucultmeButonu.Location = new System.Drawing.Point(340, 0);
            this.KucultmeButonu.Name = "KucultmeButonu";
            this.KucultmeButonu.Size = new System.Drawing.Size(45, 45);
            this.KucultmeButonu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.KucultmeButonu.TabIndex = 0;
            this.KucultmeButonu.TabStop = false;
            this.KucultmeButonu.Tag = "Kucultme";
            this.KucultmeButonu.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Araclar_MouseDown);
            this.KucultmeButonu.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Araclar_MouseUp);
            // 
            // CikisButonu
            // 
            this.CikisButonu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CikisButonu.BackColor = System.Drawing.Color.Transparent;
            this.CikisButonu.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.CikisButonu.Image = ((System.Drawing.Image)(resources.GetObject("CikisButonu.Image")));
            this.CikisButonu.Location = new System.Drawing.Point(384, 0);
            this.CikisButonu.Name = "CikisButonu";
            this.CikisButonu.Size = new System.Drawing.Size(45, 45);
            this.CikisButonu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.CikisButonu.TabIndex = 0;
            this.CikisButonu.TabStop = false;
            this.CikisButonu.Tag = "Cikis";
            this.CikisButonu.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Araclar_MouseDown);
            this.CikisButonu.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Araclar_MouseUp);
            // 
            // CubicID
            // 
            this.CubicID.BackColor = System.Drawing.Color.Transparent;
            this.CubicID.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.CubicID.Location = new System.Drawing.Point(82, 223);
            this.CubicID.Name = "CubicID";
            this.CubicID.Size = new System.Drawing.Size(267, 273);
            this.CubicID.TabIndex = 0;
            this.CubicID.TabStop = false;
            this.CubicID.Text = "Cubic ID";
            // 
            // AracResimleri
            // 
            this.AracResimleri.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("AracResimleri.ImageStream")));
            this.AracResimleri.TransparentColor = System.Drawing.Color.Transparent;
            this.AracResimleri.Images.SetKeyName(0, "Exit1.png");
            this.AracResimleri.Images.SetKeyName(1, "Exit2.png");
            this.AracResimleri.Images.SetKeyName(2, "Minimize1.png");
            this.AracResimleri.Images.SetKeyName(3, "Minimize2.png");
            // 
            // KutuResimleri
            // 
            this.KutuResimleri.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("KutuResimleri.ImageStream")));
            this.KutuResimleri.TransparentColor = System.Drawing.Color.Transparent;
            this.KutuResimleri.Images.SetKeyName(0, "ybtn.png");
            this.KutuResimleri.Images.SetKeyName(1, "ybtn2.png");
            // 
            // GirisSayaci
            // 
            this.GirisSayaci.Interval = 2000;
            this.GirisSayaci.Tick += new System.EventHandler(this.GirisSayaci_Tick);
            // 
            // SolPanel
            // 
            this.SolPanel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("SolPanel.BackgroundImage")));
            this.SolPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.SolPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.SolPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.SolPanel.Location = new System.Drawing.Point(0, 0);
            this.SolPanel.Name = "SolPanel";
            this.SolPanel.Size = new System.Drawing.Size(430, 540);
            this.SolPanel.TabIndex = 5;
            // 
            // Hoşgeldin
            // 
            this.Hoşgeldin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(71)))), ((int)(((byte)(51)))));
            this.Hoşgeldin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Hoşgeldin.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Hoşgeldin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Hoşgeldin.Location = new System.Drawing.Point(10, 373);
            this.Hoşgeldin.Name = "Hoşgeldin";
            this.Hoşgeldin.Size = new System.Drawing.Size(836, 55);
            this.Hoşgeldin.TabIndex = 7;
            this.Hoşgeldin.Text = "Giriş Yapılıyor..";
            this.Hoşgeldin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Gif
            // 
            this.Gif.Image = ((System.Drawing.Image)(resources.GetObject("Gif.Image")));
            this.Gif.Location = new System.Drawing.Point(103, 75);
            this.Gif.Name = "Gif";
            this.Gif.Size = new System.Drawing.Size(647, 344);
            this.Gif.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Gif.TabIndex = 8;
            this.Gif.TabStop = false;
            // 
            // Giris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(71)))), ((int)(((byte)(51)))));
            this.ClientSize = new System.Drawing.Size(860, 540);
            this.Controls.Add(this.SagPanel);
            this.Controls.Add(this.SolPanel);
            this.Controls.Add(this.Hoşgeldin);
            this.Controls.Add(this.Gif);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Giris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giriş - ";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Giris_FormClosed);
            this.Load += new System.EventHandler(this.Giris_Load);
            this.SagPanel.ResumeLayout(false);
            this.SagPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Kutu4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Kutu3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Kutu2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Kutu1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.KucultmeButonu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CikisButonu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Gif)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel SagPanel;
        private System.Windows.Forms.TextBox SifreOnizlemesi;
        private System.Windows.Forms.PictureBox Kutu4;
        private System.Windows.Forms.PictureBox Kutu3;
        private System.Windows.Forms.PictureBox Kutu2;
        private System.Windows.Forms.PictureBox Kutu1;
        private System.Windows.Forms.PictureBox KucultmeButonu;
        private System.Windows.Forms.PictureBox CikisButonu;
        private System.Windows.Forms.GroupBox CubicID;
        private System.Windows.Forms.ImageList AracResimleri;
        private System.Windows.Forms.ImageList KutuResimleri;
        private System.Windows.Forms.Timer GirisSayaci;
        private System.Windows.Forms.Panel SolPanel;
        private System.Windows.Forms.Label Hoşgeldin;
        private System.Windows.Forms.PictureBox Gif;
        private System.Windows.Forms.Button button1;
    }
}

