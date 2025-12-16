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
    public partial class yasarform : Form
    {
        public yasarform()
        {
            InitializeComponent();
        }

        private void btn_yasarekle_Click(object sender, EventArgs e)
        {
            string yasargun = dtp_yasargun.Text;
            lb_yasargunler.Items.Add(yasargun);
        }

        private void btn_yasarsil_Click(object sender, EventArgs e)
        {
            string yasargunsil = dtp_yasargun.Text;
            lb_yasargunler.Items.Remove(yasargunsil);
        }

        private void btn_yasarkaydet_Click(object sender, EventArgs e)
        {
            StreamWriter yasar_sw = new StreamWriter(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "yasardosya.txt"));
            for (int i = 0; i < lb_yasargunler.Items.Count; i++) 
            {
                yasar_sw.WriteLine(lb_yasargunler.Items[i]);
            }
            yasar_sw.Close();
            this.Hide();
        }

        private void yasarform_Load(object sender, EventArgs e)
        {

        }

        private void timeryasar_Tick(object sender, EventArgs e)
        {
            lbl_yasarbugün.Text = DateTime.Now.Day.ToString();
            lbl_yasarbuay.Text = DateTime.Now.Month.ToString();
            lbl_yasarbuyil.Text = DateTime.Now.Year.ToString();
            lbl_yasarsaat.Text = DateTime.Now.Hour.ToString();
            lbl_yasardakika.Text = DateTime.Now.Minute.ToString();
            lbl_yasarsaniye.Text = DateTime.Now.Second.ToString();
        }
    }
}
