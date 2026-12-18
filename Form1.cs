using not_hesaplayici;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace not_hesaplayıcı
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnHesapla_Click(object sender, EventArgs e)
        {
            string ad = txtOgrenciAd.Text.Trim();
            if (string.IsNullOrWhiteSpace(ad))
            {
                MessageBox.Show("Lütfen öğrenci adını girin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOgrenciAd.Focus();
                return;
            }

            if (!Ogrenci.NotGecerliMi(txtVize.Text, out double vize))
            {
                MessageBox.Show("Vize notu 0 ile 100 arasında geçerli bir sayı olmalı.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVize.Focus();
                return;
            }

            if (!Ogrenci.NotGecerliMi(txtFinal.Text, out double finalNotu))
            {
                MessageBox.Show("Final notu 0 ile 100 arasında geçerli bir sayı olmalı.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFinal.Focus();
                return;
            }

            Ogrenci ogrenci = new Ogrenci();
            ogrenci.Ad = ad;
            ogrenci.Vize = vize;
            ogrenci.FinalNotu = finalNotu;

            double ortalama = ogrenci.OrtalamaHesapla();

            lblOrtalama.Text = $"Ortalama: {ortalama:0.00}";
            lblHarfNotu.Text = $"Harf Notu: {ogrenci.HarfNotuGetir()}";
            lblDurum.Text = $"Durum ({ogrenci.Ad}): {ogrenci.DurumGetir()}";
            lblDurum.ForeColor = ogrenci.DurumGetir() == "Geçti"
    ? Color.FromArgb(21, 128, 61)
    : Color.FromArgb(185, 28, 28);

        }

    
    }
}
