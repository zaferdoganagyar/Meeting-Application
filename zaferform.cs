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
    public partial class zaferform : Form
    {
        public zaferform()
        {
            InitializeComponent();
        }

        private void btn_edagunlergoster_Click(object sender, EventArgs e)
        {
            string edadosya = "edadosya.txt";
            using(StreamReader eda_sr = new StreamReader(edadosya))
            {
                while (!eda_sr.EndOfStream)
                {
                    string eda_satir = eda_sr.ReadLine();
                    lb_edagunlergoster.Items.Add(eda_satir);
                }
                eda_sr.Close();
            }
            
        }

        private void btn_gamzegunlergoster_Click(object sender, EventArgs e)
        {
            string gamzedosya = "gamzedosya.txt";
            using (StreamReader gamze_sr = new StreamReader(gamzedosya))
            {
                while (!gamze_sr.EndOfStream)
                {
                    string gamze_satir = gamze_sr.ReadLine();
                    lb_gamzegunlergoster.Items.Add(gamze_satir);
                }
                gamze_sr.Close();
            }
        }

        private void btn_yasargunlergoster_Click(object sender, EventArgs e)
        {
            string yasardosya = "yasardosya.txt";
            using(StreamReader yasar_sr=new StreamReader(yasardosya))
            {
                while (!yasar_sr.EndOfStream)
                {
                    string yasar_satir = yasar_sr.ReadLine();
                    lb_yasargunlergoster.Items.Add(yasar_satir);
                }
                yasar_sr.Close();
            }
        }

        private void btn_cıkısyap_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_ayarla_Click(object sender, EventArgs e)
        {
            string top_tarih = dtp_toplantitarih.Text;
            string top_saat = dtp_toplantisaat.Text;
            StreamWriter toplantitarihi = new StreamWriter(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tarihdosyasi.txt"));
            toplantitarihi.Write(top_tarih);
            toplantitarihi.Close();
            StreamWriter toplantisaati = new StreamWriter(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "saatdosyasi.txt"));
            toplantisaati.Write(top_saat);
            toplantisaati.Close();
            MessageBox.Show("Toplantı Tarihi : " + top_tarih + "\n" + "Toplantı Saati : " + top_saat, "BİLGİLENDİRME", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void zaferform_Load(object sender, EventArgs e)
        {

        }

        private void timerzafer_Tick(object sender, EventArgs e)
        {
            lbl_zaferbugün.Text = DateTime.Now.Day.ToString();
            lbl_zaferbuay.Text = DateTime.Now.Month.ToString();
            lbl_zaferbuyil.Text = DateTime.Now.Year.ToString();
            lbl_zafersaat.Text = DateTime.Now.Hour.ToString();
            lbl_zaferdakika.Text = DateTime.Now.Minute.ToString();
            lbl_zafersaniye.Text = DateTime.Now.Second.ToString();
        }

        private void btn_anasayfa_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
