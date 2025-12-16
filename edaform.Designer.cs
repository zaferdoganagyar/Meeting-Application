namespace toplantiuygulamasison
{
    partial class edaform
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(edaform));
            this.label1 = new System.Windows.Forms.Label();
            this.dtp_edagun = new System.Windows.Forms.DateTimePicker();
            this.lb_edagunler = new System.Windows.Forms.ListBox();
            this.btn_edaekle = new System.Windows.Forms.Button();
            this.ımageListeda = new System.Windows.Forms.ImageList(this.components);
            this.btn_edasil = new System.Windows.Forms.Button();
            this.btn_edakaydet = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_bugüneda = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbl_buayeda = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbl_buyileda = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbl_edasaat = new System.Windows.Forms.Label();
            this.lbl_edasaniye = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lbl_edadakika = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.timereda = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(21, 159);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(368, 80);
            this.label1.TabIndex = 0;
            this.label1.Text = "Hoşgeldiniz Eda Hanım. Bu ay içerisinde uygun \r\nolduğunuz günleri tek tek seçmeni" +
    "z gerekmek-\r\ntedir. Seçimleriniz bittikten sonra \"KAYDET\" bu-\r\ntonuna basınız.";
            // 
            // dtp_edagun
            // 
            this.dtp_edagun.CalendarForeColor = System.Drawing.Color.Black;
            this.dtp_edagun.CalendarMonthBackground = System.Drawing.Color.Red;
            this.dtp_edagun.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dtp_edagun.CalendarTrailingForeColor = System.Drawing.Color.Lime;
            this.dtp_edagun.Location = new System.Drawing.Point(443, 130);
            this.dtp_edagun.Name = "dtp_edagun";
            this.dtp_edagun.Size = new System.Drawing.Size(263, 22);
            this.dtp_edagun.TabIndex = 1;
            // 
            // lb_edagunler
            // 
            this.lb_edagunler.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.lb_edagunler.ForeColor = System.Drawing.Color.Red;
            this.lb_edagunler.FormattingEnabled = true;
            this.lb_edagunler.ItemHeight = 16;
            this.lb_edagunler.Items.AddRange(new object[] {
            "\tSEÇİLEN GÜNLER"});
            this.lb_edagunler.Location = new System.Drawing.Point(443, 159);
            this.lb_edagunler.Name = "lb_edagunler";
            this.lb_edagunler.Size = new System.Drawing.Size(263, 308);
            this.lb_edagunler.TabIndex = 2;
            // 
            // btn_edaekle
            // 
            this.btn_edaekle.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_edaekle.ForeColor = System.Drawing.Color.Red;
            this.btn_edaekle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_edaekle.ImageIndex = 1;
            this.btn_edaekle.ImageList = this.ımageListeda;
            this.btn_edaekle.Location = new System.Drawing.Point(728, 130);
            this.btn_edaekle.Name = "btn_edaekle";
            this.btn_edaekle.Size = new System.Drawing.Size(118, 46);
            this.btn_edaekle.TabIndex = 3;
            this.btn_edaekle.Text = "EKLE";
            this.btn_edaekle.UseVisualStyleBackColor = false;
            this.btn_edaekle.Click += new System.EventHandler(this.btn_edaekle_Click);
            // 
            // ımageListeda
            // 
            this.ımageListeda.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ımageListeda.ImageStream")));
            this.ımageListeda.TransparentColor = System.Drawing.Color.Transparent;
            this.ımageListeda.Images.SetKeyName(0, "8542033_eraser_erase_delete_icon.png");
            this.ımageListeda.Images.SetKeyName(1, "add.png");
            this.ımageListeda.Images.SetKeyName(2, "285657_floppy_guardar_save_icon.png");
            // 
            // btn_edasil
            // 
            this.btn_edasil.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_edasil.ForeColor = System.Drawing.Color.Red;
            this.btn_edasil.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_edasil.ImageIndex = 0;
            this.btn_edasil.ImageList = this.ımageListeda;
            this.btn_edasil.Location = new System.Drawing.Point(728, 182);
            this.btn_edasil.Name = "btn_edasil";
            this.btn_edasil.Size = new System.Drawing.Size(118, 46);
            this.btn_edasil.TabIndex = 3;
            this.btn_edasil.Text = "SİL";
            this.btn_edasil.UseVisualStyleBackColor = false;
            this.btn_edasil.Click += new System.EventHandler(this.btn_edasil_Click);
            // 
            // btn_edakaydet
            // 
            this.btn_edakaydet.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_edakaydet.ForeColor = System.Drawing.Color.Red;
            this.btn_edakaydet.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_edakaydet.ImageIndex = 2;
            this.btn_edakaydet.ImageList = this.ımageListeda;
            this.btn_edakaydet.Location = new System.Drawing.Point(728, 421);
            this.btn_edakaydet.Name = "btn_edakaydet";
            this.btn_edakaydet.Size = new System.Drawing.Size(118, 46);
            this.btn_edakaydet.TabIndex = 3;
            this.btn_edakaydet.Text = "   KAYDET";
            this.btn_edakaydet.UseVisualStyleBackColor = false;
            this.btn_edakaydet.Click += new System.EventHandler(this.btn_edakaydet_Click);
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.lbl_edadakika);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.lbl_buayeda);
            this.panel1.Controls.Add(this.lbl_edasaniye);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.lbl_edasaat);
            this.panel1.Controls.Add(this.lbl_buyileda);
            this.panel1.Controls.Add(this.lbl_bugüneda);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lb_edagunler);
            this.panel1.Controls.Add(this.btn_edakaydet);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btn_edasil);
            this.panel1.Controls.Add(this.dtp_edagun);
            this.panel1.Controls.Add(this.btn_edaekle);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(916, 504);
            this.panel1.TabIndex = 4;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Red;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.Location = new System.Drawing.Point(114, 298);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(145, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Bugünün Tarihi\r\n";
            // 
            // lbl_bugüneda
            // 
            this.lbl_bugüneda.AutoSize = true;
            this.lbl_bugüneda.BackColor = System.Drawing.Color.Red;
            this.lbl_bugüneda.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_bugüneda.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbl_bugüneda.Location = new System.Drawing.Point(132, 336);
            this.lbl_bugüneda.Name = "lbl_bugüneda";
            this.lbl_bugüneda.Size = new System.Drawing.Size(0, 25);
            this.lbl_bugüneda.TabIndex = 4;
            this.lbl_bugüneda.Click += new System.EventHandler(this.lbl_bugüneda_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Red;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label3.Location = new System.Drawing.Point(172, 336);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(18, 25);
            this.label3.TabIndex = 4;
            this.label3.Text = "/";
            // 
            // lbl_buayeda
            // 
            this.lbl_buayeda.AutoSize = true;
            this.lbl_buayeda.BackColor = System.Drawing.Color.Red;
            this.lbl_buayeda.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_buayeda.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbl_buayeda.Location = new System.Drawing.Point(196, 336);
            this.lbl_buayeda.Name = "lbl_buayeda";
            this.lbl_buayeda.Size = new System.Drawing.Size(0, 25);
            this.lbl_buayeda.TabIndex = 4;
            this.lbl_buayeda.Click += new System.EventHandler(this.lbl_bugüneda_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Red;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label5.Location = new System.Drawing.Point(236, 336);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(18, 25);
            this.label5.TabIndex = 4;
            this.label5.Text = "/";
            // 
            // lbl_buyileda
            // 
            this.lbl_buyileda.AutoSize = true;
            this.lbl_buyileda.BackColor = System.Drawing.Color.Red;
            this.lbl_buyileda.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_buyileda.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbl_buyileda.Location = new System.Drawing.Point(260, 336);
            this.lbl_buyileda.Name = "lbl_buyileda";
            this.lbl_buyileda.Size = new System.Drawing.Size(0, 25);
            this.lbl_buyileda.TabIndex = 4;
            this.lbl_buyileda.Click += new System.EventHandler(this.lbl_bugüneda_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Red;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label4.Location = new System.Drawing.Point(114, 379);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 25);
            this.label4.TabIndex = 4;
            this.label4.Text = "Şu An Saat\r\n";
            // 
            // lbl_edasaat
            // 
            this.lbl_edasaat.AutoSize = true;
            this.lbl_edasaat.BackColor = System.Drawing.Color.Red;
            this.lbl_edasaat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_edasaat.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbl_edasaat.Location = new System.Drawing.Point(132, 435);
            this.lbl_edasaat.Name = "lbl_edasaat";
            this.lbl_edasaat.Size = new System.Drawing.Size(0, 25);
            this.lbl_edasaat.TabIndex = 4;
            this.lbl_edasaat.Click += new System.EventHandler(this.lbl_bugüneda_Click);
            // 
            // lbl_edasaniye
            // 
            this.lbl_edasaniye.AutoSize = true;
            this.lbl_edasaniye.BackColor = System.Drawing.Color.Red;
            this.lbl_edasaniye.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_edasaniye.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbl_edasaniye.Location = new System.Drawing.Point(260, 435);
            this.lbl_edasaniye.Name = "lbl_edasaniye";
            this.lbl_edasaniye.Size = new System.Drawing.Size(0, 25);
            this.lbl_edasaniye.TabIndex = 4;
            this.lbl_edasaniye.Click += new System.EventHandler(this.lbl_bugüneda_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Red;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label8.Location = new System.Drawing.Point(172, 435);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(18, 25);
            this.label8.TabIndex = 4;
            this.label8.Text = ":";
            // 
            // lbl_edadakika
            // 
            this.lbl_edadakika.AutoSize = true;
            this.lbl_edadakika.BackColor = System.Drawing.Color.Red;
            this.lbl_edadakika.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_edadakika.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbl_edadakika.Location = new System.Drawing.Point(196, 435);
            this.lbl_edadakika.Name = "lbl_edadakika";
            this.lbl_edadakika.Size = new System.Drawing.Size(0, 25);
            this.lbl_edadakika.TabIndex = 4;
            this.lbl_edadakika.Click += new System.EventHandler(this.lbl_bugüneda_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Red;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label10.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label10.Location = new System.Drawing.Point(236, 435);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(18, 25);
            this.label10.TabIndex = 4;
            this.label10.Text = ":";
            // 
            // timereda
            // 
            this.timereda.Enabled = true;
            this.timereda.Interval = 1000;
            this.timereda.Tick += new System.EventHandler(this.timereda_Tick);
            // 
            // edaform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(916, 504);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "edaform";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "edaform";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtp_edagun;
        private System.Windows.Forms.ListBox lb_edagunler;
        private System.Windows.Forms.Button btn_edaekle;
        private System.Windows.Forms.ImageList ımageListeda;
        private System.Windows.Forms.Button btn_edasil;
        private System.Windows.Forms.Button btn_edakaydet;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbl_bugüneda;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbl_buayeda;
        private System.Windows.Forms.Label lbl_buyileda;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lbl_edadakika;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lbl_edasaniye;
        private System.Windows.Forms.Label lbl_edasaat;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Timer timereda;
    }
}