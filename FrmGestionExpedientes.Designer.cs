namespace TRABAJO_P
{
    partial class FrmGestionExpedientes
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmGestionExpedientes));
            lblregistrodeexpedientes = new Label();
            lblcodigo = new Label();
            lblnumerodedocumento = new Label();
            lblremitente = new Label();
            lblasunto = new Label();
            lbltipodedocumento = new Label();
            txtcodigo = new TextBox();
            txtremitente = new TextBox();
            txtasunto = new TextBox();
            txtnumerodeldocumento = new TextBox();
            cbtipodedocumento = new ComboBox();
            bttvalidar = new Button();
            bttregistrar = new Button();
            txasalida = new DataGridView();
            dgvcodigo = new DataGridViewTextBoxColumn();
            dgvremitente = new DataGridViewTextBoxColumn();
            dgvasunto = new DataGridViewTextBoxColumn();
            dgvtipodedocumento = new DataGridViewTextBoxColumn();
            dgvnumerodeldocumento = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)txasalida).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            lblregistrodeexpedientes.AutoSize = true;
            lblregistrodeexpedientes.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblregistrodeexpedientes.Location = new Point(82, 25);
            lblregistrodeexpedientes.Name = "lblregistrodeexpedientes";
            lblregistrodeexpedientes.Size = new Size(312, 32);
            lblregistrodeexpedientes.TabIndex = 0;
            lblregistrodeexpedientes.Text = "REGISTRO DE EXPEDIENTES";
            lblcodigo.AutoSize = true;
            lblcodigo.Font = new Font("Segoe UI", 12F);
            lblcodigo.Location = new Point(46, 108);
            lblcodigo.Name = "lblcodigo";
            lblcodigo.Size = new Size(73, 21);
            lblcodigo.TabIndex = 1;
            lblcodigo.Text = "CÓDIGO:";
            lblnumerodedocumento.AutoSize = true;
            lblnumerodedocumento.Font = new Font("Segoe UI", 12F);
            lblnumerodedocumento.Location = new Point(46, 249);
            lblnumerodedocumento.Name = "lblnumerodedocumento";
            lblnumerodedocumento.Size = new Size(212, 21);
            lblnumerodedocumento.TabIndex = 2;
            lblnumerodedocumento.Text = "NUMERO DEL DOCUMENTO:";
            lblnumerodedocumento.Click += label3_Click;
            lblremitente.AutoSize = true;
            lblremitente.Font = new Font("Segoe UI", 12F);
            lblremitente.Location = new Point(46, 140);
            lblremitente.Name = "lblremitente";
            lblremitente.Size = new Size(93, 21);
            lblremitente.TabIndex = 3;
            lblremitente.Text = "REMITENTE:";
            lblasunto.AutoSize = true;
            lblasunto.Font = new Font("Segoe UI", 12F);
            lblasunto.Location = new Point(46, 174);
            lblasunto.Name = "lblasunto";
            lblasunto.Size = new Size(74, 21);
            lblasunto.TabIndex = 4;
            lblasunto.Text = "ASUNTO:";
            lbltipodedocumento.AutoSize = true;
            lbltipodedocumento.Font = new Font("Segoe UI", 12F);
            lbltipodedocumento.Location = new Point(46, 207);
            lbltipodedocumento.Name = "lbltipodedocumento";
            lbltipodedocumento.Size = new Size(170, 21);
            lbltipodedocumento.TabIndex = 5;
            lbltipodedocumento.Text = "TIPO DE DOCUMENTO:";
            txtcodigo.Font = new Font("Segoe UI", 12F);
            txtcodigo.Location = new Point(264, 105);
            txtcodigo.Name = "txtcodigo";
            txtcodigo.Size = new Size(196, 29);
            txtcodigo.TabIndex = 6;
            txtremitente.Font = new Font("Segoe UI", 12F);
            txtremitente.Location = new Point(264, 137);
            txtremitente.Name = "txtremitente";
            txtremitente.Size = new Size(196, 29);
            txtremitente.TabIndex = 7;
            txtasunto.Font = new Font("Segoe UI", 12F);
            txtasunto.Location = new Point(264, 172);
            txtasunto.Name = "txtasunto";
            txtasunto.Size = new Size(299, 29);
            txtasunto.TabIndex = 8;
            txtnumerodeldocumento.Font = new Font("Segoe UI", 12F);
            txtnumerodeldocumento.Location = new Point(264, 246);
            txtnumerodeldocumento.Name = "txtnumerodeldocumento";
            txtnumerodeldocumento.Size = new Size(196, 29);
            txtnumerodeldocumento.TabIndex = 9;
            txtnumerodeldocumento.TextChanged += txtnumerodeldocumento_TextChanged;
            cbtipodedocumento.DropDownStyle = ComboBoxStyle.DropDownList;
            cbtipodedocumento.Font = new Font("Segoe UI", 12F);
            cbtipodedocumento.FormattingEnabled = true;
            cbtipodedocumento.Items.AddRange(new object[] { "DNI", "RUC" });
            cbtipodedocumento.Location = new Point(264, 207);
            cbtipodedocumento.Name = "cbtipodedocumento";
            cbtipodedocumento.Size = new Size(196, 29);
            cbtipodedocumento.TabIndex = 10;
            bttvalidar.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bttvalidar.Location = new Point(593, 108);
            bttvalidar.Name = "bttvalidar";
            bttvalidar.Size = new Size(142, 68);
            bttvalidar.TabIndex = 11;
            bttvalidar.Text = "VALIDAR";
            bttvalidar.UseVisualStyleBackColor = true;
            bttvalidar.Click += bttvalidar_Click;
            bttregistrar.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bttregistrar.Location = new Point(593, 207);
            bttregistrar.Name = "bttregistrar";
            bttregistrar.Size = new Size(142, 68);
            bttregistrar.TabIndex = 12;
            bttregistrar.Text = "REGISTRAR";
            bttregistrar.UseVisualStyleBackColor = true;
            bttregistrar.Click += bttregistrar_Click;
            txasalida.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            txasalida.Columns.AddRange(new DataGridViewColumn[] { dgvcodigo, dgvremitente, dgvasunto, dgvtipodedocumento, dgvnumerodeldocumento, Column1 });
            txasalida.Location = new Point(46, 292);
            txasalida.Name = "txasalida";
            txasalida.Size = new Size(689, 178);
            txasalida.TabIndex = 13;
            dgvcodigo.HeaderText = "CÓDIGO";
            dgvcodigo.Name = "dgvcodigo";
            dgvremitente.HeaderText = "REMITENTE";
            dgvremitente.Name = "dgvremitente";
            dgvasunto.HeaderText = "ASUNTO";
            dgvasunto.Name = "dgvasunto";
            dgvtipodedocumento.HeaderText = "DNI/RUC";
            dgvtipodedocumento.Name = "dgvtipodedocumento";
            dgvnumerodeldocumento.HeaderText = "NUMERO DEL DOCUMENTO";
            dgvnumerodeldocumento.Name = "dgvnumerodeldocumento";
            Column1.HeaderText = "VALIDACIÓN";
            Column1.Name = "Column1";
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Location = new Point(448, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(260, 104);
            pictureBox1.TabIndex = 14;
            pictureBox1.TabStop = false;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 489);
            Controls.Add(pictureBox1);
            Controls.Add(txasalida);
            Controls.Add(bttregistrar);
            Controls.Add(bttvalidar);
            Controls.Add(cbtipodedocumento);
            Controls.Add(txtnumerodeldocumento);
            Controls.Add(txtasunto);
            Controls.Add(txtremitente);
            Controls.Add(txtcodigo);
            Controls.Add(lbltipodedocumento);
            Controls.Add(lblasunto);
            Controls.Add(lblremitente);
            Controls.Add(lblnumerodedocumento);
            Controls.Add(lblcodigo);
            Controls.Add(lblregistrodeexpedientes);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmGestionExpedientes";
            Text = "FrmGestionExpedientes";
            FormClosing += FrmGestionExpedientes_FormClosing;
            Load += FrmGestionExpedientes_Load;
            ((System.ComponentModel.ISupportInitialize)txasalida).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblregistrodeexpedientes;
        private Label lblcodigo;
        private Label lblnumerodedocumento;
        private Label lblremitente;
        private Label lblasunto;
        private Label lbltipodedocumento;
        private TextBox txtcodigo;
        private TextBox txtremitente;
        private TextBox txtasunto;
        private TextBox txtnumerodeldocumento;
        private ComboBox cbtipodedocumento;
        private Button bttvalidar;
        private Button bttregistrar;
        private DataGridView txasalida;
        private PictureBox pictureBox1;
        private DataGridViewTextBoxColumn dgvcodigo;
        private DataGridViewTextBoxColumn dgvremitente;
        private DataGridViewTextBoxColumn dgvasunto;
        private DataGridViewTextBoxColumn dgvtipodedocumento;
        private DataGridViewTextBoxColumn dgvnumerodeldocumento;
        private DataGridViewTextBoxColumn Column1;
    }
}