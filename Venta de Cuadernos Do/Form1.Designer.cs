namespace Venta_de_Cuadernos_Do
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            cboProducto = new ComboBox();
            label2 = new Label();
            txtCantidad = new TextBox();
            label3 = new Label();
            btnComprar = new Button();
            lstNumero = new ListBox();
            lstDescripción = new ListBox();
            lstPrecio = new ListBox();
            lstCantidad = new ListBox();
            lstSubtotal = new ListBox();
            btnLimpiar = new Button();
            btnSalir = new Button();
            lblSubtotal = new Label();
            lblDescuento = new Label();
            lblNeto = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtSubtotal = new TextBox();
            txtDescuento = new TextBox();
            txtNeto = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Palatino Linotype", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(212, 9);
            label1.Name = "label1";
            label1.Size = new Size(370, 39);
            label1.TabIndex = 0;
            label1.Text = "VENTA DE PRODUCTOS";
            label1.Click += label1_Click;
            // 
            // cboProducto
            // 
            cboProducto.FormattingEnabled = true;
            cboProducto.Location = new Point(36, 69);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(326, 23);
            cboProducto.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(36, 51);
            label2.Name = "label2";
            label2.Size = new Size(163, 17);
            label2.TabIndex = 2;
            label2.Text = "Descripción del producto";
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(495, 69);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(158, 23);
            txtCantidad.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.Control;
            label3.Location = new Point(495, 51);
            label3.Name = "label3";
            label3.Size = new Size(130, 17);
            label3.TabIndex = 4;
            label3.Text = "Cantidad Comprada";
            // 
            // btnComprar
            // 
            btnComprar.BackColor = Color.White;
            btnComprar.Font = new Font("Palatino Linotype", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnComprar.ForeColor = Color.Maroon;
            btnComprar.Location = new Point(95, 108);
            btnComprar.Name = "btnComprar";
            btnComprar.Size = new Size(591, 45);
            btnComprar.TabIndex = 5;
            btnComprar.Text = "COMPRAR";
            btnComprar.UseVisualStyleBackColor = false;
            btnComprar.Click += btnComprar_Click;
            // 
            // lstNumero
            // 
            lstNumero.FormattingEnabled = true;
            lstNumero.Location = new Point(12, 174);
            lstNumero.Name = "lstNumero";
            lstNumero.Size = new Size(48, 169);
            lstNumero.TabIndex = 6;
            // 
            // lstDescripción
            // 
            lstDescripción.FormattingEnabled = true;
            lstDescripción.Location = new Point(81, 174);
            lstDescripción.Name = "lstDescripción";
            lstDescripción.Size = new Size(233, 169);
            lstDescripción.TabIndex = 7;
            // 
            // lstPrecio
            // 
            lstPrecio.FormattingEnabled = true;
            lstPrecio.Location = new Point(336, 174);
            lstPrecio.Name = "lstPrecio";
            lstPrecio.Size = new Size(120, 169);
            lstPrecio.TabIndex = 8;
            lstPrecio.SelectedIndexChanged += listBox3_SelectedIndexChanged;
            // 
            // lstCantidad
            // 
            lstCantidad.FormattingEnabled = true;
            lstCantidad.Location = new Point(480, 174);
            lstCantidad.Name = "lstCantidad";
            lstCantidad.Size = new Size(120, 169);
            lstCantidad.TabIndex = 9;
            // 
            // lstSubtotal
            // 
            lstSubtotal.FormattingEnabled = true;
            lstSubtotal.Location = new Point(625, 174);
            lstSubtotal.Name = "lstSubtotal";
            lstSubtotal.Size = new Size(163, 169);
            lstSubtotal.TabIndex = 10;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Palatino Linotype", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.Maroon;
            btnLimpiar.Location = new Point(12, 362);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(99, 35);
            btnLimpiar.TabIndex = 11;
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Palatino Linotype", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSalir.ForeColor = Color.Maroon;
            btnSalir.Location = new Point(12, 403);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(99, 35);
            btnSalir.TabIndex = 12;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtotal.ForeColor = SystemColors.Control;
            lblSubtotal.Location = new Point(527, 367);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(99, 17);
            lblSubtotal.TabIndex = 13;
            lblSubtotal.Text = "Subtotal        $";
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescuento.ForeColor = SystemColors.Control;
            lblDescuento.Location = new Point(526, 397);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(100, 17);
            lblDescuento.TabIndex = 14;
            lblDescuento.Text = "Descuento     $";
            // 
            // lblNeto
            // 
            lblNeto.AutoSize = true;
            lblNeto.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNeto.ForeColor = SystemColors.Control;
            lblNeto.Location = new Point(527, 424);
            lblNeto.Name = "lblNeto";
            lblNeto.Size = new Size(99, 17);
            lblNeto.TabIndex = 15;
            lblNeto.Text = "Neto a pagar $";
            lblNeto.Click += lblNeto_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.Control;
            label4.Location = new Point(26, 156);
            label4.Name = "label4";
            label4.Size = new Size(23, 17);
            label4.TabIndex = 16;
            label4.Text = "N°";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.Control;
            label5.Location = new Point(159, 156);
            label5.Name = "label5";
            label5.Size = new Size(80, 17);
            label5.TabIndex = 17;
            label5.Text = "Descripción";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.Control;
            label6.Location = new Point(377, 156);
            label6.Name = "label6";
            label6.Size = new Size(46, 17);
            label6.TabIndex = 18;
            label6.Text = "Precio";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.Control;
            label7.Location = new Point(513, 156);
            label7.Name = "label7";
            label7.Size = new Size(63, 17);
            label7.TabIndex = 19;
            label7.Text = "Cantidad\r\n";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.Control;
            label8.Location = new Point(688, 156);
            label8.Name = "label8";
            label8.Size = new Size(60, 17);
            label8.TabIndex = 20;
            label8.Text = "Subtotal";
            // 
            // txtSubtotal
            // 
            txtSubtotal.Location = new Point(625, 361);
            txtSubtotal.Name = "txtSubtotal";
            txtSubtotal.Size = new Size(114, 23);
            txtSubtotal.TabIndex = 21;
            // 
            // txtDescuento
            // 
            txtDescuento.Location = new Point(625, 391);
            txtDescuento.Name = "txtDescuento";
            txtDescuento.Size = new Size(114, 23);
            txtDescuento.TabIndex = 22;
            // 
            // txtNeto
            // 
            txtNeto.Location = new Point(625, 420);
            txtNeto.Name = "txtNeto";
            txtNeto.Size = new Size(114, 23);
            txtNeto.TabIndex = 23;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(128, 64, 64);
            ClientSize = new Size(800, 458);
            Controls.Add(txtNeto);
            Controls.Add(txtDescuento);
            Controls.Add(txtSubtotal);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(lblNeto);
            Controls.Add(lblDescuento);
            Controls.Add(lblSubtotal);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(lstSubtotal);
            Controls.Add(lstCantidad);
            Controls.Add(lstPrecio);
            Controls.Add(lstDescripción);
            Controls.Add(lstNumero);
            Controls.Add(btnComprar);
            Controls.Add(label3);
            Controls.Add(txtCantidad);
            Controls.Add(label2);
            Controls.Add(cboProducto);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = " Venta_de_Cuadernos";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cboProducto;
        private Label label2;
        private TextBox txtCantidad;
        private Label label3;
        private Button btnComprar;
        private ListBox lstNumero;
        private ListBox lstDescripción;
        private ListBox lstPrecio;
        private ListBox lstCantidad;
        private ListBox lstSubtotal;
        private Button btnLimpiar;
        private Button btnSalir;
        private Label lblSubtotal;
        private Label lblDescuento;
        private Label lblNeto;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtSubtotal;
        private TextBox txtDescuento;
        private TextBox txtNeto;
    }
}
