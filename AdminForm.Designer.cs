namespace ParkingProba
{
    partial class FormAdmin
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.dtpOd = new System.Windows.Forms.DateTimePicker();
            this.dtpDo = new System.Windows.Forms.DateTimePicker();
            this.btnFiltriraj = new Guna.UI2.WinForms.Guna2Button();
            this.lblUkupnaZarada = new System.Windows.Forms.Label();
            this.lblProsecnoVreme = new System.Windows.Forms.Label();
            this.lblUkupanBrojParkiranja = new System.Windows.Forms.Label();
            this.btnOsvezi = new Guna.UI2.WinForms.Guna2Button();
            this.chartZarada = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartProsekVremena = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartBrojParkiranja = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            this.guna2Separator2 = new Guna.UI2.WinForms.Guna2Separator();
            this.txtNovaCena = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnPromeniCenu = new Guna.UI2.WinForms.Guna2Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartZarada)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartProsekVremena)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartBrojParkiranja)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpOd
            // 
            this.dtpOd.Location = new System.Drawing.Point(44, 146);
            this.dtpOd.Name = "dtpOd";
            this.dtpOd.Size = new System.Drawing.Size(200, 20);
            this.dtpOd.TabIndex = 0;
            // 
            // dtpDo
            // 
            this.dtpDo.Location = new System.Drawing.Point(44, 236);
            this.dtpDo.Name = "dtpDo";
            this.dtpDo.Size = new System.Drawing.Size(200, 20);
            this.dtpDo.TabIndex = 1;
            // 
            // btnFiltriraj
            // 
            this.btnFiltriraj.AutoRoundedCorners = true;
            this.btnFiltriraj.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnFiltriraj.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnFiltriraj.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnFiltriraj.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnFiltriraj.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnFiltriraj.ForeColor = System.Drawing.Color.White;
            this.btnFiltriraj.Location = new System.Drawing.Point(44, 304);
            this.btnFiltriraj.Name = "btnFiltriraj";
            this.btnFiltriraj.Size = new System.Drawing.Size(178, 39);
            this.btnFiltriraj.TabIndex = 2;
            this.btnFiltriraj.Text = "Filtriraj Po datumu";
            this.btnFiltriraj.Click += new System.EventHandler(this.btnFiltriraj_Click_1);
            // 
            // lblUkupnaZarada
            // 
            this.lblUkupnaZarada.AutoSize = true;
            this.lblUkupnaZarada.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUkupnaZarada.Location = new System.Drawing.Point(549, 147);
            this.lblUkupnaZarada.Name = "lblUkupnaZarada";
            this.lblUkupnaZarada.Size = new System.Drawing.Size(66, 24);
            this.lblUkupnaZarada.TabIndex = 3;
            this.lblUkupnaZarada.Text = "label1";
            // 
            // lblProsecnoVreme
            // 
            this.lblProsecnoVreme.AutoSize = true;
            this.lblProsecnoVreme.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProsecnoVreme.Location = new System.Drawing.Point(549, 319);
            this.lblProsecnoVreme.Name = "lblProsecnoVreme";
            this.lblProsecnoVreme.Size = new System.Drawing.Size(66, 24);
            this.lblProsecnoVreme.TabIndex = 4;
            this.lblProsecnoVreme.Text = "label1";
            // 
            // lblUkupanBrojParkiranja
            // 
            this.lblUkupanBrojParkiranja.AutoSize = true;
            this.lblUkupanBrojParkiranja.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUkupanBrojParkiranja.Location = new System.Drawing.Point(549, 233);
            this.lblUkupanBrojParkiranja.Name = "lblUkupanBrojParkiranja";
            this.lblUkupanBrojParkiranja.Size = new System.Drawing.Size(66, 24);
            this.lblUkupanBrojParkiranja.TabIndex = 5;
            this.lblUkupanBrojParkiranja.Text = "label1";
            // 
            // btnOsvezi
            // 
            this.btnOsvezi.AutoRoundedCorners = true;
            this.btnOsvezi.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnOsvezi.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnOsvezi.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnOsvezi.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnOsvezi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnOsvezi.ForeColor = System.Drawing.Color.White;
            this.btnOsvezi.Location = new System.Drawing.Point(1683, 735);
            this.btnOsvezi.Name = "btnOsvezi";
            this.btnOsvezi.Size = new System.Drawing.Size(178, 39);
            this.btnOsvezi.TabIndex = 8;
            this.btnOsvezi.Text = "Osvezi";
            this.btnOsvezi.Click += new System.EventHandler(this.btnOsvezi_Click_1);
            // 
            // chartZarada
            // 
            chartArea1.Name = "ChartArea1";
            this.chartZarada.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartZarada.Legends.Add(legend1);
            this.chartZarada.Location = new System.Drawing.Point(18, 489);
            this.chartZarada.Name = "chartZarada";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartZarada.Series.Add(series1);
            this.chartZarada.Size = new System.Drawing.Size(500, 300);
            this.chartZarada.TabIndex = 9;
            this.chartZarada.Text = "chart1";
            // 
            // chartProsekVremena
            // 
            chartArea2.Name = "ChartArea1";
            this.chartProsekVremena.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartProsekVremena.Legends.Add(legend2);
            this.chartProsekVremena.Location = new System.Drawing.Point(582, 489);
            this.chartProsekVremena.Name = "chartProsekVremena";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartProsekVremena.Series.Add(series2);
            this.chartProsekVremena.Size = new System.Drawing.Size(500, 300);
            this.chartProsekVremena.TabIndex = 10;
            this.chartProsekVremena.Text = "chart1";
            // 
            // chartBrojParkiranja
            // 
            chartArea3.Name = "ChartArea1";
            this.chartBrojParkiranja.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chartBrojParkiranja.Legends.Add(legend3);
            this.chartBrojParkiranja.Location = new System.Drawing.Point(1146, 489);
            this.chartBrojParkiranja.Name = "chartBrojParkiranja";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chartBrojParkiranja.Series.Add(series3);
            this.chartBrojParkiranja.Size = new System.Drawing.Size(500, 300);
            this.chartBrojParkiranja.TabIndex = 11;
            this.chartBrojParkiranja.Text = "chart1";
            // 
            // guna2Separator1
            // 
            this.guna2Separator1.Location = new System.Drawing.Point(553, 197);
            this.guna2Separator1.Name = "guna2Separator1";
            this.guna2Separator1.Size = new System.Drawing.Size(489, 10);
            this.guna2Separator1.TabIndex = 12;
            // 
            // guna2Separator2
            // 
            this.guna2Separator2.Location = new System.Drawing.Point(553, 283);
            this.guna2Separator2.Name = "guna2Separator2";
            this.guna2Separator2.Size = new System.Drawing.Size(489, 10);
            this.guna2Separator2.TabIndex = 13;
            // 
            // txtNovaCena
            // 
            this.txtNovaCena.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNovaCena.DefaultText = "";
            this.txtNovaCena.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtNovaCena.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtNovaCena.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNovaCena.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNovaCena.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNovaCena.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNovaCena.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNovaCena.Location = new System.Drawing.Point(1461, 135);
            this.txtNovaCena.Name = "txtNovaCena";
            this.txtNovaCena.PlaceholderText = "";
            this.txtNovaCena.SelectedText = "";
            this.txtNovaCena.Size = new System.Drawing.Size(400, 36);
            this.txtNovaCena.TabIndex = 6;
            this.txtNovaCena.TextChanged += new System.EventHandler(this.txtNovaCena_TextChanged);
            // 
            // btnPromeniCenu
            // 
            this.btnPromeniCenu.AutoRoundedCorners = true;
            this.btnPromeniCenu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPromeniCenu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPromeniCenu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPromeniCenu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPromeniCenu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnPromeniCenu.ForeColor = System.Drawing.Color.White;
            this.btnPromeniCenu.Location = new System.Drawing.Point(1683, 197);
            this.btnPromeniCenu.Name = "btnPromeniCenu";
            this.btnPromeniCenu.Size = new System.Drawing.Size(178, 39);
            this.btnPromeniCenu.TabIndex = 7;
            this.btnPromeniCenu.Text = "Promeni Cenu";
            this.btnPromeniCenu.Click += new System.EventHandler(this.btnPromeniCenu_Click_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(40, 99);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(151, 24);
            this.label1.TabIndex = 14;
            this.label1.Text = "Pocetni Datum:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(40, 189);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(139, 24);
            this.label2.TabIndex = 15;
            this.label2.Text = "Krajnji Datum:";
            // 
            // FormAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(2012, 801);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.guna2Separator2);
            this.Controls.Add(this.guna2Separator1);
            this.Controls.Add(this.chartBrojParkiranja);
            this.Controls.Add(this.chartProsekVremena);
            this.Controls.Add(this.chartZarada);
            this.Controls.Add(this.btnOsvezi);
            this.Controls.Add(this.btnPromeniCenu);
            this.Controls.Add(this.txtNovaCena);
            this.Controls.Add(this.lblUkupanBrojParkiranja);
            this.Controls.Add(this.lblProsecnoVreme);
            this.Controls.Add(this.lblUkupnaZarada);
            this.Controls.Add(this.btnFiltriraj);
            this.Controls.Add(this.dtpDo);
            this.Controls.Add(this.dtpOd);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormAdmin";
            this.Text = "AdminForm";
            ((System.ComponentModel.ISupportInitialize)(this.chartZarada)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartProsekVremena)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartBrojParkiranja)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpOd;
        private System.Windows.Forms.DateTimePicker dtpDo;
        private Guna.UI2.WinForms.Guna2Button btnFiltriraj;
        private System.Windows.Forms.Label lblUkupnaZarada;
        private System.Windows.Forms.Label lblProsecnoVreme;
        private System.Windows.Forms.Label lblUkupanBrojParkiranja;
        private Guna.UI2.WinForms.Guna2Button btnOsvezi;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartZarada;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartProsekVremena;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBrojParkiranja;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator2;
        private Guna.UI2.WinForms.Guna2TextBox txtNovaCena;
        private Guna.UI2.WinForms.Guna2Button btnPromeniCenu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}