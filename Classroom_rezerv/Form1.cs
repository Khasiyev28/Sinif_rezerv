using System;
using System.Windows.Forms;

namespace Classroom_rezerv
{
    public partial class Form1 : Form
    {
        // Siniflərin qalan müddətlərini saxlayan dəyişənlər (dəqiqə ilə)
        private int sinifA_QalanMuddet = 0;
        private int sinifB_QalanMuddet = 0;
        private int sinifC_QalanMuddet = 0;
        private int sinifD_QalanMuddet = 0;

        public Form1()
        {
            InitializeComponent();
        }

        // Form yükləndikdə Qalan Müddət sahələrini başlat
        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateAllQalanMuddetFields();
        }

        // Bütün Qalan Müddət sahələrini yeniləyən köməkçi funksiya
        private void UpdateAllQalanMuddetFields()
        {
            // Sinif A: Qalan Müddət (textBox2)
            textBox2.Text = sinifA_QalanMuddet.ToString() + " dəqiqə";
            // Sinif B: Qalan Müddət (textBox3)
            textBox3.Text = sinifB_QalanMuddet.ToString() + " dəqiqə";
            // Sinif C: Qalan Müddət (textBox5)
            textBox5.Text = sinifC_QalanMuddet.ToString() + " dəqiqə";
            // Sinif D: Qalan Müddət (textBox7)
            textBox7.Text = sinifD_QalanMuddet.ToString() + " dəqiqə";
        }

        // Rezervasiya məntiqini icra edən ümumi funksiya
        private void RezervEt(string sinifAdi, string muddetText, string qrupAdi, ref int cariQalanMuddet, Action updateUI)
        {
            // 1. Qrup adı yoxlanılır
            if (string.IsNullOrWhiteSpace(qrupAdi))
            {
                MessageBox.Show($"Zəhmət olmasa Sinif {sinifAdi} üçün **Qrup** sahəsini doldurun.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Müddəti yoxla və rəqəmə çevir
            if (!int.TryParse(muddetText, out int muddet) || muddet <= 0)
            {
                MessageBox.Show($"Sinif {sinifAdi} üçün **Müddət** düzgün rəqəm olmalıdır və 0-dan böyük olmalıdır. (Daxil edilən: '{muddetText}')", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Rezervasiyanı icra et (Müddəti cari qalan müddətə əlavə edir)
            cariQalanMuddet += muddet;

            MessageBox.Show($"Sinif {sinifAdi} üçün '{qrupAdi}' qrupu tərəfindən {muddet} dəqiqəlik rezervasiya edildi. Qalan: {cariQalanMuddet} dəqiqə.", "Uğurlu Rezervasiya", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // 4. UI-ni yenilə
            updateUI();
        }

        // ---------------------------------------------------------------------
        // SINIF A MƏNTİQİ
        // ---------------------------------------------------------------------

        private void button1_Click(object sender, EventArgs e) // Sinif A Rezerv et
        {
            // Yeni Elementlər: Müddət (maskedTextBox1), Qrup (textBox1), Qalan Müddət (textBox2)
            RezervEt(
                "A",
                maskedTextBox1.Text.Trim(),
                textBox1.Text,
                ref sinifA_QalanMuddet,
                () => textBox2.Text = sinifA_QalanMuddet.ToString() + " dəqiqə"
            );
        }

        // ---------------------------------------------------------------------
        // SINIF B MƏNTİQİ
        // ---------------------------------------------------------------------

        private void button2_Click(object sender, EventArgs e) // Sinif B Rezerv et
        {
            // Yeni Elementlər: Müddət (maskedTextBox2), Qrup (textBox4), Qalan Müddət (textBox3)
            // Qeyd: Siz maskedTextBox1 yazmışdınız, lakin button2 mövcud olduğundan maskedTextBox2 istifadə edildi.
            RezervEt(
                "B",
                maskedTextBox2.Text.Trim(),
                textBox4.Text,
                ref sinifB_QalanMuddet,
                () => textBox3.Text = sinifB_QalanMuddet.ToString() + " dəqiqə"
            );
        }

        // ---------------------------------------------------------------------
        // SINIF C MƏNTİQİ
        // ---------------------------------------------------------------------

        private void button3_Click(object sender, EventArgs e) // Sinif C Rezerv et
        {
            // Yeni Elementlər: Müddət (maskedTextBox3), Qrup (textBox6), Qalan Müddət (textBox5)
            RezervEt(
                "C",
                maskedTextBox3.Text.Trim(),
                textBox6.Text,
                ref sinifC_QalanMuddet,
                () => textBox5.Text = sinifC_QalanMuddet.ToString() + " dəqiqə"
            );
        }

        // ---------------------------------------------------------------------
        // SINIF D MƏNTİQİ
        // ---------------------------------------------------------------------

        private void button4_Click(object sender, EventArgs e) // Sinif D Rezerv et
        {
            // Yeni Elementlər: Müddət (maskedTextBox4), Qrup (textBox8), Qalan Müddət (textBox7)
            // Qeyd: maskedTextBox8 yoxdur, ona görə növbəti mövcud element maskedTextBox4 istifadə edildi.
            RezervEt(
                "D",
                maskedTextBox4.Text.Trim(),
                textBox8.Text,
                ref sinifD_QalanMuddet,
                () => textBox7.Text = sinifD_QalanMuddet.ToString() + " dəqiqə"
            );
        }

        // İstifadə edilməyən hadisələr (lazım olsa məntiq əlavə edilə bilər)
        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e) { }
        private void maskedTextBox2_MaskInputRejected(object sender, MaskInputRejectedEventArgs e) { }
        private void maskedTextBox3_MaskInputRejected(object sender, MaskInputRejectedEventArgs e) { }
        private void maskedTextBox4_MaskInputRejected(object sender, MaskInputRejectedEventArgs e) { } // Əlavə olaraq maskedTextBox4 daxil edildi

        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { } // Əlavə olaraq textBox5 daxil edildi
        private void textBox6_TextChanged(object sender, EventArgs e) { }
        private void textBox7_TextChanged(object sender, EventArgs e) { }
        private void textBox8_TextChanged(object sender, EventArgs e) { }
    }
}