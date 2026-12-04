namespace pryDiseñoLavadero
{
    partial class fmrLavados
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
            gpbDatosDelLvado = new GroupBox();
            btnLimpiar = new Button();
            btnCalcular = new Button();
            chkClienteFrecuente = new CheckBox();
            gpbEntrega = new GroupBox();
            rdbExpress = new RadioButton();
            rdbNormal = new RadioButton();
            txtVehiculos = new TextBox();
            cboServicio = new ComboBox();
            txtPatente = new TextBox();
            txtCliente = new TextBox();
            lblVehiculos = new Label();
            lblServicio = new Label();
            lblPatente = new Label();
            lblCliente = new Label();
            gpbImporte = new GroupBox();
            lblTotal = new Label();
            lblTituloTotal = new Label();
            lblDescuento = new Label();
            lblRecargo = new Label();
            lblSubtotal = new Label();
            lblTituloDescuento = new Label();
            lblTituloRecargo = new Label();
            lblTituloSubtotal = new Label();
            gpbDatosDelLvado.SuspendLayout();
            gpbEntrega.SuspendLayout();
            gpbImporte.SuspendLayout();
            SuspendLayout();
            // 
            // gpbDatosDelLvado
            // 
            gpbDatosDelLvado.Controls.Add(btnLimpiar);
            gpbDatosDelLvado.Controls.Add(btnCalcular);
            gpbDatosDelLvado.Controls.Add(chkClienteFrecuente);
            gpbDatosDelLvado.Controls.Add(gpbEntrega);
            gpbDatosDelLvado.Controls.Add(txtVehiculos);
            gpbDatosDelLvado.Controls.Add(cboServicio);
            gpbDatosDelLvado.Controls.Add(txtPatente);
            gpbDatosDelLvado.Controls.Add(txtCliente);
            gpbDatosDelLvado.Controls.Add(lblVehiculos);
            gpbDatosDelLvado.Controls.Add(lblServicio);
            gpbDatosDelLvado.Controls.Add(lblPatente);
            gpbDatosDelLvado.Controls.Add(lblCliente);
            gpbDatosDelLvado.Location = new Point(12, 12);
            gpbDatosDelLvado.Name = "gpbDatosDelLvado";
            gpbDatosDelLvado.Size = new Size(328, 362);
            gpbDatosDelLvado.TabIndex = 0;
            gpbDatosDelLvado.TabStop = false;
            gpbDatosDelLvado.Text = "Datos del lavado";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(177, 305);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(110, 38);
            btnLimpiar.TabIndex = 11;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += button2_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(20, 305);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(118, 38);
            btnCalcular.TabIndex = 10;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // chkClienteFrecuente
            // 
            chkClienteFrecuente.AutoSize = true;
            chkClienteFrecuente.Location = new Point(20, 274);
            chkClienteFrecuente.Name = "chkClienteFrecuente";
            chkClienteFrecuente.Size = new Size(173, 19);
            chkClienteFrecuente.TabIndex = 9;
            chkClienteFrecuente.Text = "Cliente Frecuente (5% Extra)";
            chkClienteFrecuente.UseVisualStyleBackColor = true;
            // 
            // gpbEntrega
            // 
            gpbEntrega.Controls.Add(rdbExpress);
            gpbEntrega.Controls.Add(rdbNormal);
            gpbEntrega.Location = new Point(20, 203);
            gpbEntrega.Name = "gpbEntrega";
            gpbEntrega.Size = new Size(286, 54);
            gpbEntrega.TabIndex = 8;
            gpbEntrega.TabStop = false;
            gpbEntrega.Text = "Entrega";
            // 
            // rdbExpress
            // 
            rdbExpress.AutoSize = true;
            rdbExpress.Location = new Point(147, 22);
            rdbExpress.Name = "rdbExpress";
            rdbExpress.Size = new Size(104, 19);
            rdbExpress.TabIndex = 1;
            rdbExpress.TabStop = true;
            rdbExpress.Text = "Express (+25%)";
            rdbExpress.UseVisualStyleBackColor = true;
            // 
            // rdbNormal
            // 
            rdbNormal.AutoSize = true;
            rdbNormal.Location = new Point(19, 22);
            rdbNormal.Name = "rdbNormal";
            rdbNormal.Size = new Size(65, 19);
            rdbNormal.TabIndex = 0;
            rdbNormal.TabStop = true;
            rdbNormal.Text = "Normal";
            rdbNormal.UseVisualStyleBackColor = true;
            // 
            // txtVehiculos
            // 
            txtVehiculos.Location = new Point(130, 145);
            txtVehiculos.Name = "txtVehiculos";
            txtVehiculos.Size = new Size(41, 23);
            txtVehiculos.TabIndex = 7;
            txtVehiculos.KeyPress += txtVehiculos_KeyPress;
            // 
            // cboServicio
            // 
            cboServicio.DropDownStyle = ComboBoxStyle.DropDownList;
            cboServicio.FormattingEnabled = true;
            cboServicio.Items.AddRange(new object[] { "Lavado Exterior", "Lavado con Encerado", "Lavado Completo" });
            cboServicio.Location = new Point(130, 103);
            cboServicio.Name = "cboServicio";
            cboServicio.Size = new Size(121, 23);
            cboServicio.TabIndex = 6;
            cboServicio.SelectedIndexChanged += cboServicio_SelectedIndexChanged;
            // 
            // txtPatente
            // 
            txtPatente.Location = new Point(130, 66);
            txtPatente.MaxLength = 7;
            txtPatente.Name = "txtPatente";
            txtPatente.Size = new Size(100, 23);
            txtPatente.TabIndex = 5;
            txtPatente.KeyDown += txtPatente_KeyDown;
            txtPatente.KeyPress += txtPatente_KeyPress;
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(130, 26);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(100, 23);
            txtCliente.TabIndex = 4;
            txtCliente.TextChanged += txtCliente_TextChanged;
            // 
            // lblVehiculos
            // 
            lblVehiculos.AutoSize = true;
            lblVehiculos.Location = new Point(20, 145);
            lblVehiculos.Name = "lblVehiculos";
            lblVehiculos.Size = new Size(98, 15);
            lblVehiculos.TabIndex = 3;
            lblVehiculos.Text = "Vehiculos (1 a 5) :";
            // 
            // lblServicio
            // 
            lblServicio.AutoSize = true;
            lblServicio.Location = new Point(20, 103);
            lblServicio.Name = "lblServicio";
            lblServicio.Size = new Size(54, 15);
            lblServicio.TabIndex = 2;
            lblServicio.Text = "Servicio :";
            // 
            // lblPatente
            // 
            lblPatente.AutoSize = true;
            lblPatente.Location = new Point(20, 69);
            lblPatente.Name = "lblPatente";
            lblPatente.Size = new Size(53, 15);
            lblPatente.TabIndex = 1;
            lblPatente.Text = "Patente :";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(20, 29);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(50, 15);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente :";
            // 
            // gpbImporte
            // 
            gpbImporte.Controls.Add(lblTotal);
            gpbImporte.Controls.Add(lblTituloTotal);
            gpbImporte.Controls.Add(lblDescuento);
            gpbImporte.Controls.Add(lblRecargo);
            gpbImporte.Controls.Add(lblSubtotal);
            gpbImporte.Controls.Add(lblTituloDescuento);
            gpbImporte.Controls.Add(lblTituloRecargo);
            gpbImporte.Controls.Add(lblTituloSubtotal);
            gpbImporte.Location = new Point(20, 405);
            gpbImporte.Name = "gpbImporte";
            gpbImporte.Size = new Size(325, 183);
            gpbImporte.TabIndex = 1;
            gpbImporte.TabStop = false;
            gpbImporte.Text = "Importe";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(147, 156);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(0, 15);
            lblTotal.TabIndex = 7;
            // 
            // lblTituloTotal
            // 
            lblTituloTotal.AutoSize = true;
            lblTituloTotal.Location = new Point(24, 156);
            lblTituloTotal.Name = "lblTituloTotal";
            lblTituloTotal.Size = new Size(81, 15);
            lblTituloTotal.TabIndex = 6;
            lblTituloTotal.Text = "Total a pagar :";
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Location = new Point(147, 109);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(0, 15);
            lblDescuento.TabIndex = 5;
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Location = new Point(147, 77);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(0, 15);
            lblRecargo.TabIndex = 4;
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(147, 43);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(0, 15);
            lblSubtotal.TabIndex = 3;
            // 
            // lblTituloDescuento
            // 
            lblTituloDescuento.AutoSize = true;
            lblTituloDescuento.Location = new Point(24, 109);
            lblTituloDescuento.Name = "lblTituloDescuento";
            lblTituloDescuento.Size = new Size(69, 15);
            lblTituloDescuento.TabIndex = 2;
            lblTituloDescuento.Text = "Descuento :";
            // 
            // lblTituloRecargo
            // 
            lblTituloRecargo.AutoSize = true;
            lblTituloRecargo.Location = new Point(24, 77);
            lblTituloRecargo.Name = "lblTituloRecargo";
            lblTituloRecargo.Size = new Size(56, 15);
            lblTituloRecargo.TabIndex = 1;
            lblTituloRecargo.Text = "Recargo :";
            // 
            // lblTituloSubtotal
            // 
            lblTituloSubtotal.AutoSize = true;
            lblTituloSubtotal.Location = new Point(24, 43);
            lblTituloSubtotal.Name = "lblTituloSubtotal";
            lblTituloSubtotal.Size = new Size(60, 15);
            lblTituloSubtotal.TabIndex = 0;
            lblTituloSubtotal.Text = "Subtotal : ";
            // 
            // fmrLavados
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(391, 600);
            Controls.Add(gpbImporte);
            Controls.Add(gpbDatosDelLvado);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "fmrLavados";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lavadero Los Andes - Calculo del Servicio";
            gpbDatosDelLvado.ResumeLayout(false);
            gpbDatosDelLvado.PerformLayout();
            gpbEntrega.ResumeLayout(false);
            gpbEntrega.PerformLayout();
            gpbImporte.ResumeLayout(false);
            gpbImporte.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gpbDatosDelLvado;
        private TextBox txtPatente;
        private TextBox txtCliente;
        private Label lblVehiculos;
        private Label lblServicio;
        private Label lblPatente;
        private Label lblCliente;
        private TextBox txtVehiculos;
        private ComboBox cboServicio;
        private CheckBox chkClienteFrecuente;
        private GroupBox gpbEntrega;
        private RadioButton rdbExpress;
        private RadioButton rdbNormal;
        private Button btnLimpiar;
        private Button btnCalcular;
        private GroupBox gpbImporte;
        private Label lblTotal;
        private Label lblTituloTotal;
        private Label lblDescuento;
        private Label lblRecargo;
        private Label lblSubtotal;
        private Label lblTituloDescuento;
        private Label lblTituloRecargo;
        private Label lblTituloSubtotal;
    }
}
