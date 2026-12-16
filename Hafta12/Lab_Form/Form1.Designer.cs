#nullable enable

using System;
using System.Drawing;
using System.Windows.Forms;

namespace Hafta12_Form
{
    partial class Form1
    {
        /// <summary>
        /// Tasarımcı tarafından yönetilen bileşen kapsayıcısı.
        /// </summary>
        private System.ComponentModel.IContainer? components = null;

        private Label lblAd = null!;
        private TextBox txtAd = null!;
        private Label lblSayi1 = null!;
        private TextBox txtSayi1 = null!;
        private Label lblSayi2 = null!;
        private TextBox txtSayi2 = null!;
        private Label lblSifre = null!;
        private TextBox txtSifre = null!;
        private Button btnTopla = null!;
        private Button btnTemizle = null!;
        private Button btnCikis = null!;
        private Label lblSonuc = null!;

        /// <summary>
        /// Kullanılan kaynakları temizler.
        /// </summary>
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
        /// Form kontrollerini ve özelliklerini başlatır (Designer desteği).
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblAd = new Label();
            this.txtAd = new TextBox();
            this.lblSayi1 = new Label();
            this.txtSayi1 = new TextBox();
            this.lblSayi2 = new Label();
            this.txtSayi2 = new TextBox();
            this.lblSifre = new Label();
            this.txtSifre = new TextBox();
            this.btnTopla = new Button();
            this.btnTemizle = new Button();
            this.btnCikis = new Button();
            this.lblSonuc = new Label();
            this.SuspendLayout();

            // lblAd
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new Point(28, 28);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new Size(65, 17);
            this.lblAd.TabIndex = 0;
            this.lblAd.Text = "Ad Soyad:";

            // txtAd
            this.txtAd.Location = new Point(125, 25);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new Size(210, 23);
            this.txtAd.TabIndex = 1;

            // lblSayi1
            this.lblSayi1.AutoSize = true;
            this.lblSayi1.Location = new Point(28, 66);
            this.lblSayi1.Name = "lblSayi1";
            this.lblSayi1.Size = new Size(51, 17);
            this.lblSayi1.TabIndex = 2;
            this.lblSayi1.Text = "1. Sayı:";

            // txtSayi1
            this.txtSayi1.Location = new Point(125, 63);
            this.txtSayi1.Name = "txtSayi1";
            this.txtSayi1.Size = new Size(210, 23);
            this.txtSayi1.TabIndex = 3;

            // lblSayi2
            this.lblSayi2.AutoSize = true;
            this.lblSayi2.Location = new Point(28, 104);
            this.lblSayi2.Name = "lblSayi2";
            this.lblSayi2.Size = new Size(51, 17);
            this.lblSayi2.TabIndex = 4;
            this.lblSayi2.Text = "2. Sayı:";

            // txtSayi2
            this.txtSayi2.Location = new Point(125, 101);
            this.txtSayi2.Name = "txtSayi2";
            this.txtSayi2.Size = new Size(210, 23);
            this.txtSayi2.TabIndex = 5;

            // lblSifre (Görev 4 - Opsiyonel)
            this.lblSifre.AutoSize = true;
            this.lblSifre.Location = new Point(28, 142);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new Size(40, 17);
            this.lblSifre.TabIndex = 6;
            this.lblSifre.Text = "Şifre:";

            // txtSifre (Görev 4 - PasswordChar '*')
            this.txtSifre.Location = new Point(125, 139);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.PasswordChar = '*';
            this.txtSifre.Size = new Size(210, 23);
            this.txtSifre.TabIndex = 7;

            // btnTopla
            this.btnTopla.Location = new Point(28, 185);
            this.btnTopla.Name = "btnTopla";
            this.btnTopla.Size = new Size(92, 32);
            this.btnTopla.TabIndex = 8;
            this.btnTopla.Text = "Topla";
            this.btnTopla.UseVisualStyleBackColor = true;
            this.btnTopla.Click += new EventHandler(this.btnTopla_Click);

            // btnTemizle
            this.btnTemizle.Location = new Point(136, 185);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new Size(92, 32);
            this.btnTemizle.TabIndex = 9;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new EventHandler(this.btnTemizle_Click);

            // btnCikis (Görev 1)
            this.btnCikis.Location = new Point(243, 185);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new Size(92, 32);
            this.btnCikis.TabIndex = 10;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = true;
            this.btnCikis.Click += new EventHandler(this.btnCikis_Click);

            // lblSonuc
            this.lblSonuc.AutoSize = true;
            this.lblSonuc.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblSonuc.ForeColor = Color.FromArgb(31, 78, 121);
            this.lblSonuc.Location = new Point(28, 235);
            this.lblSonuc.Name = "lblSonuc";
            this.lblSonuc.Size = new Size(0, 19);
            this.lblSonuc.TabIndex = 11;
            this.lblSonuc.Text = "";

            // Form1 (Görev 3: AcceptButton = btnTopla)
            this.AcceptButton = this.btnTopla;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(370, 280);
            this.Controls.Add(this.lblSonuc);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnTopla);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.txtSayi2);
            this.Controls.Add(this.lblSayi2);
            this.Controls.Add(this.txtSayi1);
            this.Controls.Add(this.lblSayi1);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.lblAd);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Hafta 12 — Kayıt ve Toplama Formu";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
