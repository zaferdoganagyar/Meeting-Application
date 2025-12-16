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
    public partial class gamzeform : Form
    {
        public gamzeform()
        {
            InitializeComponent();
        }

        private void btn_gamzeekle_Click(object sender, EventArgs e)
        {
            string gamzegun = dtp_gamzegun.Text;
            lb_gamzegunler.Items.Add(gamzegun);
        }

        private void btn_gamzesil_Click(object sender, EventArgs e)
        {
            string gamzegunsil = dtp_gamzegun.Text;
            lb_gamzegunler.Items.Remove(gamzegunsil);
        }

        private void btn_gamzekaydet_Click(object sender, EventArgs e)
        {
            StreamWriter gamze_sw = new StreamWriter(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "gamzedosya.txt"));
            for (int i = 0; i < lb_gamzegunler.Items.Count; i++) 
            {
                gamze_sw.WriteLine(lb_gamzegunler.Items[i]);
            }
            gamze_sw.Close();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void timergamze_Tick(object sender, EventArgs e)
        {
            lbl_gamzebugün.Text = DateTime.Now.Day.ToString();
            lbl_gamzebuay.Text = DateTime.Now.Month.ToString();
            lbl_gamzebuyil.Text = DateTime.Now.Year.ToString();
            lbl_gamzesaat.Text = DateTime.Now.Hour.ToString();
            lbl_gamzedakika.Text = DateTime.Now.Minute.ToString();
            lbl_gamzesaniye.Text = DateTime.Now.Second.ToString();
        }
    }
}
