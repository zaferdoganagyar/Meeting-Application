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
    public partial class toplantikayitekrani : Form
    {
        private bool mousedown;
        public toplantikayitekrani()
        {
            InitializeComponent();
            button1.MouseDown += Button1_MouseDown;
            button1.MouseUp += Button1_MouseUp;
        }

        private void Button1_MouseUp(object sender, MouseEventArgs e)
        {
            mousedown = true;
            txt_top_kayit_kod.PasswordChar = '*';
        }

        private void Button1_MouseDown(object sender, MouseEventArgs e)
        {
            mousedown = false;
            txt_top_kayit_kod.PasswordChar = '\0';
        }

        private void btn_yeni_top_Click(object sender, EventArgs e)
        {  
        }

        private void btn_top_goster_Click(object sender, EventArgs e)
        {

            string dosyayolu = Path.Combine(Environment.CurrentDirectory, "dosya.txt");
            using(StreamReader top_sr = new StreamReader(dosyayolu))
            {
                while(!top_sr.EndOfStream)
                {
                    string top_satir = top_sr.ReadLine();
                    lb_toplantilar.Items.Add(top_satir.ToUpper());
                }
                
            }
            
        }

        private void btn_top_cıkıs_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void btn_yeni_top_Click_1(object sender, EventArgs e)
        {
            string top_isim = txt_toplanti_isim.Text;
            if (!string.IsNullOrEmpty(top_isim))
            {
                File.AppendAllText("dosya.txt", top_isim + " Katılımcılar Yukardadır ");
                File.AppendAllText("dosya.txt",Environment.NewLine);
                txt_toplanti_isim.Clear();
            }
        }
        
        private void btn_top_kayit_Click(object sender, EventArgs e)
        {
            StreamReader sr_kod = new StreamReader(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "kod.txt"));
            bool kayit = false;
            string gelen_kod_giris = sr_kod.ReadLine();
            if (txt_top_kayit_isim.Text.ToLower() == "eda" && txt_top_kayit_kod.Text == gelen_kod_giris)
            {
                kayit = true;
                string yenideger = txt_top_kayit_isim.Text;
                int seciliindex = Convert.ToInt32(txt_index_katil.Text);
                if(seciliindex != -1 && seciliindex < lb_toplantilar.Items.Count - 1)
                {
                lb_toplantilar.Items.Insert(seciliindex+1, yenideger);
                }
            }
            if (txt_top_kayit_isim.Text.ToLower() == "gamze" && txt_top_kayit_kod.Text == gelen_kod_giris)
            {
                kayit = true;
                string yenideger2 = txt_top_kayit_isim.Text;
                int seciliindex2 = Convert.ToInt32(txt_index_katil.Text);
                if(seciliindex2 != -1 && seciliindex2 < lb_toplantilar.Items.Count - 1)
                {
                    lb_toplantilar.Items.Insert(seciliindex2+1, yenideger2);
                }
            }
            if (txt_top_kayit_isim.Text.ToLower() == "yaşar" && txt_top_kayit_kod.Text == gelen_kod_giris)
            {
                kayit = true;
                string yenideger3 = txt_top_kayit_isim.Text;
                int seciliindex3 = Convert.ToInt32(txt_index_katil.Text);
                if (seciliindex3 != -1 && seciliindex3 < lb_toplantilar.Items.Count - 1)
                {
                    lb_toplantilar.Items.Insert(seciliindex3+1, yenideger3);
                }
            }
            if (txt_top_kayit_isim.Text.ToLower() == "zafer" && txt_top_kayit_kod.Text == gelen_kod_giris)
            {
                kayit = true;
                string yenideger4 = txt_top_kayit_isim.Text;
                int seciliindex4 = Convert.ToInt32(txt_index_katil.Text);
                if((seciliindex4 != -1 &&seciliindex4<lb_toplantilar.Items.Count - 1))
                {
                    lb_toplantilar.Items.Insert(seciliindex4+1, yenideger4);
                }
            }
            if (kayit == false)
            {
                MessageBox.Show("Kullanıcı adı veya şifre yanlış.","UYARI",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            txt_top_kayit_isim.Clear();
            txt_top_kayit_kod.Clear();
            txt_index_katil.Clear();
            sr_kod.Close();
            

        }

        private void btn_top_sil_Click(object sender, EventArgs e)
        {
            string silinecek = txt_index.Text;
            int a = Convert.ToInt32(silinecek);
            lb_toplantilar.Items.RemoveAt(a);
            txt_index.Clear();
        }

        private void btn_kayittamamlama_Click(object sender, EventArgs e)
        {
            StreamWriter top_sw = new StreamWriter(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dosya.txt"));
            for (int i = 0; i < lb_toplantilar.Items.Count; i++)
            {
                top_sw.WriteLine(lb_toplantilar.Items[i]);
            }
            top_sw.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
