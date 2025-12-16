namespace toplantiuygulamasison
{
    partial class yasarform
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(yasarform));
            this.label1 = new System.Windows.Forms.Label();
            this.dtp_yasargun = new System.Windows.Forms.DateTimePicker();
            this.lb_yasargunler = new System.Windows.Forms.ListBox();
            this.ımageListyasar = new System.Windows.Forms.ImageList(this.components);
            this.btn_yasarekle = new System.Windows.Forms.Button();
            this.btn_yasarsil = new System.Windows.Forms.Button();
            this.btn_yasarkaydet = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_yasarbugün = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbl_yasarbuay = new System.Windows.Forms.Label();
            this.lbl_yasarbuyil = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbl_yasarsaat = new System.Windows.Forms.Label();
            this.lbl_yasardakika = new System.Windows.Forms.Label();
            this.lbl_yasarsaniye = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.timeryasar = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(24, 154);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(362, 80);
            this.label1.TabIndex = 0;
            this.label1.Text = "Hoşgeldiniz Yaşar Bey. Bu ay içerisinde uygun \r\nolduğunuz günleri tek tek seçmeni" +
    "z gerekmek-\r\ntedir. Seçimleriniz bitince \"KAYDET\" butonuna \r\nbasınız.\r\n";
            // 
            // dtp_yasargun
            // 
            this.dtp_yasargun.Location = new System.Drawing.Point(454, 152);
            this.dtp_yasargun.Name = "dtp_yasargun";
            this.dtp_yasargun.Size = new System.Drawing.Size(263, 22);
            this.dtp_yasargun.TabIndex = 1;
            // 
            // lb_yasargunler
            // 
            this.lb_yasargunler.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.lb_yasargunler.ForeColor = System.Drawing.Color.Red;
            this.lb_yasargunler.FormattingEnabled = true;
            this.lb_yasargunler.ItemHeight = 16;
            this.lb_yasargunler.Items.AddRange(new object[] {
            "\tSEÇİLEN GÜNLER"});
            this.lb_yasargunler.Location = new System.Drawing.Point(454, 181);
            this.lb_yasargunler.Name = "lb_yasargunler";
            this.lb_yasargunler.Size = new System.Drawing.Size(263, 324);
            this.lb_yasargunler.TabIndex = 2;
            // 
            // ımageListyasar
            // 
            this.ımageListyasar.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ımageListyasar.ImageStream")));
            this.ımageListyasar.TransparentColor = System.Drawing.Color.Transparent;
            this.ımageListyasar.Images.SetKeyName(0, "8542033_eraser_erase_delete_icon.png");
            this.ımageListyasar.Images.SetKeyName(1, "285657_floppy_guardar_save_icon.png");
            this.ımageListyasar.Images.SetKeyName(2, "add.png");
            // 
            // btn_yasarekle
            // 
            this.btn_yasarekle.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_yasarekle.ForeColor = System.Drawing.Color.Red;
            this.btn_yasarekle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_yasarekle.ImageIndex = 2;
            this.btn_yasarekle.ImageList = this.ımageListyasar;
            this.btn_yasarekle.Location = new System.Drawing.Point(738, 150);
            this.btn_yasarekle.Name = "btn_yasarekle";
            this.btn_yasarekle.Size = new System.Drawing.Size(134, 50);
            this.btn_yasarekle.TabIndex = 3;
            this.btn_yasarekle.Text = "EKLE";
            this.btn_yasarekle.UseVisualStyleBackColor = false;
            this.btn_yasarekle.Click += new System.EventHandler(this.btn_yasarekle_Click);
            // 
            // btn_yasarsil
            // 
            this.btn_yasarsil.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_yasarsil.ForeColor = System.Drawing.Color.Red;
            this.btn_yasarsil.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_yasarsil.ImageIndex = 0;
            this.btn_yasarsil.ImageList = this.ımageListyasar;
            this.btn_yasarsil.Location = new System.Drawing.Point(738, 206);
            this.btn_yasarsil.Name = "btn_yasarsil";
            this.btn_yasarsil.Size = new System.Drawing.Size(134, 50);
            this.btn_yasarsil.TabIndex = 3;
            this.btn_yasarsil.Text = "SİL";
            this.btn_yasarsil.UseVisualStyleBackColor = false;
            this.btn_yasarsil.Click += new System.EventHandler(this.btn_yasarsil_Click);
            // 
            // btn_yasarkaydet
            // 
            this.btn_yasarkaydet.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_yasarkaydet.ForeColor = System.Drawing.Color.Red;
            this.btn_yasarkaydet.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_yasarkaydet.ImageIndex = 1;
            this.btn_yasarkaydet.ImageList = this.ımageListyasar;
            this.btn_yasarkaydet.Location = new System.Drawing.Point(738, 455);
            this.btn_yasarkaydet.Name = "btn_yasarkaydet";
            this.btn_yasarkaydet.Size = new System.Drawing.Size(134, 50);
            this.btn_yasarkaydet.TabIndex = 3;
            this.btn_yasarkaydet.Text = "   KAYDET";
            this.btn_yasarkaydet.UseVisualStyleBackColor = false;
            this.btn_yasarkaydet.Click += new System.EventHandler(this.btn_yasarkaydet_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Red;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(113, 340);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(145, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Bugünün Tarihi";
            // 
            // lbl_yasarbugün
            // 
            this.lbl_yasarbugün.AutoSize = true;
            this.lbl_yasarbugün.BackColor = System.Drawing.Color.Red;
            this.lbl_yasarbugün.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_yasarbugün.Location = new System.Drawing.Point(123, 375);
            this.lbl_yasarbugün.Name = "lbl_yasarbugün";
            this.lbl_yasarbugün.Size = new System.Drawing.Size(0, 25);
            this.lbl_yasarbugün.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Red;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(163, 375);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(18, 25);
            this.label3.TabIndex = 4;
            this.label3.Text = "/";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Red;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(227, 375);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(18, 25);
            this.label4.TabIndex = 4;
            this.label4.Text = "/";
            // 
            // lbl_yasarbuay
            // 
            this.lbl_yasarbuay.AutoSize = true;
            this.lbl_yasarbuay.BackColor = System.Drawing.Color.Red;
            this.lbl_yasarbuay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_yasarbuay.Location = new System.Drawing.Point(187, 375);
            this.lbl_yasarbuay.Name = "lbl_yasarbuay";
            this.lbl_yasarbuay.Size = new System.Drawing.Size(0, 25);
            this.lbl_yasarbuay.TabIndex = 4;
            // 
            // lbl_yasarbuyil
            // 
            this.lbl_yasarbuyil.AutoSize = true;
            this.lbl_yasarbuyil.BackColor = System.Drawing.Color.Red;
            this.lbl_yasarbuyil.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_yasarbuyil.Location = new System.Drawing.Point(251, 375);
            this.lbl_yasarbuyil.Name = "lbl_yasarbuyil";
            this.lbl_yasarbuyil.Size = new System.Drawing.Size(0, 25);
            this.lbl_yasarbuyil.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Red;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(113, 419);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(113, 25);
            this.label5.TabIndex = 4;
            this.label5.Text = "Şu An Saat";
            // 
            // lbl_yasarsaat
            // 
            this.lbl_yasarsaat.AutoSize = true;
            this.lbl_yasarsaat.BackColor = System.Drawing.Color.Red;
            this.lbl_yasarsaat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_yasarsaat.Location = new System.Drawing.Point(123, 454);
            this.lbl_yasarsaat.Name = "lbl_yasarsaat";
            this.lbl_yasarsaat.Size = new System.Drawing.Size(0, 25);
            this.lbl_yasarsaat.TabIndex = 4;
            // 
            // lbl_yasardakika
            // 
            this.lbl_yasardakika.AutoSize = true;
            this.lbl_yasardakika.BackColor = System.Drawing.Color.Red;
            this.lbl_yasardakika.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_yasardakika.Location = new System.Drawing.Point(187, 454);
            this.lbl_yasardakika.Name = "lbl_yasardakika";
            this.lbl_yasardakika.Size = new System.Drawing.Size(0, 25);
            this.lbl_yasardakika.TabIndex = 4;
            // 
            // lbl_yasarsaniye
            // 
            this.lbl_yasarsaniye.AutoSize = true;
            this.lbl_yasarsaniye.BackColor = System.Drawing.Color.Red;
            this.lbl_yasarsaniye.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_yasarsaniye.Location = new System.Drawing.Point(251, 454);
            this.lbl_yasarsaniye.Name = "lbl_yasarsaniye";
            this.lbl_yasarsaniye.Size = new System.Drawing.Size(0, 25);
            this.lbl_yasarsaniye.TabIndex = 4;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Red;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label9.Location = new System.Drawing.Point(163, 454);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(18, 25);
            this.label9.TabIndex = 4;
            this.label9.Text = ":";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Red;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label10.Location = new System.Drawing.Point(227, 454);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(18, 25);
            this.label10.TabIndex = 4;
            this.label10.Text = ":";
            // 
            // timeryasar
            // 
            this.timeryasar.Enabled = true;
            this.timeryasar.Interval = 1000;
            this.timeryasar.Tick += new System.EventHandler(this.timeryasar_Tick);
            // 
            // yasarform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(914, 540);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lbl_yasarsaniye);
            this.Controls.Add(this.lbl_yasarbuyil);
            this.Controls.Add(this.lbl_yasardakika);
            this.Controls.Add(this.lbl_yasarbuay);
            this.Controls.Add(this.lbl_yasarsaat);
            this.Controls.Add(this.lbl_yasarbugün);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btn_yasarkaydet);
            this.Controls.Add(this.btn_yasarsil);
            this.Controls.Add(this.btn_yasarekle);
            this.Controls.Add(this.lb_yasargunler);
            this.Controls.Add(this.dtp_yasargun);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "yasarform";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "yasarform";
            this.Load += new System.EventHandler(this.yasarform_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtp_yasargun;
        private System.Windows.Forms.ListBox lb_yasargunler;
        private System.Windows.Forms.ImageList ımageListyasar;
        private System.Windows.Forms.Button btn_yasarekle;
        private System.Windows.Forms.Button btn_yasarsil;
        private System.Windows.Forms.Button btn_yasarkaydet;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl_yasarbugün;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbl_yasarbuay;
        private System.Windows.Forms.Label lbl_yasarbuyil;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbl_yasarsaat;
        private System.Windows.Forms.Label lbl_yasardakika;
        private System.Windows.Forms.Label lbl_yasarsaniye;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Timer timeryasar;
    }
}