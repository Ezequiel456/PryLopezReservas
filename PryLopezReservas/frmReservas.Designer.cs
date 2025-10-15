namespace PryLopezReservas
{
    partial class frmReservasDeCabañas
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gboxTipoDeCabañas = new GroupBox();
            cmbPersonas = new ComboBox();
            txtDias = new NumericUpDown();
            cmbTipo = new ComboBox();
            lblDias = new Label();
            lblPersonas = new Label();
            lblTipo = new Label();
            gboxFormasDePago = new GroupBox();
            cmbTarjetas = new ComboBox();
            optTarjeta = new RadioButton();
            optEfectivo = new RadioButton();
            lblTarjetas = new Label();
            gboxAdicionales = new GroupBox();
            chkTelevisor = new CheckBox();
            chkCocina = new CheckBox();
            chkHeladera = new CheckBox();
            gboxTitulares = new GroupBox();
            txtTelefono = new TextBox();
            txtNombre = new TextBox();
            lblTelefono = new Label();
            lblNombre = new Label();
            btnAceptar = new Button();
            btnCancelar = new Button();
            gboxTipoDeCabañas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtDias).BeginInit();
            gboxFormasDePago.SuspendLayout();
            gboxAdicionales.SuspendLayout();
            gboxTitulares.SuspendLayout();
            SuspendLayout();
            // 
            // gboxTipoDeCabañas
            // 
            gboxTipoDeCabañas.Controls.Add(cmbPersonas);
            gboxTipoDeCabañas.Controls.Add(txtDias);
            gboxTipoDeCabañas.Controls.Add(cmbTipo);
            gboxTipoDeCabañas.Controls.Add(lblDias);
            gboxTipoDeCabañas.Controls.Add(lblPersonas);
            gboxTipoDeCabañas.Controls.Add(lblTipo);
            gboxTipoDeCabañas.Location = new Point(55, 12);
            gboxTipoDeCabañas.Name = "gboxTipoDeCabañas";
            gboxTipoDeCabañas.Size = new Size(776, 108);
            gboxTipoDeCabañas.TabIndex = 0;
            gboxTipoDeCabañas.TabStop = false;
            gboxTipoDeCabañas.Text = "Tipo de Cabañas";
            gboxTipoDeCabañas.Enter += groupBox1_Enter;
            // 
            // cmbPersonas
            // 
            cmbPersonas.FormattingEnabled = true;
            cmbPersonas.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "1000" });
            cmbPersonas.Location = new Point(399, 44);
            cmbPersonas.Name = "cmbPersonas";
            cmbPersonas.Size = new Size(120, 23);
            cmbPersonas.TabIndex = 6;
            // 
            // txtDias
            // 
            txtDias.Location = new Point(609, 44);
            txtDias.Name = "txtDias";
            txtDias.Size = new Size(120, 23);
            txtDias.TabIndex = 5;
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Cabaña de Madera", "Cabaña de Piedra", "Cabaña de Troncos", "Cabaña PreFabricadas" });
            cmbTipo.Location = new Point(80, 47);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(121, 23);
            cmbTipo.TabIndex = 3;
            // 
            // lblDias
            // 
            lblDias.AutoSize = true;
            lblDias.Location = new Point(574, 47);
            lblDias.Name = "lblDias";
            lblDias.Size = new Size(29, 15);
            lblDias.TabIndex = 2;
            lblDias.Text = "Dias";
            // 
            // lblPersonas
            // 
            lblPersonas.AutoSize = true;
            lblPersonas.Location = new Point(339, 47);
            lblPersonas.Name = "lblPersonas";
            lblPersonas.Size = new Size(54, 15);
            lblPersonas.TabIndex = 1;
            lblPersonas.Text = "Personas";
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(33, 47);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(30, 15);
            lblTipo.TabIndex = 0;
            lblTipo.Text = "Tipo";
            // 
            // gboxFormasDePago
            // 
            gboxFormasDePago.Controls.Add(cmbTarjetas);
            gboxFormasDePago.Controls.Add(optTarjeta);
            gboxFormasDePago.Controls.Add(optEfectivo);
            gboxFormasDePago.Controls.Add(lblTarjetas);
            gboxFormasDePago.Location = new Point(351, 126);
            gboxFormasDePago.Name = "gboxFormasDePago";
            gboxFormasDePago.Size = new Size(521, 100);
            gboxFormasDePago.TabIndex = 1;
            gboxFormasDePago.TabStop = false;
            gboxFormasDePago.Text = "Formas de Pago";
            // 
            // cmbTarjetas
            // 
            cmbTarjetas.FormattingEnabled = true;
            cmbTarjetas.Items.AddRange(new object[] { "(N)Naranja", "(V)Visa", "(U)Uala", "(M)Mercado Libre", "(CHQ Tercero)Cheque" });
            cmbTarjetas.Location = new Point(173, 70);
            cmbTarjetas.Name = "cmbTarjetas";
            cmbTarjetas.Size = new Size(187, 23);
            cmbTarjetas.TabIndex = 5;
            // 
            // optTarjeta
            // 
            optTarjeta.AutoSize = true;
            optTarjeta.Location = new Point(23, 60);
            optTarjeta.Name = "optTarjeta";
            optTarjeta.Size = new Size(64, 19);
            optTarjeta.TabIndex = 4;
            optTarjeta.TabStop = true;
            optTarjeta.Text = "Tarjetas";
            optTarjeta.UseVisualStyleBackColor = true;
            // 
            // optEfectivo
            // 
            optEfectivo.AutoSize = true;
            optEfectivo.Location = new Point(23, 35);
            optEfectivo.Name = "optEfectivo";
            optEfectivo.Size = new Size(67, 19);
            optEfectivo.TabIndex = 3;
            optEfectivo.TabStop = true;
            optEfectivo.Text = "Efectivo";
            optEfectivo.UseVisualStyleBackColor = true;
            // 
            // lblTarjetas
            // 
            lblTarjetas.AutoSize = true;
            lblTarjetas.Location = new Point(248, 39);
            lblTarjetas.Name = "lblTarjetas";
            lblTarjetas.Size = new Size(46, 15);
            lblTarjetas.TabIndex = 2;
            lblTarjetas.Text = "Tarjetas";
            lblTarjetas.Click += lblTarjetas_Click;
            // 
            // gboxAdicionales
            // 
            gboxAdicionales.Controls.Add(chkTelevisor);
            gboxAdicionales.Controls.Add(chkCocina);
            gboxAdicionales.Controls.Add(chkHeladera);
            gboxAdicionales.Location = new Point(12, 126);
            gboxAdicionales.Name = "gboxAdicionales";
            gboxAdicionales.Size = new Size(303, 100);
            gboxAdicionales.TabIndex = 2;
            gboxAdicionales.TabStop = false;
            gboxAdicionales.Text = "Adicionales";
            // 
            // chkTelevisor
            // 
            chkTelevisor.AutoSize = true;
            chkTelevisor.Location = new Point(6, 72);
            chkTelevisor.Name = "chkTelevisor";
            chkTelevisor.Size = new Size(71, 19);
            chkTelevisor.TabIndex = 3;
            chkTelevisor.Text = "Televisor";
            chkTelevisor.UseVisualStyleBackColor = true;
            // 
            // chkCocina
            // 
            chkCocina.AutoSize = true;
            chkCocina.ForeColor = SystemColors.InfoText;
            chkCocina.Location = new Point(6, 22);
            chkCocina.Name = "chkCocina";
            chkCocina.Size = new Size(63, 19);
            chkCocina.TabIndex = 5;
            chkCocina.Text = "Cocina";
            chkCocina.UseVisualStyleBackColor = true;
            // 
            // chkHeladera
            // 
            chkHeladera.AutoSize = true;
            chkHeladera.Location = new Point(6, 47);
            chkHeladera.Name = "chkHeladera";
            chkHeladera.Size = new Size(73, 19);
            chkHeladera.TabIndex = 2;
            chkHeladera.Text = "Heladera";
            chkHeladera.UseVisualStyleBackColor = true;
            // 
            // gboxTitulares
            // 
            gboxTitulares.Controls.Add(txtTelefono);
            gboxTitulares.Controls.Add(txtNombre);
            gboxTitulares.Controls.Add(lblTelefono);
            gboxTitulares.Controls.Add(lblNombre);
            gboxTitulares.Location = new Point(55, 232);
            gboxTitulares.Name = "gboxTitulares";
            gboxTitulares.Size = new Size(763, 100);
            gboxTitulares.TabIndex = 3;
            gboxTitulares.TabStop = false;
            gboxTitulares.Text = "Titulares";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(83, 63);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(625, 23);
            txtTelefono.TabIndex = 3;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(82, 34);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(626, 23);
            txtNombre.TabIndex = 2;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(25, 67);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(52, 15);
            lblTelefono.TabIndex = 1;
            lblTelefono.Text = "Telefono";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(25, 37);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre";
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(756, 348);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(116, 43);
            btnAceptar.TabIndex = 4;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(599, 348);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(121, 43);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // frmReservasDeCabañas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(912, 450);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(gboxFormasDePago);
            Controls.Add(gboxTitulares);
            Controls.Add(gboxAdicionales);
            Controls.Add(gboxTipoDeCabañas);
            Name = "frmReservasDeCabañas";
            Text = "Reservas De Cabañas";
            gboxTipoDeCabañas.ResumeLayout(false);
            gboxTipoDeCabañas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtDias).EndInit();
            gboxFormasDePago.ResumeLayout(false);
            gboxFormasDePago.PerformLayout();
            gboxAdicionales.ResumeLayout(false);
            gboxAdicionales.PerformLayout();
            gboxTitulares.ResumeLayout(false);
            gboxTitulares.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gboxTipoDeCabañas;
        private Label lblDias;
        private Label lblPersonas;
        private Label lblTipo;
        private GroupBox gboxFormasDePago;
        private GroupBox gboxAdicionales;
        private GroupBox gboxTitulares;
        private Label lblTarjetas;
        private RadioButton optTarjeta;
        private RadioButton optEfectivo;
        private Label lblTelefono;
        private Label lblNombre;
        private CheckBox chkTelevisor;
        private CheckBox chkCocina;
        private CheckBox chkHeladera;
        private Button btnAceptar;
        private ComboBox cmbTipo;
        private ComboBox cmbPersonas;
        private NumericUpDown txtDias;
        private TextBox txtTelefono;
        private TextBox txtNombre;
        private ComboBox cmbTarjetas;
        private Button btnCancelar;
    }
}
