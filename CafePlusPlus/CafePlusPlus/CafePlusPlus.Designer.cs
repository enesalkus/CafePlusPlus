
namespace CafePlusPlus
{
    partial class CafePlusPlus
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CafePlusPlus));
            this.solPanel = new System.Windows.Forms.Panel();
            this.sagPanel = new System.Windows.Forms.Panel();
            this.Kucult = new System.Windows.Forms.PictureBox();
            this.Cikis = new System.Windows.Forms.PictureBox();
            this.SifreOnizlemesi = new System.Windows.Forms.TextBox();
            this.CubicID = new System.Windows.Forms.GroupBox();
            this.Kutu4 = new System.Windows.Forms.PictureBox();
            this.Kutu3 = new System.Windows.Forms.PictureBox();
            this.Kutu2 = new System.Windows.Forms.PictureBox();
            this.Kutu1 = new System.Windows.Forms.PictureBox();
            this.KutuResimleri = new System.Windows.Forms.ImageList(this.components);
            this.sagPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Kucult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cikis)).BeginInit();
            this.CubicID.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Kutu4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Kutu3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Kutu2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Kutu1)).BeginInit();
            this.SuspendLayout();
            // 
            // solPanel
            // 
            this.solPanel.BackColor = System.Drawing.Color.Black;
            this.solPanel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("solPanel.BackgroundImage")));
            this.solPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.solPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.solPanel.Location = new System.Drawing.Point(0, 0);
            this.solPanel.Name = "solPanel";
            this.solPanel.Size = new System.Drawing.Size(530, 665);
            this.solPanel.TabIndex = 0;
            // 
            // sagPanel
            // 
            this.sagPanel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("sagPanel.BackgroundImage")));
            this.sagPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.sagPanel.Controls.Add(this.Kucult);
            this.sagPanel.Controls.Add(this.Cikis);
            this.sagPanel.Controls.Add(this.SifreOnizlemesi);
            this.sagPanel.Controls.Add(this.CubicID);
            this.sagPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sagPanel.Location = new System.Drawing.Point(530, 0);
            this.sagPanel.Name = "sagPanel";
            this.sagPanel.Size = new System.Drawing.Size(530, 665);
            this.sagPanel.TabIndex = 0;
            // 
            // Kucult
            // 
            this.Kucult.BackColor = System.Drawing.Color.Transparent;
            this.Kucult.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Kucult.Image = ((System.Drawing.Image)(resources.GetObject("Kucult.Image")));
            this.Kucult.Location = new System.Drawing.Point(452, 12);
            this.Kucult.Name = "Kucult";
            this.Kucult.Size = new System.Drawing.Size(30, 30);
            this.Kucult.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Kucult.TabIndex = 2;
            this.Kucult.TabStop = false;
            this.Kucult.Click += new System.EventHandler(this.Kucult_Click);
            // 
            // Cikis
            // 
            this.Cikis.BackColor = System.Drawing.Color.Transparent;
            this.Cikis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Cikis.Image = ((System.Drawing.Image)(resources.GetObject("Cikis.Image")));
            this.Cikis.Location = new System.Drawing.Point(488, 12);
            this.Cikis.Name = "Cikis";
            this.Cikis.Size = new System.Drawing.Size(30, 30);
            this.Cikis.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Cikis.TabIndex = 2;
            this.Cikis.TabStop = false;
            this.Cikis.Click += new System.EventHandler(this.Cikis_Click);
            // 
            // SifreOnizlemesi
            // 
            this.SifreOnizlemesi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this.SifreOnizlemesi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.SifreOnizlemesi.Enabled = false;
            this.SifreOnizlemesi.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.SifreOnizlemesi.Location = new System.Drawing.Point(97, 627);
            this.SifreOnizlemesi.MaxLength = 4;
            this.SifreOnizlemesi.Name = "SifreOnizlemesi";
            this.SifreOnizlemesi.Size = new System.Drawing.Size(338, 20);
            this.SifreOnizlemesi.TabIndex = 1;
            this.SifreOnizlemesi.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // CubicID
            // 
            this.CubicID.Controls.Add(this.Kutu4);
            this.CubicID.Controls.Add(this.Kutu3);
            this.CubicID.Controls.Add(this.Kutu2);
            this.CubicID.Controls.Add(this.Kutu1);
            this.CubicID.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.CubicID.Location = new System.Drawing.Point(95, 280);
            this.CubicID.Name = "CubicID";
            this.CubicID.Size = new System.Drawing.Size(340, 341);
            this.CubicID.TabIndex = 0;
            this.CubicID.TabStop = false;
            this.CubicID.Text = "Cubic ID";
            // 
            // Kutu4
            // 
            this.Kutu4.Image = ((System.Drawing.Image)(resources.GetObject("Kutu4.Image")));
            this.Kutu4.Location = new System.Drawing.Point(172, 178);
            this.Kutu4.Name = "Kutu4";
            this.Kutu4.Size = new System.Drawing.Size(150, 148);
            this.Kutu4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Kutu4.TabIndex = 0;
            this.Kutu4.TabStop = false;
            this.Kutu4.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Kutu_MouseDown);
            this.Kutu4.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Kutu_MouseUp);
            // 
            // Kutu3
            // 
            this.Kutu3.Image = ((System.Drawing.Image)(resources.GetObject("Kutu3.Image")));
            this.Kutu3.Location = new System.Drawing.Point(16, 178);
            this.Kutu3.Name = "Kutu3";
            this.Kutu3.Size = new System.Drawing.Size(150, 148);
            this.Kutu3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Kutu3.TabIndex = 0;
            this.Kutu3.TabStop = false;
            this.Kutu3.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Kutu_MouseDown);
            this.Kutu3.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Kutu_MouseUp);
            // 
            // Kutu2
            // 
            this.Kutu2.Image = ((System.Drawing.Image)(resources.GetObject("Kutu2.Image")));
            this.Kutu2.Location = new System.Drawing.Point(172, 24);
            this.Kutu2.Name = "Kutu2";
            this.Kutu2.Size = new System.Drawing.Size(150, 148);
            this.Kutu2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Kutu2.TabIndex = 0;
            this.Kutu2.TabStop = false;
            this.Kutu2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Kutu_MouseDown);
            this.Kutu2.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Kutu_MouseUp);
            // 
            // Kutu1
            // 
            this.Kutu1.Image = ((System.Drawing.Image)(resources.GetObject("Kutu1.Image")));
            this.Kutu1.Location = new System.Drawing.Point(16, 24);
            this.Kutu1.Name = "Kutu1";
            this.Kutu1.Size = new System.Drawing.Size(150, 148);
            this.Kutu1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Kutu1.TabIndex = 0;
            this.Kutu1.TabStop = false;
            this.Kutu1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Kutu_MouseDown);
            this.Kutu1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Kutu_MouseUp);
            // 
            // KutuResimleri
            // 
            this.KutuResimleri.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.KutuResimleri.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("KutuResimleri.ImageStream")));
            this.KutuResimleri.TransparentColor = System.Drawing.Color.Transparent;
            this.KutuResimleri.Images.SetKeyName(0, "ybtn.png");
            this.KutuResimleri.Images.SetKeyName(1, "ybtn2.png");
            // 
            // CafePlusPlus
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 665);
            this.Controls.Add(this.sagPanel);
            this.Controls.Add(this.solPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CafePlusPlus";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giriş - CafePlusPlus";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.CafePlusPlus_FormClosed);
            this.sagPanel.ResumeLayout(false);
            this.sagPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Kucult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cikis)).EndInit();
            this.CubicID.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Kutu4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Kutu3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Kutu2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Kutu1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel solPanel;
        private System.Windows.Forms.Panel sagPanel;
        private System.Windows.Forms.GroupBox CubicID;
        private System.Windows.Forms.PictureBox Kutu4;
        private System.Windows.Forms.PictureBox Kutu3;
        private System.Windows.Forms.PictureBox Kutu2;
        private System.Windows.Forms.PictureBox Kutu1;
        private System.Windows.Forms.ImageList KutuResimleri;
        private System.Windows.Forms.TextBox SifreOnizlemesi;
        private System.Windows.Forms.PictureBox Kucult;
        private System.Windows.Forms.PictureBox Cikis;
    }
}