namespace Akıllı
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnSimuleEt = new System.Windows.Forms.Button();
            this.chkOdadaBiriVarMi = new System.Windows.Forms.CheckBox();
            this.lblSicaklik = new System.Windows.Forms.Label();
            this.lblIsik = new System.Windows.Forms.Label();
            this.lblKlima = new System.Windows.Forms.Label();
            this.lblAydinlatma = new System.Windows.Forms.Label();
            this.trackSicaklik = new Akıllı.UI.GlowTrackBar();
            this.lblSecilenSicaklik = new System.Windows.Forms.Label();
            this.trackIsik = new Akıllı.UI.GlowTrackBar();
            this.lblSecilenIsik = new System.Windows.Forms.Label();
            this.btnRaporAl = new System.Windows.Forms.Button();
            this.btnLoglariGor = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnSimuleEt
            // 
            this.btnSimuleEt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSimuleEt.Location = new System.Drawing.Point(197, 397);
            this.btnSimuleEt.Name = "btnSimuleEt";
            this.btnSimuleEt.Size = new System.Drawing.Size(572, 71);
            this.btnSimuleEt.TabIndex = 0;
            this.btnSimuleEt.Text = "Sensörleri Oku ve Sistemi Güncelle";
            this.btnSimuleEt.UseVisualStyleBackColor = true;
            this.btnSimuleEt.Click += new System.EventHandler(this.btnSimuleEt_Click);
            // 
            // chkOdadaBiriVarMi
            // 
            this.chkOdadaBiriVarMi.AutoSize = true;
            this.chkOdadaBiriVarMi.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkOdadaBiriVarMi.Location = new System.Drawing.Point(261, 326);
            this.chkOdadaBiriVarMi.Name = "chkOdadaBiriVarMi";
            this.chkOdadaBiriVarMi.Size = new System.Drawing.Size(534, 35);
            this.chkOdadaBiriVarMi.TabIndex = 1;
            this.chkOdadaBiriVarMi.Text = "Odada Biri Var Mı? (İşaretliyse Doldur)";
            this.chkOdadaBiriVarMi.UseVisualStyleBackColor = true;
            // 
            // lblSicaklik
            // 
            this.lblSicaklik.AutoSize = true;
            this.lblSicaklik.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSicaklik.Location = new System.Drawing.Point(1093, 104);
            this.lblSicaklik.Name = "lblSicaklik";
            this.lblSicaklik.Size = new System.Drawing.Size(296, 31);
            this.lblSicaklik.TabIndex = 2;
            this.lblSicaklik.Text = "Sıcaklık: Bekleniyor...";
            // 
            // lblIsik
            // 
            this.lblIsik.AutoSize = true;
            this.lblIsik.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblIsik.Location = new System.Drawing.Point(1093, 186);
            this.lblIsik.Name = "lblIsik";
            this.lblIsik.Size = new System.Drawing.Size(241, 31);
            this.lblIsik.TabIndex = 3;
            this.lblIsik.Text = "Işık: Bekleniyor...";
            // 
            // lblKlima
            // 
            this.lblKlima.AutoSize = true;
            this.lblKlima.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKlima.Location = new System.Drawing.Point(1093, 258);
            this.lblKlima.Name = "lblKlima";
            this.lblKlima.Size = new System.Drawing.Size(377, 31);
            this.lblKlima.TabIndex = 4;
            this.lblKlima.Text = "Klima Durumu: Bekleniyor...";
            // 
            // lblAydinlatma
            // 
            this.lblAydinlatma.AutoSize = true;
            this.lblAydinlatma.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAydinlatma.Location = new System.Drawing.Point(1093, 341);
            this.lblAydinlatma.Name = "lblAydinlatma";
            this.lblAydinlatma.Size = new System.Drawing.Size(339, 31);
            this.lblAydinlatma.TabIndex = 5;
            this.lblAydinlatma.Text = "Aydınlatma: Bekleniyor...";
            // 
            // trackSicaklik
            // 
            this.trackSicaklik.Location = new System.Drawing.Point(248, 104);
            this.trackSicaklik.Maximum = 40;
            this.trackSicaklik.Minimum = 10;
            this.trackSicaklik.Name = "trackSicaklik";
            this.trackSicaklik.Size = new System.Drawing.Size(345, 36);
            this.trackSicaklik.TabIndex = 7;
            this.trackSicaklik.Value = 22;
            // 
            // lblSecilenSicaklik
            // 
            this.lblSecilenSicaklik.AutoSize = true;
            this.lblSecilenSicaklik.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSecilenSicaklik.Location = new System.Drawing.Point(628, 104);
            this.lblSecilenSicaklik.Name = "lblSecilenSicaklik";
            this.lblSecilenSicaklik.Size = new System.Drawing.Size(141, 24);
            this.lblSecilenSicaklik.TabIndex = 8;
            this.lblSecilenSicaklik.Text = "Sıcaklık: 22 °C";
            // 
            // trackIsik
            // 
            this.trackIsik.Location = new System.Drawing.Point(248, 186);
            this.trackIsik.Maximum = 100;
            this.trackIsik.Name = "trackIsik";
            this.trackIsik.Size = new System.Drawing.Size(348, 36);
            this.trackIsik.TabIndex = 9;
            this.trackIsik.Value = 80;
            // 
            // lblSecilenIsik
            // 
            this.lblSecilenIsik.AutoSize = true;
            this.lblSecilenIsik.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSecilenIsik.Location = new System.Drawing.Point(628, 186);
            this.lblSecilenIsik.Name = "lblSecilenIsik";
            this.lblSecilenIsik.Size = new System.Drawing.Size(96, 24);
            this.lblSecilenIsik.TabIndex = 10;
            this.lblSecilenIsik.Text = "Işık: % 80";
            // 
            // btnRaporAl
            // 
            this.btnRaporAl.BackColor = System.Drawing.Color.Cyan;
            this.btnRaporAl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRaporAl.Location = new System.Drawing.Point(1289, 571);
            this.btnRaporAl.Name = "btnRaporAl";
            this.btnRaporAl.Size = new System.Drawing.Size(100, 40);
            this.btnRaporAl.TabIndex = 11;
            this.btnRaporAl.Text = "RAPOR AL";
            this.btnRaporAl.UseVisualStyleBackColor = false;
            this.btnRaporAl.Click += new System.EventHandler(this.btnRaporAl_Click);
            // 
            // btnLoglariGor
            // 
            this.btnLoglariGor.BackColor = System.Drawing.Color.DarkSalmon;
            this.btnLoglariGor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnLoglariGor.Location = new System.Drawing.Point(1128, 571);
            this.btnLoglariGor.Name = "btnLoglariGor";
            this.btnLoglariGor.Size = new System.Drawing.Size(100, 40);
            this.btnLoglariGor.TabIndex = 14;
            this.btnLoglariGor.Text = "LOG";
            this.btnLoglariGor.UseVisualStyleBackColor = false;
            this.btnLoglariGor.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1540, 845);
            this.Controls.Add(this.btnLoglariGor);
            this.Controls.Add(this.btnRaporAl);
            this.Controls.Add(this.lblSecilenIsik);
            this.Controls.Add(this.trackIsik);
            this.Controls.Add(this.lblSecilenSicaklik);
            this.Controls.Add(this.trackSicaklik);
            this.Controls.Add(this.lblAydinlatma);
            this.Controls.Add(this.lblKlima);
            this.Controls.Add(this.lblIsik);
            this.Controls.Add(this.lblSicaklik);
            this.Controls.Add(this.chkOdadaBiriVarMi);
            this.Controls.Add(this.btnSimuleEt);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Akıllı Bina Simülatörü";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSimuleEt;
        private System.Windows.Forms.CheckBox chkOdadaBiriVarMi;
        private System.Windows.Forms.Label lblSicaklik;
        private System.Windows.Forms.Label lblIsik;
        private System.Windows.Forms.Label lblKlima;
        private System.Windows.Forms.Label lblAydinlatma;
        private Akıllı.UI.GlowTrackBar trackSicaklik;
        private System.Windows.Forms.Label lblSecilenSicaklik;
        private Akıllı.UI.GlowTrackBar trackIsik;
        private System.Windows.Forms.Label lblSecilenIsik;
        private System.Windows.Forms.Button btnRaporAl;
        private System.Windows.Forms.Button btnLoglariGor;
    }
}

