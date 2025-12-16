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
    public partial class edaform : Form
    {
        public edaform()
        {
            InitializeComponent();
        }

        private void btn_edaekle_Click(object sender, EventArgs e)
        {
            string edagun = dtp_edagun.Text;
            lb_edagunler.Items.Add(edagun);
        }

        private void btn_edasil_Click(object sender, EventArgs e)
        {
            string edagunsil = dtp_edagun.Text;
            lb_edagunler.Items.Remove(edagunsil);
        }

        private void btn_edakaydet_Click(object sender, EventArgs e)
        {
            StreamWriter eda_sw = new StreamWriter(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "edadosya.txt"));
            for(int i=0;i<lb_edagunler.Items.Count;i++)
            {
                eda_sw.WriteLine(lb_edagunler.Items[i]);
            }
            eda_sw.Close();
            this.Hide();
        }

        private void lbl_bugüneda_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void timereda_Tick(object sender, EventArgs e)
        {
            lbl_bugüneda.Text = DateTime.Now.Day.ToString();
            lbl_buayeda.Text = DateTime.Now.Month.ToString();
            lbl_buyileda.Text = DateTime.Now.Year.ToString();
            lbl_edasaat.Text = DateTime.Now.Hour.ToString();
            lbl_edadakika.Text = DateTime.Now.Minute.ToString();
            lbl_edasaniye.Text = DateTime.Now.Second.ToString();
        }
    }
}
