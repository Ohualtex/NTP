#nullable enable

using System;
using System.Drawing;
using System.Windows.Forms;

namespace Hafta12_Odev_HesapMakinesi
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        private Label lblSayi1 = null!;
        private TextBox txtSayi1 = null!;
        private Label lblSayi2 = null!;
        private TextBox txtSayi2 = null!;
        private Button btnTopla = null!;
        private Button btnCikar = null!;
        private Button btnCarp = null!;
        private Button btnBol = null!;
        private Button btnTemizle = null!;
        private Button btnCikis = null!;
        private Label lblSonuc = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblSayi1 = new Label();
            this.txtSayi1 = new TextBox();
            this.lblSayi2 = new Label();
            this.txtSayi2 = new TextBox();
            this.btnTopla = new Button();
            this.btnCikar = new Button();
            this.btnCarp = new Button();
            this.btnBol = new Button();
            this.btnTemizle = new Button();
            this.btnCikis = new Button();
            this.lblSonuc = new Label();
            this.SuspendLayout();

            // lblSayi1
            this.lblSayi1.AutoSize = true;
            this.lblSayi1.Location = new Point(28, 28);
            this.lblSayi1.Name = "lblSayi1";
            this.lblSayi1.Size = new Size(51, 17);
            this.lblSayi1.TabIndex = 0;
            this.lblSayi1.Text = "1. Sayı:";

            // txtSayi1
            this.txtSayi1.Location = new Point(115, 25);
            this.txtSayi1.Name = "txtSayi1";
            this.txtSayi1.Size = new Size(235, 23);
            this.txtSayi1.TabIndex = 1;

            // lblSayi2
            this.lblSayi2.AutoSize = true;
            this.lblSayi2.Location = new Point(28, 68);
            this.lblSayi2.Name = "lblSayi2";
            this.lblSayi2.Size = new Size(51, 17);
            this.lblSayi2.TabIndex = 2;
            this.lblSayi2.Text = "2. Sayı:";

            // txtSayi2
            this.txtSayi2.Location = new Point(115, 65);
            this.txtSayi2.Name = "txtSayi2";
            this.txtSayi2.Size = new Size(235, 23);
            this.txtSayi2.TabIndex = 3;

            // btnTopla
            this.btnTopla.Location = new Point(28, 112);
            this.btnTopla.Name = "btnTopla";
            this.btnTopla.Size = new Size(76, 34);
            this.btnTopla.TabIndex = 4;
            this.btnTopla.Text = "Topla (+)";
            this.btnTopla.UseVisualStyleBackColor = true;
            this.btnTopla.Click += new EventHandler(this.btnTopla_Click);

            // btnCikar
            this.btnCikar.Location = new Point(110, 112);
            this.btnCikar.Name = "btnCikar";
            this.btnCikar.Size = new Size(76, 34);
            this.btnCikar.TabIndex = 5;
            this.btnCikar.Text = "Çıkar (-)";
            this.btnCikar.UseVisualStyleBackColor = true;
            this.btnCikar.Click += new EventHandler(this.btnCikar_Click);

            // btnCarp
            this.btnCarp.Location = new Point(192, 112);
            this.btnCarp.Name = "btnCarp";
            this.btnCarp.Size = new Size(76, 34);
            this.btnCarp.TabIndex = 6;
            this.btnCarp.Text = "Çarp (×)";
            this.btnCarp.UseVisualStyleBackColor = true;
            this.btnCarp.Click += new EventHandler(this.btnCarp_Click);

            // btnBol
            this.btnBol.Location = new Point(274, 112);
            this.btnBol.Name = "btnBol";
            this.btnBol.Size = new Size(76, 34);
            this.btnBol.TabIndex = 7;
            this.btnBol.Text = "Böl (÷)";
            this.btnBol.UseVisualStyleBackColor = true;
            this.btnBol.Click += new EventHandler(this.btnBol_Click);

            // btnTemizle
            this.btnTemizle.Location = new Point(28, 158);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new Size(158, 32);
            this.btnTemizle.TabIndex = 8;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new EventHandler(this.btnTemizle_Click);

            // btnCikis
            this.btnCikis.Location = new Point(192, 158);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new Size(158, 32);
            this.btnCikis.TabIndex = 9;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = true;
            this.btnCikis.Click += new EventHandler(this.btnCikis_Click);

            // lblSonuc
            this.lblSonuc.AutoSize = true;
            this.lblSonuc.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblSonuc.ForeColor = Color.FromArgb(31, 78, 121);
            this.lblSonuc.Location = new Point(28, 210);
            this.lblSonuc.Name = "lblSonuc";
            this.lblSonuc.Size = new Size(68, 20);
            this.lblSonuc.TabIndex = 10;
            this.lblSonuc.Text = "Sonuç: -";

            // Form1
            this.AcceptButton = this.btnTopla;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(380, 255);
            this.Controls.Add(this.lblSonuc);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnBol);
            this.Controls.Add(this.btnCarp);
            this.Controls.Add(this.btnCikar);
            this.Controls.Add(this.btnTopla);
            this.Controls.Add(this.txtSayi2);
            this.Controls.Add(this.lblSayi2);
            this.Controls.Add(this.txtSayi1);
            this.Controls.Add(this.lblSayi1);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Hafta 12 Ödev — Dört İşlem Hesap Makinesi";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
