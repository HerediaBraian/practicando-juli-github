namespace TUP_PI_EF_GIMNASIO.Presentacion
{
    partial class FrmReserva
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
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.grpDatos = new System.Windows.Forms.GroupBox();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.rbtAvanzado = new System.Windows.Forms.RadioButton();
            this.label6 = new System.Windows.Forms.Label();
            this.txtCliente = new System.Windows.Forms.TextBox();
            this.cboModalidad = new System.Windows.Forms.ComboBox();
            this.rbtIntermedio = new System.Windows.Forms.RadioButton();
            this.rbtPrincipiante = new System.Windows.Forms.RadioButton();
            this.txtNumero = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grpDatos.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCancelar
            // 
            this.btnCancelar.Enabled = false;
            this.btnCancelar.Location = new System.Drawing.Point(234, 350);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(155, 38);
            this.btnCancelar.TabIndex = 9;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.UseWaitCursor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(14, 350);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(155, 38);
            this.btnAceptar.TabIndex = 8;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.UseWaitCursor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // grpDatos
            // 
            this.grpDatos.Controls.Add(this.dtpFecha);
            this.grpDatos.Controls.Add(this.rbtAvanzado);
            this.grpDatos.Controls.Add(this.label6);
            this.grpDatos.Controls.Add(this.txtCliente);
            this.grpDatos.Controls.Add(this.cboModalidad);
            this.grpDatos.Controls.Add(this.rbtIntermedio);
            this.grpDatos.Controls.Add(this.rbtPrincipiante);
            this.grpDatos.Controls.Add(this.txtNumero);
            this.grpDatos.Controls.Add(this.label4);
            this.grpDatos.Controls.Add(this.label3);
            this.grpDatos.Controls.Add(this.label2);
            this.grpDatos.Controls.Add(this.label1);
            this.grpDatos.Location = new System.Drawing.Point(14, 12);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Size = new System.Drawing.Size(375, 318);
            this.grpDatos.TabIndex = 4;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Datos de la Reserva:";
            this.grpDatos.UseWaitCursor = true;
            // 
            // dtpFecha
            // 
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(145, 265);
            this.dtpFecha.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(115, 20);
            this.dtpFecha.TabIndex = 7;
            this.dtpFecha.UseWaitCursor = true;
            // 
            // rbtAvanzado
            // 
            this.rbtAvanzado.AutoSize = true;
            this.rbtAvanzado.Location = new System.Drawing.Point(146, 184);
            this.rbtAvanzado.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.rbtAvanzado.Name = "rbtAvanzado";
            this.rbtAvanzado.Size = new System.Drawing.Size(85, 17);
            this.rbtAvanzado.TabIndex = 5;
            this.rbtAvanzado.TabStop = true;
            this.rbtAvanzado.Text = "3- Avanzado";
            this.rbtAvanzado.UseVisualStyleBackColor = true;
            this.rbtAvanzado.UseWaitCursor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(79, 268);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(40, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "Fecha:";
            this.label6.UseWaitCursor = true;
            // 
            // txtCliente
            // 
            this.txtCliente.Location = new System.Drawing.Point(146, 77);
            this.txtCliente.Name = "txtCliente";
            this.txtCliente.Size = new System.Drawing.Size(200, 20);
            this.txtCliente.TabIndex = 2;
            this.txtCliente.UseWaitCursor = true;
            // 
            // cboModalidad
            // 
            this.cboModalidad.FormattingEnabled = true;
            this.cboModalidad.Location = new System.Drawing.Point(145, 224);
            this.cboModalidad.Name = "cboModalidad";
            this.cboModalidad.Size = new System.Drawing.Size(201, 21);
            this.cboModalidad.TabIndex = 6;
            this.cboModalidad.UseWaitCursor = true;
            // 
            // rbtIntermedio
            // 
            this.rbtIntermedio.AutoSize = true;
            this.rbtIntermedio.Location = new System.Drawing.Point(146, 150);
            this.rbtIntermedio.Name = "rbtIntermedio";
            this.rbtIntermedio.Size = new System.Drawing.Size(86, 17);
            this.rbtIntermedio.TabIndex = 4;
            this.rbtIntermedio.TabStop = true;
            this.rbtIntermedio.Text = "2- Intermedio";
            this.rbtIntermedio.UseVisualStyleBackColor = true;
            this.rbtIntermedio.UseWaitCursor = true;
            // 
            // rbtPrincipiante
            // 
            this.rbtPrincipiante.AutoSize = true;
            this.rbtPrincipiante.Location = new System.Drawing.Point(146, 115);
            this.rbtPrincipiante.Name = "rbtPrincipiante";
            this.rbtPrincipiante.Size = new System.Drawing.Size(92, 17);
            this.rbtPrincipiante.TabIndex = 3;
            this.rbtPrincipiante.TabStop = true;
            this.rbtPrincipiante.Text = "1- Principiante";
            this.rbtPrincipiante.UseVisualStyleBackColor = true;
            this.rbtPrincipiante.UseWaitCursor = true;
            // 
            // txtNumero
            // 
            this.txtNumero.Location = new System.Drawing.Point(146, 36);
            this.txtNumero.Name = "txtNumero";
            this.txtNumero.Size = new System.Drawing.Size(200, 20);
            this.txtNumero.TabIndex = 1;
            this.txtNumero.UseWaitCursor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(63, 229);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Modalidad:";
            this.label4.UseWaitCursor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(79, 79);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Cliente:";
            this.label3.UseWaitCursor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(74, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Numero:";
            this.label2.UseWaitCursor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(67, 151);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Dificultad:";
            this.label1.UseWaitCursor = true;
            // 
            // FrmReserva
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(405, 404);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.grpDatos);
            this.Name = "FrmReserva";
            this.Text = "Nueva Reserva";
            this.UseWaitCursor = true;
            this.Load += new System.EventHandler(this.FrmInmuebles_Load);
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.ComboBox cboModalidad;
        private System.Windows.Forms.RadioButton rbtIntermedio;
        private System.Windows.Forms.RadioButton rbtPrincipiante;
        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtCliente;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.RadioButton rbtAvanzado;
    }
}

