namespace toplantiuygulamasison
{
    partial class gamzeform
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(gamzeform));
            this.label1 = new System.Windows.Forms.Label();
            this.dtp_gamzegun = new System.Windows.Forms.DateTimePicker();
            this.lb_gamzegunler = new System.Windows.Forms.ListBox();
            this.btn_gamzeekle = new System.Windows.Forms.Button();
            this.ımageListgamze = new System.Windows.Forms.ImageList(this.components);
            this.btn_gamzesil = new System.Windows.Forms.Button();
            this.btn_gamzekaydet = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_gamzebugün = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbl_gamzebuay = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lbl_gamzebuyil = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbl_gamzesaat = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lbl_gamzedakika = new System.Windows.Forms.Label();
            this.lbl_gamzesaniye = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.timergamze = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(12, 151);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(393, 80);
            this.label1.TabIndex = 0;
            this.label1.Text = "Hoşgeldiniz Gamze Hanım. Bu ay içerisinde uygun \r\nolduğunuz günleri tek tek seçme" +
    "niz gerekmektedir.\r\nSeçimleriniz bittikten sonra \"KAYDET\" butonuna \r\nbasınız.";
            // 
            // dtp_gamzegun
            // 
            this.dtp_gamzegun.Location = new System.Drawing.Point(465, 142);
            this.dtp_gamzegun.Name = "dtp_gamzegun";
            this.dtp_gamzegun.Size = new System.Drawing.Size(272, 22);
            this.dtp_gamzegun.TabIndex = 1;
            // 
            // lb_gamzegunler
            // 
            this.lb_gamzegunler.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.lb_gamzegunler.ForeColor = System.Drawing.Color.Red;
            this.lb_gamzegunler.FormattingEnabled = true;
            this.lb_gamzegunler.ItemHeight = 16;
            this.lb_gamzegunler.Items.AddRange(new object[] {
            "\tSEÇTİĞİNİZ GÜNLER"});
            this.lb_gamzegunler.Location = new System.Drawing.Point(465, 171);
            this.lb_gamzegunler.Name = "lb_gamzegunler";
            this.lb_gamzegunler.Size = new System.Drawing.Size(272, 324);
            this.lb_gamzegunler.TabIndex = 2;
            // 
            // btn_gamzeekle
            // 
            this.btn_gamzeekle.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_gamzeekle.ForeColor = System.Drawing.Color.Red;
            this.btn_gamzeekle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_gamzeekle.ImageIndex = 2;
            this.btn_gamzeekle.ImageList = this.ımageListgamze;
            this.btn_gamzeekle.Location = new System.Drawing.Point(756, 142);
            this.btn_gamzeekle.Name = "btn_gamzeekle";
            this.btn_gamzeekle.Size = new System.Drawing.Size(137, 49);
            this.btn_gamzeekle.TabIndex = 3;
            this.btn_gamzeekle.Text = "EKLE";
            this.btn_gamzeekle.UseVisualStyleBackColor = false;
            this.btn_gamzeekle.Click += new System.EventHandler(this.btn_gamzeekle_Click);
            // 
            // ımageListgamze
            // 
            this.ımageListgamze.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ımageListgamze.ImageStream")));
            this.ımageListgamze.TransparentColor = System.Drawing.Color.Transparent;
            this.ımageListgamze.Images.SetKeyName(0, "8542033_eraser_erase_delete_icon.png");
            this.ımageListgamze.Images.SetKeyName(1, "285657_floppy_guardar_save_icon.png");
            this.ımageListgamze.Images.SetKeyName(2, "add.png");
            // 
            // btn_gamzesil
            // 
            this.btn_gamzesil.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_gamzesil.ForeColor = System.Drawing.Color.Red;
            this.btn_gamzesil.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_gamzesil.ImageIndex = 0;
            this.btn_gamzesil.ImageList = this.ımageListgamze;
            this.btn_gamzesil.Location = new System.Drawing.Point(756, 197);
            this.btn_gamzesil.Name = "btn_gamzesil";
            this.btn_gamzesil.Size = new System.Drawing.Size(137, 49);
            this.btn_gamzesil.TabIndex = 3;
            this.btn_gamzesil.Text = "SİL";
            this.btn_gamzesil.UseVisualStyleBackColor = false;
            this.btn_gamzesil.Click += new System.EventHandler(this.btn_gamzesil_Click);
            // 
            // btn_gamzekaydet
            // 
            this.btn_gamzekaydet.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_gamzekaydet.ForeColor = System.Drawing.Color.Red;
            this.btn_gamzekaydet.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_gamzekaydet.ImageIndex = 1;
            this.btn_gamzekaydet.ImageList = this.ımageListgamze;
            this.btn_gamzekaydet.Location = new System.Drawing.Point(756, 446);
            this.btn_gamzekaydet.Name = "btn_gamzekaydet";
            this.btn_gamzekaydet.Size = new System.Drawing.Size(137, 49);
            this.btn_gamzekaydet.TabIndex = 3;
            this.btn_gamzekaydet.Text = "   KAYDET";
            this.btn_gamzekaydet.UseVisualStyleBackColor = false;
            this.btn_gamzekaydet.Click += new System.EventHandler(this.btn_gamzekaydet_Click);
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.lbl_gamzesaniye);
            this.panel1.Controls.Add(this.lbl_gamzebuyil);
            this.panel1.Controls.Add(this.lbl_gamzedakika);
            this.panel1.Controls.Add(this.lbl_gamzebuay);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.lbl_gamzesaat);
            this.panel1.Controls.Add(this.lbl_gamzebugün);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lb_gamzegunler);
            this.panel1.Controls.Add(this.btn_gamzekaydet);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btn_gamzesil);
            this.panel1.Controls.Add(this.dtp_gamzegun);
            this.panel1.Controls.Add(this.btn_gamzeekle);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(955, 516);
            this.panel1.TabIndex = 4;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Red;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(113, 308);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(145, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Bugünün Tarihi";
            // 
            // lbl_gamzebugün
            // 
            this.lbl_gamzebugün.AutoSize = true;
            this.lbl_gamzebugün.BackColor = System.Drawing.Color.Red;
            this.lbl_gamzebugün.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_gamzebugün.Location = new System.Drawing.Point(115, 343);
            this.lbl_gamzebugün.Name = "lbl_gamzebugün";
            this.lbl_gamzebugün.Size = new System.Drawing.Size(0, 25);
            this.lbl_gamzebugün.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Red;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(155, 343);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(18, 25);
            this.label4.TabIndex = 4;
            this.label4.Text = "/";
            // 
            // lbl_gamzebuay
            // 
            this.lbl_gamzebuay.AutoSize = true;
            this.lbl_gamzebuay.BackColor = System.Drawing.Color.Red;
            this.lbl_gamzebuay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_gamzebuay.Location = new System.Drawing.Point(179, 343);
            this.lbl_gamzebuay.Name = "lbl_gamzebuay";
            this.lbl_gamzebuay.Size = new System.Drawing.Size(0, 25);
            this.lbl_gamzebuay.TabIndex = 4;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Red;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(219, 343);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(18, 25);
            this.label6.TabIndex = 4;
            this.label6.Text = "/";
            // 
            // lbl_gamzebuyil
            // 
            this.lbl_gamzebuyil.AutoSize = true;
            this.lbl_gamzebuyil.BackColor = System.Drawing.Color.Red;
            this.lbl_gamzebuyil.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_gamzebuyil.Location = new System.Drawing.Point(243, 343);
            this.lbl_gamzebuyil.Name = "lbl_gamzebuyil";
            this.lbl_gamzebuyil.Size = new System.Drawing.Size(0, 25);
            this.lbl_gamzebuyil.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Red;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(115, 389);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(113, 25);
            this.label3.TabIndex = 4;
            this.label3.Text = "Şu An Saat";
            // 
            // lbl_gamzesaat
            // 
            this.lbl_gamzesaat.AutoSize = true;
            this.lbl_gamzesaat.BackColor = System.Drawing.Color.Red;
            this.lbl_gamzesaat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_gamzesaat.Location = new System.Drawing.Point(117, 424);
            this.lbl_gamzesaat.Name = "lbl_gamzesaat";
            this.lbl_gamzesaat.Size = new System.Drawing.Size(0, 25);
            this.lbl_gamzesaat.TabIndex = 4;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Red;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(157, 424);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(18, 25);
            this.label7.TabIndex = 4;
            this.label7.Text = ":";
            // 
            // lbl_gamzedakika
            // 
            this.lbl_gamzedakika.AutoSize = true;
            this.lbl_gamzedakika.BackColor = System.Drawing.Color.Red;
            this.lbl_gamzedakika.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_gamzedakika.Location = new System.Drawing.Point(181, 424);
            this.lbl_gamzedakika.Name = "lbl_gamzedakika";
            this.lbl_gamzedakika.Size = new System.Drawing.Size(0, 25);
            this.lbl_gamzedakika.TabIndex = 4;
            // 
            // lbl_gamzesaniye
            // 
            this.lbl_gamzesaniye.AutoSize = true;
            this.lbl_gamzesaniye.BackColor = System.Drawing.Color.Red;
            this.lbl_gamzesaniye.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_gamzesaniye.Location = new System.Drawing.Point(245, 424);
            this.lbl_gamzesaniye.Name = "lbl_gamzesaniye";
            this.lbl_gamzesaniye.Size = new System.Drawing.Size(0, 25);
            this.lbl_gamzesaniye.TabIndex = 4;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Red;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label10.Location = new System.Drawing.Point(221, 424);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(18, 25);
            this.label10.TabIndex = 4;
            this.label10.Text = ":";
            // 
            // timergamze
            // 
            this.timergamze.Enabled = true;
            this.timergamze.Interval = 1000;
            this.timergamze.Tick += new System.EventHandler(this.timergamze_Tick);
            // 
            // gamzeform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(955, 516);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "gamzeform";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "gamzeform";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtp_gamzegun;
        private System.Windows.Forms.ListBox lb_gamzegunler;
        private System.Windows.Forms.Button btn_gamzeekle;
        private System.Windows.Forms.ImageList ımageListgamze;
        private System.Windows.Forms.Button btn_gamzesil;
        private System.Windows.Forms.Button btn_gamzekaydet;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbl_gamzebuay;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbl_gamzebugün;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl_gamzebuyil;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lbl_gamzesaniye;
        private System.Windows.Forms.Label lbl_gamzedakika;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lbl_gamzesaat;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Timer timergamze;
    }
}