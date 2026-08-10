namespace LeeTagRpv
{
    partial class DashBoard
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashBoard));
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tbFolio = new System.Windows.Forms.TextBox();
            this.btnLeer = new System.Windows.Forms.Button();
            this.grpLectura = new System.Windows.Forms.GroupBox();
            this.btnSalir = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.grpDatabase = new System.Windows.Forms.GroupBox();
            this.tbNivBD = new System.Windows.Forms.TextBox();
            this.lblNivBD = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblPlaca = new System.Windows.Forms.Label();
            this.tbPlacaBD = new System.Windows.Forms.TextBox();
            this.pbDatabase = new System.Windows.Forms.PictureBox();
            this.grpTag = new System.Windows.Forms.GroupBox();
            this.pbTag = new System.Windows.Forms.PictureBox();
            this.lblVin = new System.Windows.Forms.Label();
            this.tbVin = new System.Windows.Forms.TextBox();
            this.lblFci = new System.Windows.Forms.Label();
            this.tbFci = new System.Windows.Forms.TextBox();
            this.btnRead = new System.Windows.Forms.Button();
            this.gbReader = new System.Windows.Forms.GroupBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.tbStatus = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.grpLectura.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.grpDatabase.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbDatabase)).BeginInit();
            this.grpTag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbTag)).BeginInit();
            this.gbReader.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(297, 27);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(165, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Lectura de tag";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(194, 44);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(140, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Folio Constancia leido";
            // 
            // tbFolio
            // 
            this.tbFolio.Location = new System.Drawing.Point(434, 35);
            this.tbFolio.Margin = new System.Windows.Forms.Padding(4);
            this.tbFolio.Name = "tbFolio";
            this.tbFolio.ReadOnly = true;
            this.tbFolio.Size = new System.Drawing.Size(192, 22);
            this.tbFolio.TabIndex = 6;
            // 
            // btnLeer
            // 
            this.btnLeer.Location = new System.Drawing.Point(0, 32);
            this.btnLeer.Margin = new System.Windows.Forms.Padding(4);
            this.btnLeer.Name = "btnLeer";
            this.btnLeer.Size = new System.Drawing.Size(100, 28);
            this.btnLeer.TabIndex = 8;
            this.btnLeer.Text = "Leer";
            this.btnLeer.UseVisualStyleBackColor = true;
            this.btnLeer.Click += new System.EventHandler(this.Iniciar);
            // 
            // grpLectura
            // 
            this.grpLectura.Controls.Add(this.label3);
            this.grpLectura.Controls.Add(this.tbFolio);
            this.grpLectura.Controls.Add(this.btnLeer);
            this.grpLectura.Location = new System.Drawing.Point(36, 211);
            this.grpLectura.Margin = new System.Windows.Forms.Padding(4);
            this.grpLectura.Name = "grpLectura";
            this.grpLectura.Padding = new System.Windows.Forms.Padding(4);
            this.grpLectura.Size = new System.Drawing.Size(654, 93);
            this.grpLectura.TabIndex = 10;
            this.grpLectura.TabStop = false;
            this.grpLectura.Text = "Lectura de tag";
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(532, 38);
            this.btnSalir.Margin = new System.Windows.Forms.Padding(4);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(107, 31);
            this.btnSalir.TabIndex = 14;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::RpvLeeTag.Properties.Resources.logorepuve200;
            this.pictureBox1.Location = new System.Drawing.Point(32, 4);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(235, 91);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(296, 56);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(332, 31);
            this.label2.TabIndex = 17;
            this.label2.Text = "Registro Público Vehicular";
            // 
            // grpDatabase
            // 
            this.grpDatabase.Controls.Add(this.tbNivBD);
            this.grpDatabase.Controls.Add(this.lblNivBD);
            this.grpDatabase.Controls.Add(this.btnSearch);
            this.grpDatabase.Controls.Add(this.lblPlaca);
            this.grpDatabase.Controls.Add(this.tbPlacaBD);
            this.grpDatabase.Controls.Add(this.pbDatabase);
            this.grpDatabase.Location = new System.Drawing.Point(36, 301);
            this.grpDatabase.Margin = new System.Windows.Forms.Padding(4);
            this.grpDatabase.Name = "grpDatabase";
            this.grpDatabase.Padding = new System.Windows.Forms.Padding(4);
            this.grpDatabase.Size = new System.Drawing.Size(654, 151);
            this.grpDatabase.TabIndex = 18;
            this.grpDatabase.TabStop = false;
            this.grpDatabase.Text = "Datos registrados";
            // 
            // tbNivBD
            // 
            this.tbNivBD.Location = new System.Drawing.Point(361, 70);
            this.tbNivBD.Margin = new System.Windows.Forms.Padding(4);
            this.tbNivBD.Name = "tbNivBD";
            this.tbNivBD.ReadOnly = true;
            this.tbNivBD.Size = new System.Drawing.Size(265, 22);
            this.tbNivBD.TabIndex = 16;
            // 
            // lblNivBD
            // 
            this.lblNivBD.AutoSize = true;
            this.lblNivBD.Location = new System.Drawing.Point(194, 70);
            this.lblNivBD.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNivBD.Name = "lblNivBD";
            this.lblNivBD.Size = new System.Drawing.Size(94, 16);
            this.lblNivBD.TabIndex = 15;
            this.lblNivBD.Text = "Niv registrado:";
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(519, 112);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(107, 31);
            this.btnSearch.TabIndex = 14;
            this.btnSearch.Text = "Buscar";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblPlaca
            // 
            this.lblPlaca.AutoSize = true;
            this.lblPlaca.Location = new System.Drawing.Point(194, 36);
            this.lblPlaca.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPlaca.Name = "lblPlaca";
            this.lblPlaca.Size = new System.Drawing.Size(109, 16);
            this.lblPlaca.TabIndex = 13;
            this.lblPlaca.Text = "Placa registrada:";
            // 
            // tbPlacaBD
            // 
            this.tbPlacaBD.Location = new System.Drawing.Point(361, 30);
            this.tbPlacaBD.Margin = new System.Windows.Forms.Padding(4);
            this.tbPlacaBD.Name = "tbPlacaBD";
            this.tbPlacaBD.Size = new System.Drawing.Size(265, 22);
            this.tbPlacaBD.TabIndex = 12;
            // 
            // pbDatabase
            // 
            this.pbDatabase.Image = ((System.Drawing.Image)(resources.GetObject("pbDatabase.Image")));
            this.pbDatabase.Location = new System.Drawing.Point(0, 33);
            this.pbDatabase.Margin = new System.Windows.Forms.Padding(4);
            this.pbDatabase.Name = "pbDatabase";
            this.pbDatabase.Size = new System.Drawing.Size(121, 72);
            this.pbDatabase.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbDatabase.TabIndex = 11;
            this.pbDatabase.TabStop = false;
            // 
            // grpTag
            // 
            this.grpTag.Controls.Add(this.pbTag);
            this.grpTag.Controls.Add(this.lblVin);
            this.grpTag.Controls.Add(this.tbVin);
            this.grpTag.Controls.Add(this.lblFci);
            this.grpTag.Controls.Add(this.tbFci);
            this.grpTag.Controls.Add(this.btnRead);
            this.grpTag.Enabled = false;
            this.grpTag.Location = new System.Drawing.Point(36, 447);
            this.grpTag.Margin = new System.Windows.Forms.Padding(4);
            this.grpTag.Name = "grpTag";
            this.grpTag.Padding = new System.Windows.Forms.Padding(4);
            this.grpTag.Size = new System.Drawing.Size(659, 144);
            this.grpTag.TabIndex = 19;
            this.grpTag.TabStop = false;
            this.grpTag.Text = "Asignacion de CI";
            // 
            // pbTag
            // 
            this.pbTag.Image = ((System.Drawing.Image)(resources.GetObject("pbTag.Image")));
            this.pbTag.Location = new System.Drawing.Point(14, 32);
            this.pbTag.Margin = new System.Windows.Forms.Padding(4);
            this.pbTag.Name = "pbTag";
            this.pbTag.Size = new System.Drawing.Size(102, 64);
            this.pbTag.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbTag.TabIndex = 10;
            this.pbTag.TabStop = false;
            // 
            // lblVin
            // 
            this.lblVin.AutoSize = true;
            this.lblVin.Location = new System.Drawing.Point(199, 32);
            this.lblVin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVin.Name = "lblVin";
            this.lblVin.Size = new System.Drawing.Size(32, 16);
            this.lblVin.TabIndex = 4;
            this.lblVin.Text = "NIV:";
            // 
            // tbVin
            // 
            this.tbVin.Location = new System.Drawing.Point(366, 32);
            this.tbVin.Margin = new System.Windows.Forms.Padding(4);
            this.tbVin.Name = "tbVin";
            this.tbVin.Size = new System.Drawing.Size(265, 22);
            this.tbVin.TabIndex = 7;
            // 
            // lblFci
            // 
            this.lblFci.AutoSize = true;
            this.lblFci.Location = new System.Drawing.Point(199, 70);
            this.lblFci.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFci.Name = "lblFci";
            this.lblFci.Size = new System.Drawing.Size(110, 16);
            this.lblFci.TabIndex = 6;
            this.lblFci.Text = "Folio Constancia:";
            // 
            // tbFci
            // 
            this.tbFci.Location = new System.Drawing.Point(366, 67);
            this.tbFci.Margin = new System.Windows.Forms.Padding(4);
            this.tbFci.Name = "tbFci";
            this.tbFci.Size = new System.Drawing.Size(265, 22);
            this.tbFci.TabIndex = 9;
            // 
            // btnRead
            // 
            this.btnRead.Location = new System.Drawing.Point(524, 107);
            this.btnRead.Margin = new System.Windows.Forms.Padding(4);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(107, 31);
            this.btnRead.TabIndex = 1;
            this.btnRead.Text = "Asignar";
            this.btnRead.UseVisualStyleBackColor = true;
            // 
            // gbReader
            // 
            this.gbReader.Controls.Add(this.btnSalir);
            this.gbReader.Controls.Add(this.btnConnect);
            this.gbReader.Controls.Add(this.tbStatus);
            this.gbReader.Controls.Add(this.lblStatus);
            this.gbReader.Location = new System.Drawing.Point(23, 103);
            this.gbReader.Margin = new System.Windows.Forms.Padding(4);
            this.gbReader.Name = "gbReader";
            this.gbReader.Padding = new System.Windows.Forms.Padding(4);
            this.gbReader.Size = new System.Drawing.Size(667, 92);
            this.gbReader.TabIndex = 20;
            this.gbReader.TabStop = false;
            this.gbReader.Text = "Lector";
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(8, 38);
            this.btnConnect.Margin = new System.Windows.Forms.Padding(4);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(107, 31);
            this.btnConnect.TabIndex = 0;
            this.btnConnect.Text = "Conectar";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // tbStatus
            // 
            this.tbStatus.Location = new System.Drawing.Point(210, 23);
            this.tbStatus.Margin = new System.Windows.Forms.Padding(4);
            this.tbStatus.Multiline = true;
            this.tbStatus.Name = "tbStatus";
            this.tbStatus.ReadOnly = true;
            this.tbStatus.Size = new System.Drawing.Size(314, 45);
            this.tbStatus.TabIndex = 10;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(145, 46);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(53, 16);
            this.lblStatus.TabIndex = 11;
            this.lblStatus.Text = "Estado:";
            // 
            // DashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(708, 606);
            this.Controls.Add(this.gbReader);
            this.Controls.Add(this.grpTag);
            this.Controls.Add(this.grpDatabase);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.grpLectura);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DashBoard";
            this.Text = "Lectura de Tag REPUVE";
            this.grpLectura.ResumeLayout(false);
            this.grpLectura.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.grpDatabase.ResumeLayout(false);
            this.grpDatabase.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbDatabase)).EndInit();
            this.grpTag.ResumeLayout(false);
            this.grpTag.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbTag)).EndInit();
            this.gbReader.ResumeLayout(false);
            this.gbReader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbFolio;
        private System.Windows.Forms.Button btnLeer;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox grpLectura;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.GroupBox grpDatabase;
        private System.Windows.Forms.TextBox tbNivBD;
        private System.Windows.Forms.Label lblNivBD;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblPlaca;
        private System.Windows.Forms.TextBox tbPlacaBD;
        private System.Windows.Forms.PictureBox pbDatabase;
        private System.Windows.Forms.GroupBox grpTag;
        private System.Windows.Forms.PictureBox pbTag;
        private System.Windows.Forms.Label lblVin;
        private System.Windows.Forms.TextBox tbVin;
        private System.Windows.Forms.Label lblFci;
        private System.Windows.Forms.TextBox tbFci;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.GroupBox gbReader;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.TextBox tbStatus;
        private System.Windows.Forms.Label lblStatus;
    }
}

