using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace toplantiuygulamasison
{
    public partial class girisformu : Form
    {
        private Random random = new Random();
        private bool mousedown;
        public girisformu()
        {
            InitializeComponent();
            btn_goster.MouseDown += Btn_goster_MouseDown;
            btn_goster.MouseUp += Btn_goster_MouseUp;

        }

        private void Btn_goster_MouseUp(object sender, MouseEventArgs e)
        {
            mousedown = true;
            txt_kod.PasswordChar = '*';
        }

        private void Btn_goster_MouseDown(object sender, MouseEventArgs e)
        {
            mousedown = false;
            txt_kod.PasswordChar = '\0';
        }

        private void btn_giris_Click(object sender, EventArgs e)
        {
            bool giris = false;
            if (txt_isim.Text.ToLower() == "eda" && txt_kod.Text == lbl_kod.Text)
            {
                giris = true;
                edaform edaform = new edaform();
                edaform.Show();
            }
            if(txt_isim.Text.ToLower()=="yaşar"&&txt_kod.Text == lbl_kod.Text)
            {
                giris = true;
                yasarform yasarform = new yasarform();
                yasarform.Show();
            }
            if (txt_isim.Text.ToLower() == "gamze" && txt_kod.Text == lbl_kod.Text)
            {
                giris = true;
                gamzeform gamzeform = new gamzeform();
                gamzeform.Show();
            }
            if (txt_isim.Text.ToLower() == "zafer" && txt_kod.Text == lbl_kod.Text)
            {
                giris = true;
                zaferform zaferform = new zaferform();
                zaferform.Show();
            }
            if (giris == false)
            {
                MessageBox.Show("Kullanıcı adı veya kod yanlış.","UYARI",MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            txt_isim.Text = string.Empty;
            txt_kod.Text = string.Empty;
        }

        private void btn_cıkısgenel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_kodolustur_Click(object sender, EventArgs e)
        {
            int kod = random.Next(100000,999999);
            lbl_kod.Text = kod.ToString();
            btn_kodolustur.Visible = false;
            StreamWriter sw_kod = new StreamWriter(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "kod.txt"));
            sw_kod.WriteLine(lbl_kod.Text);
            sw_kod.Close();
        }

        private void btn_bilgigoster_Click(object sender, EventArgs e)
        {
            StreamReader tarih_sr = new StreamReader(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tarihdosyasi.txt"));
            string geneltarih = tarih_sr.ReadLine();
            tarih_sr.Close();
            StreamReader saat_sr = new StreamReader(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "saatdosyasi.txt"));
            string genelsaat = saat_sr.ReadLine();

            MessageBox.Show("Toplanti Tarihi : " + geneltarih + "\n" + "Toplantı Saati : " + genelsaat, "BİLGİLENDİRME", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btn_goster_Click(object sender, EventArgs e)
        {

        }

        private void btn_toplantikayit_Click(object sender, EventArgs e)
        {
            toplantikayitekrani toplantikayitekrani = new toplantikayitekrani();
            toplantikayitekrani.Show();
        }
    }
}
